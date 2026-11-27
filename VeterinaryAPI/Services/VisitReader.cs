using Microsoft.EntityFrameworkCore;
using VeterinaryAPI.ContextDataBase;
using VeterinaryAPI.Models;
using VeterinaryAPI.Responses;

namespace VeterinaryAPI.Services;

public class VisitReader
{
    private readonly ContextDb _contextDb;

    public VisitReader(ContextDb contextDb)
    {
        _contextDb = contextDb;
    }

    public async Task<VisitData?> GetAsync(int id, bool includeInvoice)
    {
        var appointment = await _contextDb.Appointments
            .Include(item => item.Patient)
            .Include(item => item.Doctor)
            .FirstOrDefaultAsync(item => item.Appointment_Id == id);

        if (appointment == null)
        {
            return null;
        }

        var medicalRecord = await _contextDb.MedicalRecords
            .FirstOrDefaultAsync(record => record.Appointment_Id_Fk == id);

        var services = await _contextDb.VisitServices
            .Where(service => service.Appointment_Id_Fk == id)
            .OrderBy(service => service.VisitService_Id)
            .ToListAsync();

        var vaccinations = await _contextDb.Vaccinations
            .Where(vaccination => vaccination.Appointment_Id_Fk == id)
            .ToListAsync();

        var data = new VisitData
        {
            Appointment = new AppointmentData
            {
                Appointment_Id = appointment.Appointment_Id,
                Patient_Id_Fk = appointment.Patient_Id_Fk,
                Patient_Name = appointment.Patient.Patient_Name,
                Doctor_Id_Fk = appointment.Doctor_Id_Fk,
                Doctor_Name = appointment.Doctor.User_Name,
                Start_Date = appointment.Start_Date,
                End_Date = appointment.End_Date,
                Reason = appointment.Reason,
                Status = appointment.Status
            }
        };

        if (medicalRecord != null)
        {
            data.Complaints = medicalRecord.Complaints;
            data.Examination = medicalRecord.Examination;
            data.Diagnosis = medicalRecord.Diagnosis;
            data.Prescriptions = medicalRecord.Prescriptions;
            data.Recommendations = medicalRecord.Recommendations;
        }

        foreach (var service in services)
        {
            var serviceData = new VisitServiceData
            {
                VisitService_Id = service.VisitService_Id,
                Service_Name = service.Service_Name,
                Quantity = service.Quantity,
                Price = service.Price
            };

            data.Services.Add(serviceData);
        }

        foreach (var vaccination in vaccinations)
        {
            var vaccinationData = new VaccinationData
            {
                Vaccination_Id = vaccination.Vaccination_Id,
                Vaccine_Name = vaccination.Vaccine_Name,
                Batch_Number = vaccination.Batch_Number,
                Vaccination_Date = vaccination.Vaccination_Date,
                Next_Date = vaccination.Next_Date,
                Doctor_Name = appointment.Doctor.User_Name
            };

            data.Vaccinations.Add(vaccinationData);
        }

        if (includeInvoice)
        {
            var invoice = await _contextDb.Invoices
                .FirstOrDefaultAsync(item => item.Appointment_Id_Fk == id);

            if (invoice != null)
            {
                var invoiceData = new InvoiceData
                {
                    Invoice_Id = invoice.Invoice_Id,
                    Amount = invoice.Amount,
                    Created_At = invoice.Created_At
                };

                var payment = await _contextDb.Payments
                    .FirstOrDefaultAsync(item => item.Invoice_Id_Fk == invoice.Invoice_Id);

                if (payment != null)
                {
                    invoiceData.Is_Paid = true;
                    invoiceData.Paid_At = payment.Paid_At;
                    invoiceData.Payment_Method = payment.Payment_Method;
                }

                data.Invoice = invoiceData;
            }
        }

        return data;
    }
}
