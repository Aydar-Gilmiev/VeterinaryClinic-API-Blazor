using Microsoft.AspNetCore.Mvc;
using VeterinaryAPI.Requests;

namespace VeterinaryAPI.Interfaces;

public interface ICatalogService
{
    Task<IActionResult> GetAllAsync(int userId);
    Task<IActionResult> SaveAsync(int? id, ServiceRequest request, int userId);
}
