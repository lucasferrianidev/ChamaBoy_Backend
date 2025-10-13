using Microsoft.AspNetCore.Authorization;

namespace ChamaBoy.Authorization
{
    public class NivelAcesso : IAuthorizationRequirement
    {
        public string Acesso { get; set; }

        public NivelAcesso(string acesso)
        {
            Acesso = acesso;
        }
    }
}
