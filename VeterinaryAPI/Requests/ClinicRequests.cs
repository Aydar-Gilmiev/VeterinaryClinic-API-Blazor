using System.ComponentModel.DataAnnotations;

namespace VeterinaryAPI.Requests;

public class AuthRequest
{
    [Required(ErrorMessage = "Заполните обязательное поле"), MaxLength(100, ErrorMessage = "Поле слишком длинное: не более {1} символов")]
    public string Login { get; set; } = "";

    [Required(ErrorMessage = "Заполните обязательное поле"), MaxLength(200, ErrorMessage = "Поле слишком длинное: не более {1} символов")]
    public string Password { get; set; } = "";
}

public class EmployeeRequest
{
    [Required(ErrorMessage = "Заполните обязательное поле"), MaxLength(200, ErrorMessage = "Поле слишком длинное: не более {1} символов")]
    public string User_Name { get; set; } = "";

    [Required(ErrorMessage = "Заполните обязательное поле"), MaxLength(100, ErrorMessage = "Поле слишком длинное: не более {1} символов")]
    public string Login { get; set; } = "";

    [MaxLength(200, ErrorMessage = "Поле слишком длинное: не более {1} символов")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Заполните обязательное поле")]
    public string Role { get; set; } = "";

    public bool Is_Active { get; set; } = true;
}

public class OwnerRequest
{
    [Required(ErrorMessage = "Заполните обязательное поле"), MaxLength(200, ErrorMessage = "Поле слишком длинное: не более {1} символов")]
    public string Owner_Name { get; set; } = "";

    [Required(ErrorMessage = "Заполните обязательное поле"), MaxLength(40, ErrorMessage = "Поле слишком длинное: не более {1} символов")]
    public string Phone { get; set; } = "";

    [MaxLength(200, ErrorMessage = "Поле слишком длинное: не более {1} символов")]
    public string Email { get; set; } = "";

    [MaxLength(500, ErrorMessage = "Поле слишком длинное: не более {1} символов")]
    public string Address { get; set; } = "";
}

public class PatientRequest
{
    [Required(ErrorMessage = "Заполните обязательное поле"), MaxLength(100, ErrorMessage = "Поле слишком длинное: не более {1} символов")]
    public string Patient_Name { get; set; } = "";

    [Required(ErrorMessage = "Заполните обязательное поле"), MaxLength(100, ErrorMessage = "Поле слишком длинное: не более {1} символов")]
    public string Species { get; set; } = "";

    [MaxLength(100, ErrorMessage = "Поле слишком длинное: не более {1} символов")]
    public string Breed { get; set; } = "";

    [Required(ErrorMessage = "Заполните обязательное поле")]
    public string Sex { get; set; } = "Не указан";

    public DateOnly? Birth_Date { get; set; }

    [MaxLength(2000, ErrorMessage = "Поле слишком длинное: не более {1} символов")]
    public string Notes { get; set; } = "";

    [Required(ErrorMessage = "Заполните обязательное поле"), MinLength(1, ErrorMessage = "Выберите хотя бы одного владельца")]
    public List<int> Owner_Ids { get; set; } = new();
}

public class AppointmentRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Выберите значение из списка")]
    public int Patient_Id_Fk { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Выберите значение из списка")]
    public int Doctor_Id_Fk { get; set; }

    public DateTime Start_Date { get; set; }

    public DateTime End_Date { get; set; }

    [Required(ErrorMessage = "Заполните обязательное поле"), MaxLength(1000, ErrorMessage = "Поле слишком длинное: не более {1} символов")]
    public string Reason { get; set; } = "";
}

public class MedicalRequest
{
    [Required(ErrorMessage = "Заполните обязательное поле"), MaxLength(5000, ErrorMessage = "Поле слишком длинное: не более {1} символов")]
    public string Complaints { get; set; } = "";

    [Required(ErrorMessage = "Заполните обязательное поле"), MaxLength(5000, ErrorMessage = "Поле слишком длинное: не более {1} символов")]
    public string Examination { get; set; } = "";

    [Required(ErrorMessage = "Заполните обязательное поле"), MaxLength(2000, ErrorMessage = "Поле слишком длинное: не более {1} символов")]
    public string Diagnosis { get; set; } = "";

    [MaxLength(5000, ErrorMessage = "Поле слишком длинное: не более {1} символов")]
    public string Prescriptions { get; set; } = "";

    [MaxLength(5000, ErrorMessage = "Поле слишком длинное: не более {1} символов")]
    public string Recommendations { get; set; } = "";
}

public class ServiceRequest
{
    [Required(ErrorMessage = "Заполните обязательное поле"), MaxLength(200, ErrorMessage = "Поле слишком длинное: не более {1} символов")]
    public string Service_Name { get; set; } = "";

    [Range(typeof(decimal), "0", "10000000", ErrorMessage = "Цена должна быть от 0 до 10 000 000")]
    public decimal Price { get; set; }

    public bool Is_Active { get; set; } = true;
}

public class VisitServiceRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Выберите значение из списка")]
    public int Service_Id_Fk { get; set; }

    [Range(1, 100, ErrorMessage = "Количество должно быть от 1 до 100")]
    public int Quantity { get; set; } = 1;
}

public class VaccinationRequest
{
    [Required(ErrorMessage = "Заполните обязательное поле"), MaxLength(200, ErrorMessage = "Поле слишком длинное: не более {1} символов")]
    public string Vaccine_Name { get; set; } = "";

    [Required(ErrorMessage = "Заполните обязательное поле"), MaxLength(100, ErrorMessage = "Поле слишком длинное: не более {1} символов")]
    public string Batch_Number { get; set; } = "";

    public DateOnly Vaccination_Date { get; set; }

    public DateOnly? Next_Date { get; set; }
}

public class PaymentRequest
{
    [Required(ErrorMessage = "Заполните обязательное поле")]
    public string Payment_Method { get; set; } = "Карта";
}
