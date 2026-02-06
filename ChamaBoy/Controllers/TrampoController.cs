using AutoMapper;
using ChamaBoy.Context;
using ChamaBoy.Data.Dtos;
using ChamaBoy.Models;
using ChamaBoy.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace ChamaBoy.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public class TrampoController : ControllerBase
{
    private readonly ChamaBoyDbContext _context;
    private readonly ChamaBoyDbContext _userContext;
    private IMapper _mapper;
    private TrampoService _trampoService;
    private IHttpContextAccessor _httpContextAccessor;
    private readonly HttpClient _httpClient;

    public TrampoController(ChamaBoyDbContext context, IMapper mapper, ChamaBoyDbContext userContext, TrampoService trampoService, IHttpContextAccessor httpContextAccessor, HttpClient httpClient)
    {
        _context = context;
        _mapper = mapper;
        _userContext = userContext;
        _trampoService = trampoService;
        _httpContextAccessor = httpContextAccessor;
        _httpClient = httpClient;
    }

    [HttpGet("meusTrampos")]
    public async Task<IEnumerable<ReadTrampoDto>> GetMeusTrampos()
    {
        return await _trampoService.GetMeusTrampos();
    }

    [HttpGet]
    public async Task<IEnumerable<ReadTrampoDto>> GetTramposDisponiveis()
    {
        return await _trampoService.GetTramposDisponiveis();
    }

    [HttpGet("tramposAceitos")]
    public async Task<IEnumerable<ReadTrampoDto>> GetTramposAceitos()
    {
        return await _trampoService.GetTramposAceitos();
    }

    [HttpGet("cidades/{ufDispositivo}")]
    public async Task<IEnumerable<ReadCidadeDto>> GetCities(string ufDispositivo)
    {
        return await _trampoService.GetCities(ufDispositivo);
    }

    [HttpGet("citiesDownload")]
    public async Task<IEnumerable<Cidade>> CitiesDownload()
    {
        return await _trampoService.CitiesDownload();
    }

    [HttpGet("{id}")]
    public IActionResult GetTrampoById(int id)
    {
        var trampo = _context.Trampos.FirstOrDefault(x => x.Id == id);
        if (trampo == null)
        {
            return NotFound();
        }
        return Ok(trampo);
    }

    [HttpPost]
    public async Task<IActionResult> AddTrampo([FromBody] CreateTrampoDto trampoDto)
    {
        var trampo = await _trampoService.CreateTrampo(trampoDto);
        return CreatedAtAction(nameof(GetTrampoById), new { id = trampo.Id }, trampo);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTrampo(int id, [FromBody] CreateTrampoDto trampoDto)
    {
        var trampo = await _trampoService.UpdateTrampo(trampoDto);
        return CreatedAtAction(nameof(GetTrampoById), new { id = id }, trampo);
    }

    [HttpPut("aceitouTrampo/{id}")]
    public async Task<IActionResult> AcceptedTrampo(int id, [FromBody] UpdateStatusTrampoDto dto)
    {

        var trampo = await _trampoService.AceitouTrampo(id, dto);
        return Ok(new
        {
            trampoId = trampo.Id,
            userIdAceitou = trampo.UsuarioTrampo.FirstOrDefault().UserId,
            novoStatus = trampo.StatusTrampo
        });
    }

    [HttpPut("boyConfirmed/{id}")]
    public async Task<IActionResult> BoyConfirmed(int id, [FromBody] UpdateStatusTrampoDto trampoDto)
    {
        var trampo = await _trampoService.BoyConfirmado(id, trampoDto);
        return Ok(new
        {
            trampoId = trampo.Id,
            userIdAceitou = trampo.UsuarioTrampo.FirstOrDefault().UserId,
            novoStatus = trampo.StatusTrampo
        });
    }

    [HttpPut("cancelTrampo/{id}")]
    public async Task<IActionResult> CancelTrampo(int id, [FromBody] UpdateStatusTrampoDto trampoDto)
    {
        var trampo = await _trampoService.CancelTrampo(id, trampoDto);
        return Ok(new
        {
            trampoId = trampo.Id,
            userIdAceitou = trampo.UsuarioTrampo.FirstOrDefault().UserId,
            novoStatus = trampo.StatusTrampo
        });
    }

    [HttpPut("rejectAccept/{id}")]
    public async Task<IActionResult> RejectAccept(int id, [FromBody] UpdateStatusTrampoDto trampoDto)
    {
        var trampo = await _trampoService.RejectAccept(id, trampoDto);
        return Ok(new
        {
            trampoId = trampo.Id,
            userIdAceitou = trampo.UsuarioTrampo.FirstOrDefault().UserId,
            novoStatus = trampo.StatusTrampo
        });
    }

    [HttpPost("sendNotification")]
    public async Task<IActionResult> SendNotification([FromBody] PushRequestDto request)
    {
        var message = new[]
        {
            new
            {
                to = request.ExpoPushToken,
                sound = "default",
                title = request.Title,
                body = request.Body,
                data = new { trampoId = request.TrampoId } // dados extras
            }
        };

        var json = JsonSerializer.Serialize(message);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync("https://exp.host/--/api/v2/push/send", content);
        var responseBody = await response.Content.ReadAsStringAsync();

        return Ok(responseBody);
    }
}
