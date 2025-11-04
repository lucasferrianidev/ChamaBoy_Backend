using ChamaBoy.Context;
using ChamaBoy.Data.Dtos;
using ChamaBoy.Models;
using ChamaBoy.Services;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ChamaBoy.Controllers;

[ApiController]
[Route("[controller]")]
public class NotificationController : ControllerBase
{
    private NotificationService _notificationService;
    private UserManager<Usuario> _userManager;
    private IHttpContextAccessor _httpContextAccessor;
    private ChamaBoyDbContext _context;

    public NotificationController(IHttpContextAccessor httpContextAccessor, UserManager<Usuario> userManager, NotificationService notificationService, ChamaBoyDbContext context)
    {
        _httpContextAccessor = httpContextAccessor;
        _userManager = userManager;
        _notificationService = notificationService;
        _context = context;
    }

    [HttpPost("send")]
    public async Task<IActionResult> SendNotification([FromBody] NotificationRequestDto request)
    {
        var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Firebase", "serviceAccountKey.json");
        using var stream = System.IO.File.OpenRead(path);

        var credential = await GoogleCredential.GetApplicationDefaultAsync(CancellationToken.None);

        if (credential.IsCreateScopedRequired)
        {
            credential = credential.CreateScoped(
            [
                "https://www.googleapis.com/auth/firebase.messaging"
            ]);
        }

        // inicializa o Firebase
        FirebaseApp app;
        if (FirebaseApp.DefaultInstance == null)
        {
            app = FirebaseApp.Create(new AppOptions()
            {
                Credential = credential,
            });
        }
        else
        {
            app = FirebaseApp.DefaultInstance;
        }

        // obtem token
        var accessToken = await credential.UnderlyingCredential.GetAccessTokenForRequestAsync();
        Console.WriteLine(accessToken);

        var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        var claimsPrincipal = _httpContextAccessor.HttpContext?.User;
        var user = await _userManager.GetUserAsync(claimsPrincipal);

        if (user == null)
        {
            throw new ApplicationException("Usuário não está logado!");
        }

        var fcmToken = _context.Users.FirstOrDefault(x => x.Id == request.UserIdDestination)?.FcmToken;

        var message = new
        {
            message = new
            {
                token = fcmToken,
                //notification = new
                //{
                //    title = request.Title,
                //    body = request.Body
                //},
                data = new
                {
                    title = request.Title,
                    body = request.Body,
                    screen = "Tabs",
                    //chatId = "123",
                    //customField = "valorExtra"
                },
                android = new
                {
                    priority = "HIGH",
                    notification = new
                    {
                        channel_id = "high_priority_channel",
                        click_action = "OPEN_CHAT_ACTIVITY"
                    }
                }
            }
        };

        var json = JsonSerializer.Serialize(message);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var projectId = "chamaboy-4fc82";
        var url = $"https://fcm.googleapis.com/v1/projects/{projectId}/messages:send";

        // envia pro Firebase
        var response = await httpClient.PostAsync(url, content);

        var errorContent = await response.Content.ReadAsStringAsync();
        Console.WriteLine(errorContent);

        return response.IsSuccessStatusCode
            ? Ok("Notificação enviada com sucesso")
            : StatusCode((int)response.StatusCode, response.Content);

    }

    [HttpPost("deviceToken")]
    public async Task<IActionResult> ReceiveFcmToken([FromBody] string fcmToken)
    {
        var result = await _notificationService.SaveFcmToken(fcmToken);

        Console.WriteLine($"FCM Token recebido: {fcmToken}");

        return Ok(new { message = "Token recebido com sucesso" });
    }
}
