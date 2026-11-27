using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using VeterinaryAPI.ContextDataBase;
using VeterinaryAPI.Interfaces;
using VeterinaryAPI.Models;
using VeterinaryAPI.Requests;
using VeterinaryAPI.Responses;

namespace VeterinaryAPI.Services;

public class EmployeeService : IEmployeeService
{
    private readonly ContextDb _contextDb;

    public EmployeeService(ContextDb contextDb)
    {
        _contextDb = contextDb;
    }

    public async Task<IActionResult> GetAllAsync(bool doctorsOnly, int userId)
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

        if (!doctorsOnly && role != "Admin")
        {
            return AccessDenied();
        }

        var query = _contextDb.Users.Select(user => new EmployeeData
        {
            User_Id = user.User_Id,
            User_Name = user.User_Name,
            Login = user.Login,
            Role = user.Role.Role_Name,
            Is_Active = user.Is_Active
        });

        if (role == "Doctor")
        {
            query = query.Where(user => user.User_Id == userId);
        }

        if (doctorsOnly)
        {
            query = query.Where(user => user.Role == "Doctor" && user.Is_Active);
        }

        var employees = await query
            .OrderBy(user => user.User_Name)
            .ToListAsync();

        return new OkObjectResult(new
        {
            status = true,
            data = employees
        });
    }

    public async Task<IActionResult> SaveAsync(int? id, EmployeeRequest request, int userId)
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

        if (role != "Admin")
        {
            return AccessDenied();
        }

        var selectedRole = await _contextDb.Roles.FirstOrDefaultAsync(r => r.Role_Name == request.Role);

        if (selectedRole == null)
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Выберите существующую роль"
            });
        }

        var login = request.Login.Trim().ToLowerInvariant();

        if (await _contextDb.Users.AnyAsync(u => u.Login == login && u.User_Id != id))
        {
            return new ConflictObjectResult(new
            {
                status = false,
                message = "Логин занят"
            });
        }

        if ((id == null || request.Password.Length > 0) && request.Password.Length < 8)
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Пароль должен содержать не менее 8 символов"
            });
        }

        if (id == userId && (!request.Is_Active || request.Role != Roles.Admin))
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Нельзя отключить свою учётную запись или изменить свою роль"
            });
        }

        User? user;

        if (id == null)
        {
            user = new User();
        }
        else
        {
            user = await _contextDb.Users
                .FirstOrDefaultAsync(item => item.User_Id == id);
        }

        if (user == null)
        {
            return new NotFoundObjectResult(new
            {
                status = false,
                message = "Сотрудник не найден"
            });
        }

        var roleChanged = user.Role_Id_Fk != selectedRole.Role_Id;

        if (id != null && (roleChanged || !request.Is_Active))
        {
            var hasActiveAppointments = await _contextDb.Appointments
                .AnyAsync(appointment => appointment.Doctor_Id_Fk == id
                    && (appointment.Status == AppointmentStatuses.Planned
                        || appointment.Status == AppointmentStatuses.Waiting
                        || appointment.Status == AppointmentStatuses.InProgress));

            if (hasActiveAppointments)
            {
                return new ConflictObjectResult(new
                {
                    status = false,
                    message = "Сначала перенесите или завершите активные приёмы врача"
                });
            }
        }

        user.User_Name = request.User_Name.Trim();
        user.Login = login;
        user.Role_Id_Fk = selectedRole.Role_Id;
        user.Is_Active = request.Is_Active;

        if (request.Password.Length > 0)
        {
            user.Password = request.Password;
        }

        if (id == null)
        {
            _contextDb.Users.Add(user);
        }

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

            if (databaseError.SqlState != "23505")
            {
                throw;
            }

            return new ConflictObjectResult(new
            {
                status = false,
                message = "Сотрудник с таким логином уже существует."
            });
        }

        return new OkObjectResult(new
        {
            status = true,
            data = user.User_Id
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
