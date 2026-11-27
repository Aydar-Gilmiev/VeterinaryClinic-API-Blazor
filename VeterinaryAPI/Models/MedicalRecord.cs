using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinaryAPI.Models;

[Index(nameof(Appointment_Id_Fk), IsUnique = true)]
public class MedicalRecord
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int MedicalRecord_Id { get; set; }

    [ForeignKey("Appointment")]
    public int Appointment_Id_Fk { get; set; }

    public string Complaints { get; set; } = "";

    public string Examination { get; set; } = "";

    public string Diagnosis { get; set; } = "";

    public string Prescriptions { get; set; } = "";

    public string Recommendations { get; set; } = "";

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Appointment Appointment { get; set; } = null!;
}
