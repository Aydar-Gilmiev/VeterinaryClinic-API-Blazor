using Microsoft.AspNetCore.Mvc;
using VeterinaryAPI.Requests;

namespace VeterinaryAPI.Interfaces;

public interface IPatientService
{
    Task<IActionResult> GetAllAsync(string? search, int userId);
    Task<IActionResult> GetHistoryAsync(int id, int userId);
    Task<IActionResult> SaveAsync(int? id, PatientRequest request, int userId);
}
