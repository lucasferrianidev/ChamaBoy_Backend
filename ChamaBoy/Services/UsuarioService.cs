using AutoMapper;
using ChamaBoy.Data.Dtos;
using ChamaBoy.Models;
using Microsoft.AspNetCore.Identity;

namespace ChamaBoy.Services
{
    public class UsuarioService
    {
        private IMapper _mapper;
        private UserManager<Usuario> _userManeger;
        private SignInManager<Usuario> _signInManager;
        private TokenService _tokenService;

        public UsuarioService(UserManager<Usuario> userManeger, IMapper mapper, SignInManager<Usuario> signInManager, TokenService tokenService)
        {
            _userManeger = userManeger;
            _mapper = mapper;
            _signInManager = signInManager;
            _tokenService = tokenService;
        }

        public async Task Create(CreateUsuarioDto usuarioDto) 
        {
            var usuario = _mapper.Map<Usuario>(usuarioDto);
            var resultado = await _userManeger.CreateAsync(usuario, usuarioDto.Password);
            if (!resultado.Succeeded)
            {
                throw new ApplicationException("Não foi possível inserir o usuário.");
            }
        }

        public async Task<LoginResultDto> Login(LoginUsuarioDto dto)
        {
            var usuario = _signInManager.UserManager.Users.FirstOrDefault(user => user.PhoneNumber == dto.PhoneNumber);
            if (usuario == null)
            {
                return new LoginResultDto { Success = false, Message = "Número de telefone não encontrado!" };
            }

            var resultado = await _signInManager.PasswordSignInAsync(usuario, dto.Password, false, false);

            if (resultado.Succeeded)
            {
                var token = _tokenService.GenerateToken(usuario);
                return new LoginResultDto { Success = true, Message = "Logado com sucesso!", Token = token };
            }
            
            return new LoginResultDto { Success = false, Message = "Usuário ou senha inválidos!" };
        }
    }
}
