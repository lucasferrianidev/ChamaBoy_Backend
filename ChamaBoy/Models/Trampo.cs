using ChamaBoy.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChamaBoy.Models
{
    public class Trampo
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public DateTime CriadoEm { get; set; }
        public string Local { get; set; }
        public DateOnly Data { get; set; }
        public TimeOnly HorarioInicio { get; set; }
        public TimeOnly HorarioFim { get; set; }
        public decimal Diaria { get; set; }
        public bool JantaInclusa { get; set; }
        public string? Janta { get; set; }
        public bool PrecisaBag { get; set; }
        public bool PrecisaInternet { get; set; }
        public decimal TaxaMinima { get; set; }
        public decimal TaxaMaxima { get; set; }
        public string Cidade { get; set; }
        public int CodIbge { get; set; }    
        public StatusTrampoEnum StatusTrampo { get; set; } = StatusTrampoEnum.Pendente;
        public string UserId { get; set; }
        public Usuario User { get; set; }
        public ICollection<UsuarioTrampo> UsuarioTrampo { get; set; } = new List<UsuarioTrampo>();
    }
}
