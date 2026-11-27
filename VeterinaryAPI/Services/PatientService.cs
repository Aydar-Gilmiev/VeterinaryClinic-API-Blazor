using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinaryAPI.ContextDataBase;
using VeterinaryAPI.Interfaces;
using VeterinaryAPI.Models;
using VeterinaryAPI.Requests;
using VeterinaryAPI.Responses;

namespace VeterinaryAPI.Services;

public class PatientService : IPatientService
{
    private readonly ContextDb _contextDb;
    private readonly VisitReader _visitReader;

    public PatientService(ContextDb contextDb, VisitReader visitReader)
    {
        _contextDb = contextDb;
        _visitReader = visitReader;
    }

    private async Task<PatientData> GetPatientData(Patient patient)
    {
        var links = await _contextDb.PatientOwners
            .Include(link => link.Owner)
            .Where(link => link.Patient_Id_Fk == patient.Patient_Id)
            .ToListAsync();

        var data = new PatientData
        {
            Patient_Id = patient.Patient_Id,
            Patient_Name = patient.Patient_Name,
            Species = patient.Species,
            Breed = patient.Breed,
            Sex = patient.Sex,
            Birth_Date = patient.Birth_Date,
            Notes = patient.Notes
        };

        foreach (var link in links)
        {
            var owner = link.Owner;

            data.Owners.Add(new OwnerData
            {
                Owner_Id = owner.Owner_Id,
                Owner_Name = owner.Owner_Name,
                Phone = owner.Phone,
                Email = owner.Email,
                Address = owner.Address
            });
        }

        return data;
    }

    public async Task<IActionResult> GetAllAsync(string? search, int userId)
    {
        var role = await GetRole(userId);

        if (role == null)
        {
            return new UnauthorizedObjectResult(new
            {
                status = false,
                message = "Пользователь не авторизован"
            });
        }

        List<Patient> patients;

        if (role == "Doctor")
        {
            var patientIds = await _contextDb.Appointments
                .Where(appointment => appointment.Doctor_Id_Fk == userId)
                .Select(appointment => appointment.Patient_Id_Fk)
                .Distinct()
                .ToListAsync();

            patients = await _contextDb.Patients
                .Where(patient => patientIds.Contains(patient.Patient_Id))
                .OrderBy(patient => patient.Patient_Name)
                .ToListAsync();
        }
        else
        {
            patients = await _contextDb.Patients
                .OrderBy(patient => patient.Patient_Name)
                .ToListAsync();
        }

        var data = new List<PatientData>();

        foreach (var patient in patients)
        {
            var patientData = await GetPatientData(patient);

            data.Add(patientData);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var text = search.Trim().ToLower();

            data = data.Where(patient => patient.Patient_Name.ToLower().Contains(text)
                || patient.Owners.Any(owner => owner.Owner_Name.ToLower().Contains(text)))
                .ToList();
        }

        return new OkObjectResult(new
        {
            status = true,
            data = data
        });
    }

