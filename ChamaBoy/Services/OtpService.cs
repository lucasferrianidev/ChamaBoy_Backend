// Services/OtpService.cs
using ChamaBoy.Context;
using ChamaBoy.Models;
using System;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;

public interface IOtpService
{
    Task SendOtpAsync(string phoneNumber);
    Task<bool> VerifyOtpAsync(string phoneNumber, string code);
}

public class OtpService : IOtpService
{
    private readonly ChamaBoyDbContext _db;
    private readonly IHttpClientFactory _httpFactory;
    private readonly IConfiguration _config;
    private readonly TimeSpan _expiry = TimeSpan.FromMinutes(7);

    public OtpService(ChamaBoyDbContext db, IHttpClientFactory httpFactory, IConfiguration config)
    {
        _db = db;
        _httpFactory = httpFactory;
        _config = config;
    }

    public async Task SendOtpAsync(string phoneNumber)
    {
        // rate-limiting checks (pseudo)
        var recent = _db.PhoneVerifications
                        .Where(p => p.PhoneNumber == phoneNumber && p.CreatedAt > DateTime.UtcNow.AddHours(-1))
                        .ToList();
        if (recent.Count >= 5) throw new InvalidOperationException("Too many requests");

        // Generate code
        var rng = RandomNumberGenerator.GetInt32(0, 1_000_000);
        var code = rng.ToString("D6"); // 6 digits

        // Salt + hash
        var saltBytes = RandomNumberGenerator.GetBytes(16);
        var salt = Convert.ToBase64String(saltBytes);
        var hash = ComputeHmac(code, salt);

        var verification = new PhoneVerification
        {
            //Id = Guid.NewGuid(),
            PhoneNumber = phoneNumber,
            CodeHash = hash,
            Salt = salt,
            ExpiresAt = DateTime.UtcNow.Add(_expiry),
            Attempts = 0,
            IsVerified = false
        };

        _db.PhoneVerifications.Add(verification);
        await _db.SaveChangesAsync();

        // Send via WhatsApp provider (generic)
        await SendWhatsAppMessage(phoneNumber, $"Seu código: {code} (válido por {_expiry.TotalMinutes} min)");
    }

    public async Task<bool> VerifyOtpAsync(string phoneNumber, string code)
    {
        var record = _db.PhoneVerifications
                        .Where(p => p.PhoneNumber == phoneNumber && !p.IsVerified)
                        .OrderByDescending(p => p.CreatedAt)
                        .FirstOrDefault();

        if (record == null) return false;
        if (record.ExpiresAt < DateTime.UtcNow) return false;
        if (record.Attempts >= 5) return false;

        var hash = ComputeHmac(code, record.Salt);
        if (hash == record.CodeHash)
        {
            record.IsVerified = true;
            await _db.SaveChangesAsync();
            // Optionally mark user verified in Users table and return true
            return true;
        }
        else
        {
            record.Attempts++;
            await _db.SaveChangesAsync();
            return false;
        }
    }

    private static string ComputeHmac(string code, string salt)
    {
        var key = Convert.FromBase64String(salt);
        using var hmac = new HMACSHA256(key);
        var bytes = Encoding.UTF8.GetBytes(code);
        var hash = hmac.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }

    private async Task SendWhatsAppMessage(string toPhone, string message)
    {
        //var client = _httpFactory.CreateClient();
        //// Example generic: POST to provider endpoint with necessary auth
        //var providerUrl = _config["WhatsApp:ProviderUrl"]; // configure in appsettings
        //var payload = new
        //{
        //    to = toPhone,
        //    type = "text",
        //    text = new { body = message }
        //};
        //var req = new HttpRequestMessage(HttpMethod.Post, providerUrl)
        //{
        //    Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
        //};
        //req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _config["WhatsApp:ApiKey"]);
        //var res = await client.SendAsync(req);
        //if (!res.IsSuccessStatusCode)
        //{
        //    // tratar: log e possivelmente throw para fallback
        //    throw new Exception("Failed to send WA message");
        //}
    }
}
