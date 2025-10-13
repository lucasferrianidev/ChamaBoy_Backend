using System.ComponentModel.DataAnnotations;

namespace ChamaBoy.Data.Dtos;

public class LoginUsuarioDto
{

    [Required]
    public string PhoneNumber { get; set; }
    [Required]
    public string Password { get; set; }
}
