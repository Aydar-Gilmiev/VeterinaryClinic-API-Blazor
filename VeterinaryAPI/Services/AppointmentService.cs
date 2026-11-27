using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using VeterinaryAPI.ContextDataBase;
using VeterinaryAPI.Interfaces;
using VeterinaryAPI.Models;
using VeterinaryAPI.Requests;
using VeterinaryAPI.Responses;

namespace VeterinaryAPI.Services;

public class AppointmentService : IAppointmentService
{
    private readonly ContextDb _contextDb;

    public AppointmentService(ContextDb contextDb)
    {
        _contextDb = contextDb;
    }

    public async Task<IActionResult> GetAllAsync(DateOnly? date, int? doctorId, int userId)
    {
        var role = await GetRole(userId);

        if (role == null)
        {
            return new UnauthorizedObjectResult(new
            {
                status = false,
                message = "Пользователь не авторизован"
            });
        }

        if (role == "Doctor")
        {
            if (doctorId != null && doctorId != 0 && doctorId != userId)
            {
                return AccessDenied();
            }

            doctorId = userId;
        }

        var query = _contextDb.Appointments.Select(appointment => new AppointmentData
        {
            Appointment_Id = appointment.Appointment_Id,
            Patient_Id_Fk = appointment.Patient_Id_Fk,
            Patient_Name = appointment.Patient.Patient_Name,
            Doctor_Id_Fk = appointment.Doctor_Id_Fk,
            Doctor_Name = appointment.Doctor.User_Name,
            Start_Date = appointment.Start_Date,
            End_Date = appointment.End_Date,
            Reason = appointment.Reason,
            Status = appointment.Status
        });

        if (date != null)
        {
            var start = date.Value.ToDateTime(TimeOnly.MinValue);

            var end = start.AddDays(1);
            query = query.Where(a => a.Start_Date < end && a.End_Date > start);
        }

        if (doctorId != null && doctorId != 0)
        {
            query = query.Where(a => a.Doctor_Id_Fk == doctorId);
        }

        var appointments = await query
            .OrderBy(appointment => appointment.Start_Date)
            .ToListAsync();

        return new OkObjectResult(new
        {
            status = true,
            data = appointments
        });
    }

