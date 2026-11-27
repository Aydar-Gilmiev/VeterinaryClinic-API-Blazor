using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinaryAPI.Models;

public class Appointment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Appointment_Id { get; set; }

    [ForeignKey("Patient")]
    public int Patient_Id_Fk { get; set; }

    [ForeignKey("Doctor")]
    public int Doctor_Id_Fk { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime Start_Date { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime End_Date { get; set; }

    public string Reason { get; set; } = "";

    public string Status { get; set; } = "";

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Patient Patient { get; set; } = null!;

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public User Doctor { get; set; } = null!;

    // Версия меняется при сохранении, чтобы одновременные правки не затирали друг друга.
    [ConcurrencyCheck]
    public int Edit_Version { get; set; }
}
