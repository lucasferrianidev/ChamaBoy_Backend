namespace ChamaBoy.Data.Dtos;

public class PushRequestDto
{
    public string ExpoPushToken { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string TrampoId { get; set; } = string.Empty;
}
