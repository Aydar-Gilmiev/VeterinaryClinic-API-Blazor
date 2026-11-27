using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinaryAPI.ContextDataBase;
using VeterinaryAPI.Interfaces;
using VeterinaryAPI.Requests;
using VeterinaryAPI.Responses;

namespace VeterinaryAPI.Services;

public class AuthService : IAuthService
{
    private readonly ContextDb _contextDb;

    public AuthService(ContextDb contextDb)
    {
        _contextDb = contextDb;
    }

    public async Task<IActionResult> AuthorizeAsync(AuthRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Login) || string.IsNullOrWhiteSpace(request.Password))
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Заполните логин и пароль"
            });
        }

        var login = request.Login.Trim().ToLowerInvariant();

        var user = await _contextDb.Users
            .Include(item => item.Role)
            .FirstOrDefaultAsync(u => u.Login == login && u.Password == request.Password && u.Is_Active);

        if (user == null)
        {
            return new UnauthorizedObjectResult(new
            {
                status = false,
                message = "Неверный логин или пароль"
            });
        }

        var userData = new EmployeeData
        {
            User_Id = user.User_Id,
            User_Name = user.User_Name,
            Login = user.Login,
            Role = user.Role.Role_Name,
            Is_Active = user.Is_Active
        };

        return new OkObjectResult(new
        {
            status = true,
            data = userData
        });
    }
}
