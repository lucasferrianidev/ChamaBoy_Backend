using ChamaBoy.Data.Dtos;
using ChamaBoy.Models;
using ChamaBoy.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ChamaBoy.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LoginController : ControllerBase
    {
        private UsuarioService _usuarioService;

        public LoginController(UsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginUsuarioDto dto)
        {
            var resposta = await _usuarioService.Login(dto);

            if (resposta.Success)
                return Ok(resposta.Token);

            if (!resposta.Success)
                return Unauthorized(new { message = resposta.Message });

            return BadRequest(new { message = resposta.Message });
        }
    }
}
