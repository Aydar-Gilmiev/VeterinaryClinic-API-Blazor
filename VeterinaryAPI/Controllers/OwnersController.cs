using Microsoft.AspNetCore.Mvc;
using VeterinaryAPI.Interfaces;
using VeterinaryAPI.Models;
using VeterinaryAPI.Requests;

namespace VeterinaryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OwnersController : ControllerBase
{
    private readonly IOwnerService _service;

    public OwnersController(IOwnerService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int userId, [FromQuery] string? search)
    {
        return await _service.GetAllAsync(search, userId);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] OwnerRequest request, [FromQuery] int userId)
    {
        return await _service.SaveAsync(null, request, userId);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] OwnerRequest request, [FromQuery] int userId)
    {
        return await _service.SaveAsync(id, request, userId);
    }
}
