using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using VeterinaryAPI.ContextDataBase;
using VeterinaryAPI.Interfaces;
using VeterinaryAPI.Models;
using VeterinaryAPI.Requests;

namespace VeterinaryAPI.Services;

public class VisitService : IVisitService
{
    private readonly ContextDb _contextDb;
    private readonly VisitReader _visitReader;

    public VisitService(ContextDb contextDb, VisitReader visitReader)
    {
        _contextDb = contextDb;
        _visitReader = visitReader;
    }

    public async Task<IActionResult> GetAsync(int id, int userId)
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

        var appointment = await _contextDb.Appointments
            .FirstOrDefaultAsync(appointment => appointment.Appointment_Id == id);

        if (appointment != null && role == "Doctor" && appointment.Doctor_Id_Fk != userId)
        {
            return AccessDenied();
        }

        var visit = await _visitReader.GetAsync(id, role != "Doctor");

        if (visit == null)
        {
            return new NotFoundObjectResult(new
            {
                status = false,
                message = "Приём не найден"
            });
        }

        return new OkObjectResult(new
        {
            status = true,
            data = visit
        });
    }

    public async Task<IActionResult> StartAsync(int id, int userId)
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

        if (role != "Doctor")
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
                message = "Приём не найден"
            });
        }

        if (appointment.Doctor_Id_Fk != userId)
        {
            return AccessDenied();
        }

        if (appointment.Status != AppointmentStatuses.Waiting)
        {
            return new ConflictObjectResult(new
            {
                status = false,
                message = "Начать приём можно после того, как регистратор отметит прибытие пациента"
            });
        }

        appointment.Status = AppointmentStatuses.InProgress;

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

        return new OkObjectResult(new
        {
            status = true,
            data = true
        });
    }

    public async Task<IActionResult> SaveMedicalAsync(int id, int userId, MedicalRequest request)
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

        if (role != "Doctor")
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
                message = "Приём не найден"
            });
        }

        if (appointment.Doctor_Id_Fk != userId)
        {
            return AccessDenied();
        }

        if (appointment.Status != AppointmentStatuses.InProgress)
        {
            return new ConflictObjectResult(new
            {
                status = false,
                message = "Медицинские данные доступны для изменения только во время приёма"
            });
        }

        var record = await _contextDb.MedicalRecords.FirstOrDefaultAsync(m => m.Appointment_Id_Fk == id);

        if (record == null)
        {
            record = new MedicalRecord
            {
                Appointment_Id_Fk = id
            };
            _contextDb.MedicalRecords.Add(record);
        }

        record.Complaints = request.Complaints.Trim();
        record.Examination = request.Examination.Trim();
        record.Diagnosis = request.Diagnosis.Trim();
        record.Prescriptions = request.Prescriptions.Trim();
        record.Recommendations = request.Recommendations.Trim();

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
        catch (DbUpdateException exception)
        {
            var databaseError = exception.GetBaseException() as PostgresException;

            if (databaseError == null)
            {
                throw;
            }

            if (databaseError.SqlState != "23505" && databaseError.SqlState != "40P01")
            {
                throw;
            }

            return new ConflictObjectResult(new
            {
                status = false,
                message = "Данные приёма уже изменены или счёт уже оплачен. Обновите страницу."
            });
        }

        return new OkObjectResult(new
        {
            status = true,
            data = true
        });
    }

    public async Task<IActionResult> AddServiceAsync(int id, int userId, VisitServiceRequest request)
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

        if (role != "Doctor")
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
                message = "Приём не найден"
            });
        }

        if (appointment.Doctor_Id_Fk != userId)
        {
            return AccessDenied();
        }

        if (appointment.Status != AppointmentStatuses.InProgress)
        {
            return new ConflictObjectResult(new
            {
                status = false,
                message = "Медицинские данные доступны для изменения только во время приёма"
            });
        }

        var service = await _contextDb.ClinicServices
            .FirstOrDefaultAsync(s => s.Service_Id == request.Service_Id_Fk && s.Is_Active);

        if (service == null)
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Услуга недоступна"
            });
        }

        _contextDb.VisitServices.Add(new Models.VisitService
        {
            Appointment_Id_Fk = id,
            Service_Id_Fk = service.Service_Id,
            Service_Name = service.Service_Name,
            Quantity = request.Quantity,
            Price = service.Price
        });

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

        return new OkObjectResult(new
        {
            status = true,
            data = true
        });
    }

    public async Task<IActionResult> RemoveServiceAsync(int id, int userId, int serviceId)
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

        if (role != "Doctor")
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
                message = "Приём не найден"
            });
        }

        if (appointment.Doctor_Id_Fk != userId)
        {
            return AccessDenied();
        }

        if (appointment.Status != AppointmentStatuses.InProgress)
        {
            return new ConflictObjectResult(new
            {
                status = false,
                message = "Медицинские данные доступны для изменения только во время приёма"
            });
        }

        var service = await _contextDb.VisitServices
            .FirstOrDefaultAsync(s => s.VisitService_Id == serviceId && s.Appointment_Id_Fk == id);

        if (service == null)
        {
            return new NotFoundObjectResult(new
            {
                status = false,
                message = "Оказанная услуга не найдена"
            });
        }

        _contextDb.VisitServices.Remove(service);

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

        return new OkObjectResult(new
        {
            status = true,
            data = true
        });
    }

    public async Task<IActionResult> AddVaccinationAsync(int id, int userId, VaccinationRequest request)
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

        if (role != "Doctor")
        {
            return AccessDenied();
        }

        if (!ClinicRules.ValidVaccination(request.Vaccination_Date, request.Next_Date))
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Проверьте даты вакцинации: следующая дата не должна быть раньше проведённой"
            });
        }

        if (request.Vaccination_Date > DateOnly.FromDateTime(DateTime.Today))
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Проведённая вакцинация не может быть в будущем"
            });
        }

        var appointment = await _contextDb.Appointments
            .FirstOrDefaultAsync(a => a.Appointment_Id == id);

        if (appointment == null)
        {
            return new NotFoundObjectResult(new
            {
                status = false,
                message = "Приём не найден"
            });
        }

        if (appointment.Doctor_Id_Fk != userId)
        {
            return AccessDenied();
        }

        if (appointment.Status != AppointmentStatuses.InProgress)
        {
            return new ConflictObjectResult(new
            {
                status = false,
                message = "Медицинские данные доступны для изменения только во время приёма"
            });
        }

        _contextDb.Vaccinations.Add(new Vaccination
        {
            Appointment_Id_Fk = id,
            Vaccine_Name = request.Vaccine_Name.Trim(),
            Batch_Number = request.Batch_Number.Trim(),
            Vaccination_Date = request.Vaccination_Date,
            Next_Date = request.Next_Date
        });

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

        return new OkObjectResult(new
        {
            status = true,
            data = true
        });
    }

    public async Task<IActionResult> CompleteAsync(int id, int userId)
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

        if (role != "Doctor")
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
                message = "Приём не найден"
            });
        }

        if (appointment.Doctor_Id_Fk != userId)
        {
            return AccessDenied();
        }

        if (appointment.Status != AppointmentStatuses.InProgress)
        {
            return new ConflictObjectResult(new
            {
                status = false,
                message = "Медицинские данные доступны для изменения только во время приёма"
            });
        }

        var record = await _contextDb.MedicalRecords.FirstOrDefaultAsync(m => m.Appointment_Id_Fk == id);

        if (record == null
            || string.IsNullOrWhiteSpace(record.Complaints)
            || string.IsNullOrWhiteSpace(record.Examination)
            || string.IsNullOrWhiteSpace(record.Diagnosis))
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Сохраните жалобы, осмотр и диагноз перед завершением приёма"
            });
        }

        appointment.Status = AppointmentStatuses.Completed;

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

        return new OkObjectResult(new
        {
            status = true,
            data = true
        });
    }

    public async Task<IActionResult> CreateInvoiceAsync(int id, int userId)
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
                message = "Приём не найден"
            });
        }

        if (appointment.Status != AppointmentStatuses.Completed)
        {
            return new ConflictObjectResult(new
            {
                status = false,
                message = "Счёт оформляется после завершения приёма"
            });
        }

        var invoice = await _contextDb.Invoices.FirstOrDefaultAsync(i => i.Appointment_Id_Fk == id);

        if (invoice != null)
        {
            return new OkObjectResult(new
            {
                status = true,
                data = invoice.Invoice_Id
            });
        }

        var services = await _contextDb.VisitServices
            .Where(s => s.Appointment_Id_Fk == id)
            .ToListAsync();

        decimal amount = 0;

        foreach (var service in services)
        {
            amount = amount + service.Price * service.Quantity;
        }
        invoice = new Invoice
        {
            Appointment_Id_Fk = id,
            Amount = amount,
            Created_At = DateTime.UtcNow
        };
        _contextDb.Invoices.Add(invoice);

        try
        {
            await _contextDb.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            var existingInvoice = await _contextDb.Invoices
                .FirstOrDefaultAsync(i => i.Appointment_Id_Fk == id);

            if (existingInvoice == null)
            {
                throw;
            }

            return new OkObjectResult(new
            {
                status = true,
                data = existingInvoice.Invoice_Id
            });
        }

        return new OkObjectResult(new
        {
            status = true,
            data = invoice.Invoice_Id
        });
    }

    public async Task<IActionResult> PayAsync(int id, int userId, PaymentRequest request)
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

        if (request.Payment_Method != "Карта" && request.Payment_Method != "Наличные")
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Выберите способ оплаты"
            });
        }

        var appointment = await _contextDb.Appointments
            .FirstOrDefaultAsync(a => a.Appointment_Id == id);

        if (appointment == null)
        {
            return new NotFoundObjectResult(new
            {
                status = false,
                message = "Приём не найден"
            });
        }

        var invoice = await _contextDb.Invoices.FirstOrDefaultAsync(i => i.Appointment_Id_Fk == id);

        if (invoice == null)
        {
            return new ConflictObjectResult(new
            {
                status = false,
                message = "Сначала оформите счёт"
            });
        }

        if (await _contextDb.Payments.AnyAsync(p => p.Invoice_Id_Fk == invoice.Invoice_Id))
        {
            return new ConflictObjectResult(new
            {
                status = false,
                message = "Счёт уже оплачен"
            });
        }

        _contextDb.Payments.Add(new Payment
        {
            Invoice_Id_Fk = invoice.Invoice_Id,
            User_Id_Fk = userId,
            Amount = invoice.Amount,
            Paid_At = DateTime.UtcNow,
            Payment_Method = request.Payment_Method
        });

        try
        {
            await _contextDb.SaveChangesAsync();
        }
        catch (DbUpdateException exception)
        {
            var databaseError = exception.GetBaseException() as PostgresException;

            if (databaseError == null)
            {
                throw;
            }

            if (databaseError.SqlState != "23505" && databaseError.SqlState != "40P01")
            {
                throw;
            }

            return new ConflictObjectResult(new
            {
                status = false,
                message = "Данные приёма уже изменены или счёт уже оплачен. Обновите страницу."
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
