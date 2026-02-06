namespace ChamaBoy.Data.Dtos;

public class CheckPhoneResultDto
{
    public bool Exists { get; set; }
    public bool Complete { get; set; }
    public string Message { get; set; }
}
