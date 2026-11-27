using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinaryAPI.Models;

public class Vaccination
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Vaccination_Id { get; set; }

    [ForeignKey("Appointment")]
    public int Appointment_Id_Fk { get; set; }

    public string Vaccine_Name { get; set; } = "";

    public string Batch_Number { get; set; } = "";

    public DateOnly Vaccination_Date { get; set; }

    public DateOnly? Next_Date { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Appointment Appointment { get; set; } = null!;
}
