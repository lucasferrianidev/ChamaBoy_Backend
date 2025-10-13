using ChamaBoy.Enums;

namespace ChamaBoy.Models;

public class UsuarioTrampo
{
    public string UserId { get; set; } = String.Empty;
    public int TrampoId { get; set; }
    public DateTime Data { get; set; } = DateTime.UtcNow;
    public StatusTrampoEnum StatusTrampo { get; set; }

    public Usuario Usuario { get; set; }
    public Trampo Trampo { get; set; }
}
