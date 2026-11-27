using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinaryAPI.Models;

public class ClinicService
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Service_Id { get; set; }

    public string Service_Name { get; set; } = "";

    [Column(TypeName = "numeric(12,2)")]
    public decimal Price { get; set; }

    public bool Is_Active { get; set; }
}
