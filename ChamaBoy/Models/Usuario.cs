using Microsoft.AspNetCore.Identity;

namespace ChamaBoy.Models;

public class Usuario : IdentityUser
{
    public string Name { get; set; }
    public string NivelAcesso { get; set; }
    public string? FcmToken { get; set; }
    public List<Trampo> Trampos { get; set; }
    public ICollection<UsuarioTrampo> UsuarioTrampos { get; set; } = new List<UsuarioTrampo>();
    public Usuario() : base() { }
}
