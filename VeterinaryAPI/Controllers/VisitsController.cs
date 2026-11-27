using Microsoft.AspNetCore.Mvc;
using VeterinaryAPI.Interfaces;
using VeterinaryAPI.Models;
using VeterinaryAPI.Requests;

namespace VeterinaryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VisitsController : ControllerBase
{
    private readonly IVisitService _service;

    public VisitsController(IVisitService service)
    {
        _service = service;
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, [FromQuery] int userId)
    {
        return await _service.GetAsync(id, userId);
    }

    [HttpPost("{id:int}/start")]
    public async Task<IActionResult> Start(int id, [FromQuery] int userId)
    {
        return await _service.StartAsync(id, userId);
    }

    [HttpPut("{id:int}/medical")]
    public async Task<IActionResult> Medical(int id, [FromBody] MedicalRequest request, [FromQuery] int userId)
    {
        return await _service.SaveMedicalAsync(id, userId, request);
    }

    [HttpPost("{id:int}/services")]
    public async Task<IActionResult> AddService(int id, [FromBody] VisitServiceRequest request, [FromQuery] int userId)
    {
        return await _service.AddServiceAsync(id, userId, request);
    }

    [HttpDelete("{id:int}/services/{serviceId:int}")]
    public async Task<IActionResult> RemoveService(int id, int serviceId, [FromQuery] int userId)
    {
        return await _service.RemoveServiceAsync(id, userId, serviceId);
    }

    [HttpPost("{id:int}/vaccinations")]
    public async Task<IActionResult> Vaccination(int id, [FromBody] VaccinationRequest request, [FromQuery] int userId)
    {
        return await _service.AddVaccinationAsync(id, userId, request);
    }

    [HttpPost("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id, [FromQuery] int userId)
    {
        return await _service.CompleteAsync(id, userId);
    }

    [HttpPost("{id:int}/invoice")]
    public async Task<IActionResult> Invoice(int id, [FromQuery] int userId)
    {
        return await _service.CreateInvoiceAsync(id, userId);
    }

    [HttpPost("{id:int}/payment")]
    public async Task<IActionResult> Payment(int id, [FromBody] PaymentRequest request, [FromQuery] int userId)
    {
        return await _service.PayAsync(id, userId, request);
    }
}
