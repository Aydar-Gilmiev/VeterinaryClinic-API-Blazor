using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinaryAPI.Models;

public class Patient
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Patient_Id { get; set; }

    public string Patient_Name { get; set; } = "";

    public string Species { get; set; } = "";

    public string Breed { get; set; } = "";

    public string Sex { get; set; } = "";

    public DateOnly? Birth_Date { get; set; }

    public string Notes { get; set; } = "";
    // Версия меняется при сохранении, чтобы одновременные правки не затирали друг друга.
    [ConcurrencyCheck]
    public int Edit_Version { get; set; }

}
