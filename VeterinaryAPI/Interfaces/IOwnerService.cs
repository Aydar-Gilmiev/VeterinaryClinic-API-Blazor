using Microsoft.AspNetCore.Mvc;
using VeterinaryAPI.Requests;

namespace VeterinaryAPI.Interfaces;

public interface IOwnerService
{
    Task<IActionResult> GetAllAsync(string? search, int userId);
    Task<IActionResult> SaveAsync(int? id, OwnerRequest request, int userId);
}
