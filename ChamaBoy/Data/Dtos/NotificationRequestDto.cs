namespace ChamaBoy.Data.Dtos;

public class NotificationRequestDto
{
    public string UserIdDestination { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
}
