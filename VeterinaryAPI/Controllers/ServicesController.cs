using Microsoft.AspNetCore.Mvc;
using VeterinaryAPI.Interfaces;
using VeterinaryAPI.Models;
using VeterinaryAPI.Requests;

namespace VeterinaryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController : ControllerBase
{
    private readonly ICatalogService _service;

    public ServicesController(ICatalogService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int userId)
    {
        return await _service.GetAllAsync(userId);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] ServiceRequest request, [FromQuery] int userId)
    {
        return await _service.SaveAsync(null, request, userId);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ServiceRequest request, [FromQuery] int userId)
    {
        return await _service.SaveAsync(id, request, userId);
    }
}
