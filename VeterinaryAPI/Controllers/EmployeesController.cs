using Microsoft.AspNetCore.Mvc;
using VeterinaryAPI.Interfaces;
using VeterinaryAPI.Models;
using VeterinaryAPI.Requests;

namespace VeterinaryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _service;

    public EmployeesController(IEmployeeService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int userId)
    {
        return await _service.GetAllAsync(false, userId);
    }

    [HttpGet("doctors")]
    public async Task<IActionResult> Doctors([FromQuery] int userId)
    {
        return await _service.GetAllAsync(true, userId);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] EmployeeRequest request, [FromQuery] int userId)
    {
        return await _service.SaveAsync(null, request, userId);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] EmployeeRequest request, [FromQuery] int userId)
    {
        return await _service.SaveAsync(id, request, userId);
    }
}
