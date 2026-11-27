using Microsoft.AspNetCore.Mvc;
using VeterinaryAPI.Interfaces;
using VeterinaryAPI.Models;
using VeterinaryAPI.Requests;

namespace VeterinaryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
        _service = service;
    }

    [HttpPost("/auth")]
    public async Task<IActionResult> Auth([FromBody] AuthRequest request)
    {
        return await _service.AuthorizeAsync(request);
    }
}
