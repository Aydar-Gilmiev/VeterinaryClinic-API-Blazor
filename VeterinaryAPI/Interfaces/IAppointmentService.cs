using Microsoft.AspNetCore.Mvc;
using VeterinaryAPI.Requests;

namespace VeterinaryAPI.Interfaces;

public interface IAppointmentService
{
    Task<IActionResult> GetAllAsync(DateOnly? date, int? doctorId, int userId);
    Task<IActionResult> SaveAsync(int? id, AppointmentRequest request, int userId);
    Task<IActionResult> ChangeStatusAsync(int id, string status, int userId);
}
