using System.ComponentModel.DataAnnotations;

namespace ClinicaVivaBem.Models;

public class Patient : BaseModel
{
    [StringLength(32, MinimumLength = 5, ErrorMessage = "O nome deve ter entre 5 e 32 caracteres")]
    [Display(Name = "Nome Completo")]
    [Required(ErrorMessage = "O nome é obrigatório!")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Endereço")]
    [Required(ErrorMessage = "O endereço é obrigatório!")]
    public string Address { get; set; } = string.Empty;

    [StringLength(13, MinimumLength = 11, ErrorMessage = "O telefone deve ter entre 11 e 13 caracteres")]
    [Display(Name = "Telefone")]
    [DataType(DataType.PhoneNumber)]
    [Required(ErrorMessage = "O campo telefone é obrigatório")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Display(Name = "Data de Nascimento")]
    [Required(ErrorMessage = "A data de nascimento é obrigatória!")]
    public DateTime BirthDay { get; set; }
}
