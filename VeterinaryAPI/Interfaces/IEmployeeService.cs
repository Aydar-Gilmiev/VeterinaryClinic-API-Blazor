using Microsoft.AspNetCore.Mvc;
using VeterinaryAPI.Requests;

namespace VeterinaryAPI.Interfaces;

public interface IEmployeeService
{
    Task<IActionResult> GetAllAsync(bool doctorsOnly, int userId);
    Task<IActionResult> SaveAsync(int? id, EmployeeRequest request, int userId);
}
