using AutoMapper;
using ChamaBoy.Context;
using ChamaBoy.Data.Dtos;
using ChamaBoy.Models;
using ChamaBoy.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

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

    public TrampoController(ChamaBoyDbContext context, IMapper mapper, ChamaBoyDbContext userContext, TrampoService trampoService, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _mapper = mapper;
        _userContext = userContext;
        _trampoService = trampoService;
        _httpContextAccessor = httpContextAccessor;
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
    
    [HttpPut("aceitouTrampo/{id}")]
    public async Task<IActionResult> AcceptedTrampo(int id, [FromBody] CreateTrampoDto trampoDto)
    {
        var trampo = await _trampoService.AceitouTrampo(id, trampoDto);
        return Ok( new
        {
            trampoId = trampo.Id,
            userIdAceitou = trampo.UsuarioTrampo.FirstOrDefault().UserId,
            novoStatus = trampo.StatusTrampo
        });
    }

    [HttpPut("boyConfirmed/{id}")]
    public async Task<IActionResult> BoyConfirmed(int id, [FromBody] CreateTrampoDto trampoDto)
    {
        var trampo = await _trampoService.BoyConfirmado(id, trampoDto);
        return Ok(new
        {
            trampoId = trampo.Id,
            userIdAceitou = trampo.UsuarioTrampo.FirstOrDefault().UserId,
            novoStatus = trampo.StatusTrampo
        });
    }

}
