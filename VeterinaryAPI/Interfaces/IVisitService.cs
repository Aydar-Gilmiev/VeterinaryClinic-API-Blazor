using Microsoft.AspNetCore.Mvc;
using VeterinaryAPI.Requests;

namespace VeterinaryAPI.Interfaces;

public interface IVisitService
{
    Task<IActionResult> GetAsync(int id, int userId);
    Task<IActionResult> StartAsync(int id, int userId);
    Task<IActionResult> SaveMedicalAsync(int id, int userId, MedicalRequest request);
    Task<IActionResult> AddServiceAsync(int id, int userId, VisitServiceRequest request);
    Task<IActionResult> RemoveServiceAsync(int id, int userId, int serviceId);
    Task<IActionResult> AddVaccinationAsync(int id, int userId, VaccinationRequest request);
    Task<IActionResult> CompleteAsync(int id, int userId);
    Task<IActionResult> CreateInvoiceAsync(int id, int userId);
    Task<IActionResult> PayAsync(int id, int userId, PaymentRequest request);
}
