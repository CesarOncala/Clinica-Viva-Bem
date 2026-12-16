using System.ComponentModel.DataAnnotations;
using ClinicaVivaBem.Enums;

namespace ClinicaVivaBem.Models;

public class Doctor : BaseModel
{
    [StringLength(13, MinimumLength = 11, ErrorMessage = "O telefone deve ter entre 11 e 13 caracteres")]
    [Display(Name = "Telefone")]
    [DataType(DataType.PhoneNumber)]
    [Required(ErrorMessage = "O campo telefone é obrigatório")]
    public string Phone { get; set; } = string.Empty;

    [StringLength(32, MinimumLength = 5, ErrorMessage = "O nome deve ter entre 5 e 32 caracteres")]
    [Display(Name = "Nome Completo")]
    [Required(ErrorMessage = "O nome é obrigatório!")]
    public string Name { get; set; } = string.Empty;

    public Especialidade Especialidade { get; set; }
}
