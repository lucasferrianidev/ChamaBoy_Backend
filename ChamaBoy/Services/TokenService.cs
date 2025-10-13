using ChamaBoy.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ChamaBoy.Services;

public class TokenService
{
    public string GenerateToken(Usuario usuario)
    {
        Claim[] claims = new Claim[]
        {
            new Claim(ClaimTypes.Name, usuario.UserName.ToString()),
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            //new Claim("HoraLogin", DateTime.UtcNow.ToString()),
            new Claim(ClaimTypes.AuthorizationDecision, usuario.NivelAcesso),
        };

        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("KJHkGgygGiLucasFodaoyugYGgiyigfY5445yh"));

        var signInCredentials = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            expires: DateTime.UtcNow.AddMinutes(30),
            claims: claims,
            signingCredentials: signInCredentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
