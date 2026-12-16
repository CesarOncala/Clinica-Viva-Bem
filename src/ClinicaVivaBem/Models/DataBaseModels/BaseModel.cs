using System.ComponentModel.DataAnnotations;

namespace ClinicaVivaBem.Models;

public abstract class BaseModel
{
    [Key]
    public int Id { get; set; }

    public DateTime DateCreate { get; set; }

    public DateTime LastUpdate { get; set; }
}
