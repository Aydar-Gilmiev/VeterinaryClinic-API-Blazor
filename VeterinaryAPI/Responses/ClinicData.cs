namespace VeterinaryAPI.Responses;

public class EmployeeData
{
    public int User_Id { get; set; }

    public string User_Name { get; set; } = "";

    public string Login { get; set; } = "";

    public string Role { get; set; } = "";

    public bool Is_Active { get; set; }
}

public class OwnerData
{
    public int Owner_Id { get; set; }

    public string Owner_Name { get; set; } = "";

    public string Phone { get; set; } = "";

    public string Email { get; set; } = "";

    public string Address { get; set; } = "";
}

public class PatientData
{
    public int Patient_Id { get; set; }

    public string Patient_Name { get; set; } = "";

    public string Species { get; set; } = "";

    public string Breed { get; set; } = "";

    public string Sex { get; set; } = "";

    public DateOnly? Birth_Date { get; set; }

    public string Notes { get; set; } = "";

    public List<OwnerData> Owners { get; set; } = new();
}

public class AppointmentData
{
    public int Appointment_Id { get; set; }

    public int Patient_Id_Fk { get; set; }

    public string Patient_Name { get; set; } = "";

    public int Doctor_Id_Fk { get; set; }

    public string Doctor_Name { get; set; } = "";

    public DateTime Start_Date { get; set; }

    public DateTime End_Date { get; set; }

    public string Reason { get; set; } = "";

    public string Status { get; set; } = "";
}

public class ServiceData
{
    public int Service_Id { get; set; }

    public string Service_Name { get; set; } = "";

    public decimal Price { get; set; }

    public bool Is_Active { get; set; }
}

public class VisitServiceData
{
    public int VisitService_Id { get; set; }

    public string Service_Name { get; set; } = "";

    public int Quantity { get; set; }

    public decimal Price { get; set; }

    public decimal Total
    {
        get
        {
            return Price * Quantity;
        }
    }
}

public class VaccinationData
{
    public int Vaccination_Id { get; set; }

    public string Vaccine_Name { get; set; } = "";

    public string Batch_Number { get; set; } = "";

    public DateOnly Vaccination_Date { get; set; }

    public DateOnly? Next_Date { get; set; }

    public string Doctor_Name { get; set; } = "";
}

public class InvoiceData
{
    public int Invoice_Id { get; set; }

    public decimal Amount { get; set; }

    public DateTime Created_At { get; set; }

    public bool Is_Paid { get; set; }

    public DateTime? Paid_At { get; set; }

    public string Payment_Method { get; set; } = "";
}

public class VisitData
{
    public AppointmentData Appointment { get; set; } = new();

    public string Complaints { get; set; } = "";

    public string Examination { get; set; } = "";

    public string Diagnosis { get; set; } = "";

    public string Prescriptions { get; set; } = "";

    public string Recommendations { get; set; } = "";

    public List<VisitServiceData> Services { get; set; } = new();

    public List<VaccinationData> Vaccinations { get; set; } = new();

    public InvoiceData? Invoice { get; set; }

    public decimal Total
    {
        get
        {
            return Services.Sum(s => s.Total);
        }
    }
}

public class PatientHistoryData
{
    public PatientData Patient { get; set; } = new();

    public List<VisitData> Visits { get; set; } = new();

    public List<VaccinationData> Vaccinations { get; set; } = new();
}
