using System.ComponentModel.DataAnnotations;

namespace ChamaBoy.Data.Dtos;

public class CreateTrampoDto
{
    public int Id { get; set; }
    public string Local { get; set; }
    public DateOnly DataDoTrampo { get; set; }
    public TimeOnly HorarioInicio { get; set; }
    public TimeOnly HorarioFim { get; set; }
    public decimal Diaria { get; set; }
    public string Janta { get; set; }
    public decimal TaxaMinima { get; set; }
    public decimal TaxaMaxima { get; set; }
    public string Cidade { get; set; }
    public string? UserId { get; set; }
}
