using Microsoft.AspNetCore.Mvc;
using VeterinaryAPI.Interfaces;
using VeterinaryAPI.Models;
using VeterinaryAPI.Requests;

namespace VeterinaryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _service;

    public PatientsController(IPatientService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int userId, [FromQuery] string? search)
    {
        return await _service.GetAllAsync(search, userId);
    }

    [HttpGet("{id:int}/history")]
    public async Task<IActionResult> History(int id, [FromQuery] int userId)
    {
        return await _service.GetHistoryAsync(id, userId);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] PatientRequest request, [FromQuery] int userId)
    {
        return await _service.SaveAsync(null, request, userId);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] PatientRequest request, [FromQuery] int userId)
    {
        return await _service.SaveAsync(id, request, userId);
    }
}
