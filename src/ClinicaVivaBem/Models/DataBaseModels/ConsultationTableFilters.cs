namespace ClinicaVivaBem.Models;

/// <summary>Filters sent by the appointments DataTable.</summary>
public class ConsultationTableFilters
{
    public DateTime? DateStart { get; set; }
    public DateTime? DateEnd { get; set; }
    public string? Patient { get; set; }
    public string? Doctor { get; set; }
}
