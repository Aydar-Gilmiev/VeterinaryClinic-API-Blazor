using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinaryAPI.Models;

public class VisitService
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int VisitService_Id { get; set; }

    [ForeignKey("Appointment")]
    public int Appointment_Id_Fk { get; set; }

    [ForeignKey("ClinicService")]
    public int Service_Id_Fk { get; set; }

    public string Service_Name { get; set; } = "";

    public int Quantity { get; set; }

    [Column(TypeName = "numeric(12,2)")]
    public decimal Price { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Appointment Appointment { get; set; } = null!;

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public ClinicService ClinicService { get; set; } = null!;
}
