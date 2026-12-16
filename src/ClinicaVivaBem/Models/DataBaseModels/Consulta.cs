using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaVivaBem.Models;

public class Consulta : BaseModel
{
    [Display(Name = "Horário da Consulta")]
    [Required(ErrorMessage = "Selecione uma data e hora válida!")]
    public DateTime Date { get; set; }

    [Display(Name = "Nome do Paciente")]
    [Required(ErrorMessage = "Selecione o Paciente!")]
    public int PatientId { get; set; }

    [ForeignKey(nameof(PatientId))]
    public virtual Patient? Patient { get; set; }

    [Display(Name = "Nome do Médico")]
    [Required(ErrorMessage = "Selecione o Médico!")]
    public int DoctorId { get; set; }

    [ForeignKey(nameof(DoctorId))]
    public virtual Doctor? Doctor { get; set; }
}
