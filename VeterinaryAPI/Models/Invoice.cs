using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinaryAPI.Models;

[Index(nameof(Appointment_Id_Fk), IsUnique = true)]
public class Invoice
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Invoice_Id { get; set; }

    [ForeignKey("Appointment")]
    public int Appointment_Id_Fk { get; set; }

    [Column(TypeName = "numeric(14,2)")]
    public decimal Amount { get; set; }

    public DateTime Created_At { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Appointment Appointment { get; set; } = null!;
}
