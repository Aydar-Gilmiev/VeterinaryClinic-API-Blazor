using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinaryAPI.Models;

[Index(nameof(Login), IsUnique = true)]
public class User
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int User_Id { get; set; }

    public string User_Name { get; set; } = "";

    public string Login { get; set; } = "";

    public string Password { get; set; } = "";

    [ForeignKey("Role")]
    public int Role_Id_Fk { get; set; }

    public bool Is_Active { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Role Role { get; set; } = null!;
}