    public async Task<IActionResult> SaveAsync(int? id, PatientRequest request, int userId)
    {
        var role = await GetRole(userId);

        if (role == null)
        {
            return new UnauthorizedObjectResult(new
            {
                status = false,
                message = "Пользователь не авторизован"
            });
        }

        if (role != "Registrar")
        {
            return AccessDenied();
        }

        var ownerIds = request.Owner_Ids.Distinct().ToList();

        var owners = await _contextDb.Owners
            .Where(owner => ownerIds.Contains(owner.Owner_Id))
            .ToListAsync();

        if (ownerIds.Count == 0 || owners.Count != ownerIds.Count)
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Выберите хотя бы одного существующего владельца"
            });
        }

        if (request.Birth_Date > DateOnly.FromDateTime(DateTime.Today))
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Дата рождения не может быть в будущем"
            });
        }

        if (request.Sex != "Самец" && request.Sex != "Самка" && request.Sex != "Не указан")
        {
            return new BadRequestObjectResult(new
            {
                status = false,
                message = "Выберите пол питомца"
            });
        }

        Patient? patient;

        if (id == null)
        {
            patient = new Patient();
        }
        else
        {
            patient = await _contextDb.Patients
                .FirstOrDefaultAsync(item => item.Patient_Id == id);
        }

        if (patient == null)
        {
            return new NotFoundObjectResult(new
            {
                status = false,
                message = "Питомец не найден"
            });
        }

        patient.Patient_Name = request.Patient_Name.Trim();
        patient.Species = request.Species.Trim();
        patient.Breed = request.Breed.Trim();
        patient.Sex = request.Sex;
        patient.Birth_Date = request.Birth_Date;
        patient.Notes = request.Notes.Trim();
        patient.Edit_Version = patient.Edit_Version + 1;

        var links = await _contextDb.PatientOwners
            .Where(link => link.Patient_Id_Fk == patient.Patient_Id)
            .ToListAsync();

        foreach (var link in links)
        {
            if (!ownerIds.Contains(link.Owner_Id_Fk))
            {
                _contextDb.PatientOwners.Remove(link);
            }
        }

        if (id == null)
        {
            _contextDb.Patients.Add(patient);
        }

        foreach (var ownerId in ownerIds)
        {
            var existingLink = links.FirstOrDefault(link => link.Owner_Id_Fk == ownerId);

            if (existingLink == null)
            {
                var newLink = new PatientOwner
                {
                    Patient = patient,
                    Owner_Id_Fk = ownerId
                };

                _contextDb.PatientOwners.Add(newLink);
            }
        }

        // Карточка и связи с владельцами сохраняются одной операцией.
        try
        {
            await _contextDb.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return new ConflictObjectResult(new
            {
                status = false,
                message = "Данные уже изменены другим запросом. Обновите страницу."
            });
        }

        return new OkObjectResult(new
        {
            status = true,
            data = patient.Patient_Id
        });
    }

    public async Task<IActionResult> GetHistoryAsync(int id, int userId)
    {
        var role = await GetRole(userId);

        if (role == null)
        {
            return new UnauthorizedObjectResult(new
            {
                status = false,
                message = "Пользователь не авторизован"
            });
        }

        var patient = await _contextDb.Patients
            .FirstOrDefaultAsync(item => item.Patient_Id == id);

        if (patient == null)
        {
            return new NotFoundObjectResult(new
            {
                status = false,
                message = "Питомец не найден"
            });
        }

        if (role == "Doctor")
        {
            var hasAppointment = await _contextDb.Appointments
                .AnyAsync(appointment => appointment.Patient_Id_Fk == id
                    && appointment.Doctor_Id_Fk == userId);

            if (!hasAppointment)
            {
                return AccessDenied();
            }
        }

        var query = _contextDb.Appointments
            .Where(appointment => appointment.Patient_Id_Fk == id);

        if (role == "Doctor")
        {
            query = query.Where(appointment => appointment.Doctor_Id_Fk == userId);
        }

        var appointments = await query
            .OrderByDescending(appointment => appointment.Start_Date)
            .ToListAsync();

        var history = new PatientHistoryData
        {
            Patient = await GetPatientData(patient)
        };

        foreach (var appointment in appointments)
        {
            var visit = await _visitReader.GetAsync(appointment.Appointment_Id, role != "Doctor");

            if (visit != null)
            {
                history.Visits.Add(visit);
                history.Vaccinations.AddRange(visit.Vaccinations);
            }
        }

        history.Vaccinations = history.Vaccinations
            .OrderByDescending(vaccination => vaccination.Vaccination_Date)
            .ToList();

        return new OkObjectResult(new
        {
            status = true,
            data = history
        });
    }

    private async Task<string?> GetRole(int userId)
    {
        var user = await _contextDb.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.User_Id == userId && u.Is_Active);

        if (user == null)
        {
            return null;
        }

        return user.Role.Role_Name;
    }

    private IActionResult AccessDenied()
    {
        return new ObjectResult(new
        {
            status = false,
            message = "Недостаточно прав"
        })
        {
            StatusCode = 403
        };
    }
}
