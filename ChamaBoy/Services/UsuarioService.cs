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
        private UserManager<Usuario> _userManager;

        public UsuarioService(UserManager<Usuario> userManeger, IMapper mapper, SignInManager<Usuario> signInManager, TokenService tokenService, UserManager<Usuario> userManager)
        {
            _userManeger = userManeger;
            _mapper = mapper;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _userManager = userManager;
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

        public async Task<CheckPhoneResultDto> CheckPhone(string phoneNumber)
        {
            var usuario = _signInManager.UserManager.Users.FirstOrDefault(user => user.PhoneNumber == phoneNumber);
            if (usuario == null)
            {
                return new CheckPhoneResultDto { Exists = false, Complete = false, Message = "Número de telefone não encontrado!" };
            }

            if (usuario.PasswordHash is null)
            {
                return new CheckPhoneResultDto { Exists = true, Complete = false, Message = "Cadastro incompleto." };
            }
            return new CheckPhoneResultDto { Exists = true, Complete = true, Message = "Usuário já existe!" };
        }

        public async Task<CreateUserResultDto> CreateUser(CreateUserDto dto)
        {
            try
            {
                var usuario = _mapper.Map<Usuario>(dto);
                if (usuario == null)
                {
                    return new CreateUserResultDto { Succeded = false, Message = "Erro inesperado" };
                }
                usuario.NivelAcesso = "user";
                var resultado = await _userManeger.CreateAsync(usuario);
                if (!resultado.Succeeded)
                {
                    return new CreateUserResultDto { Succeded = false, Message = "Erro inesperado" };
                }

                return new CreateUserResultDto { Succeded = true, Message = "Cadatrado com sucesso!" };
            }
            catch (Exception e)
            {
                Console.WriteLine("erro: ${}", e);
                throw;
            }

        }

        public async Task<CreateUserResultDto> UpdatePassword(CreateUserDto dto)
        {

            try
            {
                var usuario = _signInManager.UserManager.Users.FirstOrDefault(user => user.PhoneNumber == dto.PhoneNumber);
                if (usuario == null)
                {
                    return new CreateUserResultDto { Succeded = false, Message = "Erro inesperado" };
                }
                var resultado = await _userManager.AddPasswordAsync(usuario, dto.Password);
                if (!resultado.Succeeded)
                {
                    return new CreateUserResultDto { Succeded = false, Message = "Erro inesperado" };
                }

                return new CreateUserResultDto { Succeded = true, Message = "Cadatrado com sucesso!" };
            }
            catch (Exception e)
            {
                Console.WriteLine("erro: ${}", e);
                throw;
            }
        }
    }
}
