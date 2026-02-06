using AutoMapper;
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
        private IMapper _mapper;

        public LoginController(UsuarioService usuarioService, IMapper mapper)
        {
            _usuarioService = usuarioService;
            _mapper = mapper;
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

        [HttpPost("check-phone")]
        public async Task<IActionResult> CheckPhone([FromBody] string phoneNumber)
        {
            var resposta = await _usuarioService.CheckPhone(phoneNumber);

            return Ok(resposta);
        }

        [HttpPost("create-user")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
        {
            var resposta = await _usuarioService.CreateUser(dto);

            return Ok(resposta);
        }

        [HttpPost("update-password")]
        public async Task<IActionResult> UpdatePassword([FromBody] CreateUserDto dto)
        {
            var resposta = await _usuarioService.UpdatePassword(dto);

            return Ok(resposta);
        }
    }
}
