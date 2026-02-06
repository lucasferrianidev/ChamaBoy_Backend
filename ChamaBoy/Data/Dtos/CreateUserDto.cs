namespace ChamaBoy.Data.Dtos;

public class CreateUserDto
{
    public string PhoneNumber { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
}
