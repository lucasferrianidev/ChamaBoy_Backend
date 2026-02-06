namespace ChamaBoy.Models;

public class PhoneVerification
{
    public int Id { get; set; }
    public string PhoneNumber { get; set; } = null!;
    public string CodeHash { get; set; } = null!;
    public string Salt { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public int Attempts { get; set; }
    public bool IsVerified { get; set; }
    public DateTime CreatedAt { get; set; }
}
