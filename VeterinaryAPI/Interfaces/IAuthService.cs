using Microsoft.AspNetCore.Mvc;
using VeterinaryAPI.Requests;

namespace VeterinaryAPI.Interfaces;

public interface IAuthService
{
    Task<IActionResult> AuthorizeAsync(AuthRequest request);
}
