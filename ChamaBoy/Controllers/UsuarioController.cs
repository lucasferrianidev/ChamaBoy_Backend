using AutoMapper;
using ChamaBoy.Data.Dtos;
using ChamaBoy.Models;
using ChamaBoy.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ChamaBoy.Controllers;

[ApiController]
[Route("[controller]")]
public class UsuarioController : ControllerBase
{

    private UsuarioService _usuarioService;

    public UsuarioController(UsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [HttpPost]
    public async Task<IActionResult> CadastraUsuario(CreateUsuarioDto usuarioDto)
    {
        await _usuarioService.Create(usuarioDto);

        return Ok("Usuário inserido com sucesso");
    }
}
