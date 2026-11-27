using Microsoft.AspNetCore.Mvc;
using VeterinaryAPI.Interfaces;
using VeterinaryAPI.Models;
using VeterinaryAPI.Requests;

namespace VeterinaryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _service;

    public AppointmentsController(IAppointmentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int userId, [FromQuery] DateOnly? date, [FromQuery] int? doctorId)
    {
        return await _service.GetAllAsync(date, doctorId, userId);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] AppointmentRequest request, [FromQuery] int userId)
    {
        return await _service.SaveAsync(null, request, userId);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] AppointmentRequest request, [FromQuery] int userId)
    {
        return await _service.SaveAsync(id, request, userId);
    }

    [HttpPost("{id:int}/waiting")]
    public async Task<IActionResult> Waiting(int id, [FromQuery] int userId)
    {
        return await _service.ChangeStatusAsync(id, AppointmentStatuses.Waiting, userId);
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, [FromQuery] int userId)
    {
        return await _service.ChangeStatusAsync(id, AppointmentStatuses.Cancelled, userId);
    }
}