    public async Task<IActionResult> SaveAsync(int? id, AppointmentRequest request, int userId)
    {
        var role = await GetRole(userId);

        if (role == null)
        {
            return new UnauthorizedObjectResult(new
            {
                status = false,
                message = "Пользователь не авторизован"
            });
        }

        if (role != "Registrar")
        {
            return AccessDenied();
        }

        if (request.Start_Date == default || request.End_Date <= request.Start_Date)
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Окончание должно быть позже начала приёма"
            });
        }

        if (request.Start_Date.Kind != DateTimeKind.Unspecified || request.End_Date.Kind != DateTimeKind.Unspecified)
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Передайте местное время клиники без часового пояса"
            });
        }

        if (!await _contextDb.Patients.AnyAsync(p => p.Patient_Id == request.Patient_Id_Fk))
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Питомец не найден"
            });
        }

        var doctor = await _contextDb.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.User_Id == request.Doctor_Id_Fk);

        if (doctor == null || !doctor.Is_Active || doctor.Role.Role_Name != "Doctor")
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Выберите действующего ветеринарного врача"
            });
        }

        Appointment? appointment;

        if (id == null)
        {
            appointment = new Appointment
            {
                Status = AppointmentStatuses.Planned
            };
        }
        else
        {
            appointment = await _contextDb.Appointments
                .FirstOrDefaultAsync(a => a.Appointment_Id == id);
        }

        if (appointment == null)
        {
            return new NotFoundObjectResult(new
            {
                status = false,
                message = "Запись не найдена"
            });
        }

        if (appointment.Status != AppointmentStatuses.Planned && appointment.Status != AppointmentStatuses.Waiting)
        {
            return new ConflictObjectResult(new
            {
                status = false,
                message = "Перенести можно только запланированный или ожидающий приём"
            });
        }

        if (await _contextDb.Appointments
            .AnyAsync(a => a.Appointment_Id != id
            && a.Doctor_Id_Fk == request.Doctor_Id_Fk
            && a.Status != AppointmentStatuses.Cancelled
            && a.Start_Date < request.End_Date
            && a.End_Date > request.Start_Date))
        {
            return new ConflictObjectResult(new
            {
                status = false,
                message = "Врач уже занят в выбранное время"
            });
        }

        // После начала приёма пациент и врач больше не изменяются.
        appointment.Patient_Id_Fk = request.Patient_Id_Fk;
        appointment.Doctor_Id_Fk = request.Doctor_Id_Fk;
        appointment.Start_Date = request.Start_Date;
        appointment.End_Date = request.End_Date;
        appointment.Reason = request.Reason.Trim();

        if (id == null)
        {
            _contextDb.Appointments.Add(appointment);
        }

        appointment.Edit_Version = appointment.Edit_Version + 1;

        try
        {
            await _contextDb.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return new ConflictObjectResult(new
            {
                status = false,
                message = "Данные уже изменены другим запросом. Обновите страницу."
            });
        }
        catch (Exception exception)
        {
            var databaseError = exception.GetBaseException() as PostgresException;

            if (databaseError == null)
            {
                throw;
            }

            if (databaseError.SqlState != "23505" && databaseError.SqlState != "40P01" && databaseError.SqlState != "23P01")
            {
                throw;
            }

            return new ConflictObjectResult(new
            {
                status = false,
                message = "Не удалось сохранить запись: время врача уже занято или запись меняется другим запросом."
            });
        }

        return new OkObjectResult(new
        {
            status = true,
            data = appointment.Appointment_Id
        });
    }

    public async Task<IActionResult> ChangeStatusAsync(int id, string status, int userId)
    {
        var role = await GetRole(userId);

        if (role == null)
        {
            return new UnauthorizedObjectResult(new
            {
                status = false,
                message = "Пользователь не авторизован"
            });
        }

        if (role != "Registrar")
        {
            return AccessDenied();
        }

        var appointment = await _contextDb.Appointments
                .FirstOrDefaultAsync(a => a.Appointment_Id == id);

        if (appointment == null)
        {
            return new NotFoundObjectResult(new
            {
                status = false,
                message = "Запись не найдена"
            });
        }

        if (appointment.Status != AppointmentStatuses.Planned && appointment.Status != AppointmentStatuses.Waiting)
        {
            return new ConflictObjectResult(new
            {
                status = false,
                message = "Этот приём уже нельзя отменить или перевести в ожидание"
            });
        }

        if (status != AppointmentStatuses.Waiting && status != AppointmentStatuses.Cancelled)
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Недопустимый статус"
            });
        }

        appointment.Status = status;

        appointment.Edit_Version = appointment.Edit_Version + 1;

        try
        {
            await _contextDb.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return new ConflictObjectResult(new
            {
                status = false,
                message = "Данные уже изменены другим запросом. Обновите страницу."
            });
        }
        catch (Exception exception)
        {
            var databaseError = exception.GetBaseException() as PostgresException;

            if (databaseError == null)
            {
                throw;
            }

            if (databaseError.SqlState != "23505" && databaseError.SqlState != "40P01" && databaseError.SqlState != "23P01")
            {
                throw;
            }

            return new ConflictObjectResult(new
            {
                status = false,
                message = "Не удалось сохранить запись: время врача уже занято или запись меняется другим запросом."
            });
        }

        return new OkObjectResult(new
        {
            status = true,
            data = true
        });
    }

    private async Task<string?> GetRole(int userId)
    {
        var user = await _contextDb.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.User_Id == userId && u.Is_Active);

        if (user == null)
        {
            return null;
        }

        return user.Role.Role_Name;
    }

    private IActionResult AccessDenied()
    {
        return new ObjectResult(new
        {
            status = false,
            message = "Недостаточно прав"
        })
        {
            StatusCode = 403
        };
    }
}
