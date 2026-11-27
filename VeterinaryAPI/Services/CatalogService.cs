using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinaryAPI.ContextDataBase;
using VeterinaryAPI.Interfaces;
using VeterinaryAPI.Models;
using VeterinaryAPI.Requests;
using VeterinaryAPI.Responses;

namespace VeterinaryAPI.Services;

public class CatalogService : ICatalogService
{
    private readonly ContextDb _contextDb;

    public CatalogService(ContextDb contextDb)
    {
        _contextDb = contextDb;
    }

    public async Task<IActionResult> GetAllAsync(int userId)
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

        var data = await _contextDb.ClinicServices.OrderBy(s => s.Service_Name).Select(s => new ServiceData
        {
            Service_Id = s.Service_Id,
            Service_Name = s.Service_Name,
            Price = s.Price,
            Is_Active = s.Is_Active
        })
        .ToListAsync();

        return new OkObjectResult(new
        {
            status = true,
            data = data
        });
    }

    public async Task<IActionResult> SaveAsync(int? id, ServiceRequest request, int userId)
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

        if (!ClinicRules.ValidPrice(request.Price))
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Цена должна быть от 0 до 10 000 000 с точностью до копейки"
            });
        }

        ClinicService? service;

        if (id == null)
        {
            service = new ClinicService();
        }
        else
        {
            service = await _contextDb.ClinicServices
                .FirstOrDefaultAsync(item => item.Service_Id == id);
        }

        if (service == null)
        {
            return new NotFoundObjectResult(new
            {
                status = false,
                message = "Услуга не найдена"
            });
        }

        service.Service_Name = request.Service_Name.Trim();
        service.Price = request.Price;
        service.Is_Active = request.Is_Active;

        if (id == null)
        {
            _contextDb.ClinicServices.Add(service);
        }

        await _contextDb.SaveChangesAsync();

        return new OkObjectResult(new
        {
            status = true,
            data = service.Service_Id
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
