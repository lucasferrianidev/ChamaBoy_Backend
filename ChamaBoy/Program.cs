using ChamaBoy.Authorization;
using ChamaBoy.Context;
using ChamaBoy.Hubs;
using ChamaBoy.Models;
using ChamaBoy.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Debug);

builder.Services.AddHttpClient();
builder.Services.AddHealthChecks();

// Add services to the container.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", // Nome da política, pode ser qualquer um
        builder =>
        {
            builder
                .AllowAnyOrigin()
                .AllowAnyMethod() // Permite qualquer método HTTP (GET, POST, PUT, etc.)
                .AllowAnyHeader() // Permite qualquer cabeçalho
                .SetIsOriginAllowed(_ => true);
        });
});
builder.Services.AddControllers()
    .AddJsonOptions(opt =>
    {
        opt.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        opt.JsonSerializerOptions.MaxDepth = 64; // aumentar limite
    });
builder.Services
    .AddIdentity<Usuario, IdentityRole>()
    .AddEntityFrameworkStores<ChamaBoyDbContext>()
    .AddDefaultTokenProviders();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<TrampoService>();
builder.Services.AddScoped<FirebaseService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddSignalR()
    .AddJsonProtocol(options =>
    {
        options.PayloadSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.PayloadSerializerOptions.MaxDepth = 64;
    });
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("KJHkGgygGiLucasFodaoyugYGgiyigfY5445yh")),
        ValidateAudience = false,
        ValidateIssuer = false,
        ClockSkew = TimeSpan.Zero,
        ValidateLifetime = true
    };
});
//builder.Services.AddAuthorization(ops =>
//{
//    ops.AddPolicy("NivelAcesso", policy => policy.AddRequirements(new NivelAcesso("user")));
//    ops.AddPolicy("NivelAcesso", policy => policy.AddRequirements(new NivelAcesso("admin")));
//});
builder.Services.AddSingleton<IAuthorizationHandler, NivelAcessoAuthorization>();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ChamaBoyDbContext>(options =>
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 36))));

Console.WriteLine("==================================");
Console.WriteLine(connectionString);
Console.WriteLine("=================================="); 

builder.Services.AddHostedService<AtualizaStatusEmAndamentoBGService>();
builder.Services.AddHostedService<AtualizaStatusTerminadoBGService>();
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = true; // ! @ # etc.
});
var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}
app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ChamaBoyDbContext>();

    db.Database.Migrate();
}
app.MapHealthChecks("/health");
app.MapControllers();
app.MapHub<TrampoHub>("/trampohub").RequireCors("AllowAll");
app.Run();
