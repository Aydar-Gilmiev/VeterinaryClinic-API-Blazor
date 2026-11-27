using System.Net.Mail;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinaryAPI.ContextDataBase;
using VeterinaryAPI.Interfaces;
using VeterinaryAPI.Models;
using VeterinaryAPI.Requests;
using VeterinaryAPI.Responses;

namespace VeterinaryAPI.Services;

public class OwnerService : IOwnerService
{
    private readonly ContextDb _contextDb;

    public OwnerService(ContextDb contextDb)
    {
        _contextDb = contextDb;
    }

    public async Task<IActionResult> GetAllAsync(string? search, int userId)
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

        List<Owner> owners;

        if (role == "Doctor")
        {
            var patientIds = await _contextDb.Appointments
                .Where(appointment => appointment.Doctor_Id_Fk == userId)
                .Select(appointment => appointment.Patient_Id_Fk)
                .Distinct()
                .ToListAsync();

            var ownerIds = await _contextDb.PatientOwners
                .Where(link => patientIds.Contains(link.Patient_Id_Fk))
                .Select(link => link.Owner_Id_Fk)
                .Distinct()
                .ToListAsync();

            owners = await _contextDb.Owners
                .Where(owner => ownerIds.Contains(owner.Owner_Id))
                .ToListAsync();
        }
        else
        {
            owners = await _contextDb.Owners.ToListAsync();
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var text = search.Trim().ToLower();
            owners = owners
                .Where(owner => owner.Owner_Name.ToLower().Contains(text) || owner.Phone.Contains(text))
                .ToList();
        }

        var data = owners
            .OrderBy(owner => owner.Owner_Name)
            .Select(owner => new OwnerData
            {
                Owner_Id = owner.Owner_Id,
                Owner_Name = owner.Owner_Name,
                Phone = owner.Phone,
                Email = owner.Email,
                Address = owner.Address
            })
            .ToList();

        return new OkObjectResult(new
        {
            status = true,
            data = data
        });
    }

    public async Task<IActionResult> SaveAsync(int? id, OwnerRequest request, int userId)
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

        if (!string.IsNullOrWhiteSpace(request.Email) && !MailAddress.TryCreate(request.Email, out _))
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Некорректный email"
            });
        }

        Owner? owner;

        if (id == null)
        {
            owner = new Owner();
        }
        else
        {
            owner = await _contextDb.Owners
                .FirstOrDefaultAsync(item => item.Owner_Id == id);
        }

        if (owner == null)
        {
            return new NotFoundObjectResult(new
            {
                status = false,
                message = "Владелец не найден"
            });
        }

        owner.Owner_Name = request.Owner_Name.Trim();
        owner.Phone = request.Phone.Trim();
        owner.Email = request.Email.Trim();
        owner.Address = request.Address.Trim();

        if (id == null)
        {
            _contextDb.Owners.Add(owner);
        }

        await _contextDb.SaveChangesAsync();

        return new OkObjectResult(new
        {
            status = true,
            data = owner.Owner_Id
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
