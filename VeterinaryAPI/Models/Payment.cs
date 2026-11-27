using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinaryAPI.Models;

[Index(nameof(Invoice_Id_Fk), IsUnique = true)]
public class Payment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Payment_Id { get; set; }

    [ForeignKey("Invoice")]
    public int Invoice_Id_Fk { get; set; }

    [ForeignKey("User")]
    public int User_Id_Fk { get; set; }

    [Column(TypeName = "numeric(14,2)")]
    public decimal Amount { get; set; }

    public DateTime Paid_At { get; set; }

    public string Payment_Method { get; set; } = "";

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Invoice Invoice { get; set; } = null!;

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public User User { get; set; } = null!;
}
