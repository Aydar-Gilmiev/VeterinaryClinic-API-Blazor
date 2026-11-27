using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinaryAPI.Models;

[Index(nameof(Patient_Id_Fk), nameof(Owner_Id_Fk), IsUnique = true)]
public class PatientOwner
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int PatientOwner_Id { get; set; }

    [ForeignKey("Patient")]
    public int Patient_Id_Fk { get; set; }

    [ForeignKey("Owner")]
    public int Owner_Id_Fk { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Patient Patient { get; set; } = null!;

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Owner Owner { get; set; } = null!;
}
