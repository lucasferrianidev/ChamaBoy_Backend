using AutoMapper;
using AutoMapper.QueryableExtensions;
using ChamaBoy.Context;
using ChamaBoy.Data.Dtos;
using ChamaBoy.Hubs;
using ChamaBoy.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using System.Data.Entity;


namespace ChamaBoy.Services
{
    public class TrampoService
    {
        private UserManager<Usuario> _userManager;
        private IHttpContextAccessor _httpContextAccessor;
        private IMapper _mapper;
        private ChamaBoyDbContext _context;
        private readonly IHubContext<TrampoHub> _hubContext;
        
        public TrampoService(UserManager<Usuario> userManager, IHttpContextAccessor httpContextAccessor, IMapper mapper, ChamaBoyDbContext context, IHubContext<TrampoHub> hubContext)
        {
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
            _mapper = mapper;
            _context = context;
            _hubContext = hubContext;
        }

        public async Task<Usuario?> GetUserLogado()
        {
            var claimsPrincipal = _httpContextAccessor.HttpContext?.User;
            var result = await _userManager.GetUserAsync(claimsPrincipal);
            return result;
        }

        public async Task<Trampo> CreateTrampo(CreateTrampoDto dto)
        {
            try
            {
                //var user = await GetUserLogado();
                var claimsPrincipal = _httpContextAccessor.HttpContext?.User;
                var user = await _userManager.GetUserAsync(claimsPrincipal);

                if (user == null)
                {
                    throw new ApplicationException("Usuário não está logado!");
                }

                var trampo = _mapper.Map<Trampo>(dto);
                if (trampo == null)
                {
                    throw new ApplicationException("Erro inesperado");
                }

                trampo.UserId = user.Id;
                trampo.StatusTrampo = Enums.StatusTrampoEnum.Pendente;

                _context.Trampos.Add(trampo);
                _context.SaveChanges();

                var usuarioTrampo = new UsuarioTrampo()
                {
                    TrampoId = trampo.Id,
                    UserId = user.Id,
                    StatusTrampo = Enums.StatusTrampoEnum.Pendente
                };

                trampo.UsuarioTrampo.Add(usuarioTrampo);
                _context.SaveChanges();

                var trampoDto = _mapper.Map<ReadTrampoDto>(trampo);
                await _hubContext.Clients.All.SendAsync("TrampoCriado", trampoDto);

                return trampo;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                throw new ApplicationException("Erro inesperado");
            }
        }

        public async Task<Trampo> AceitouTrampo(int id, UpdateStatusTrampoDto dto)
        {
            try
            {
                var trampo = _context.Trampos.FirstOrDefault(t => t.Id == id);
                if (trampo == null)
                {
                    throw new ApplicationException("Erro inesperado");
                }

                var claimsPrincipal = _httpContextAccessor.HttpContext?.User;
                var user = await _userManager.GetUserAsync(claimsPrincipal);

                if (user == null)
                {
                    throw new ApplicationException("Usuário não está logado!");
                }

                var usuarioTrampo = new UsuarioTrampo();

                usuarioTrampo.TrampoId = id;
                usuarioTrampo.UserId = user.Id;
                //usuarioTrampo.StatusTrampo = Enums.StatusTrampoEnum.Aceito;
                usuarioTrampo.StatusTrampo = dto.StatusTrampo;

                trampo.UsuarioTrampo.Add(usuarioTrampo);
                //trampo.StatusTrampo = Enums.StatusTrampoEnum.Aceito;
                trampo.StatusTrampo = dto.StatusTrampo;

                _context.SaveChanges();

                var trampoDto = _context.Trampos
                    .Include(t => t.UsuarioTrampo)
                    .Where(x => x.Id == trampo.Id)
                    .ProjectTo<ReadTrampoDto>(_mapper.ConfigurationProvider)
                    .FirstOrDefault();

                await _hubContext.Clients.All.SendAsync("StatusTrampoAceitou", trampoDto);

                return trampo;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                throw new ApplicationException("Erro inesperado");
            }
        }

        public async Task<Trampo> BoyConfirmado(int id, UpdateStatusTrampoDto dto)
        {
            try
            {
                var trampo = _context.Trampos.FirstOrDefault(t => t.Id == id);
                if (trampo == null)
                {
                    throw new ApplicationException("Erro inesperado");
                }

                var claimsPrincipal = _httpContextAccessor.HttpContext?.User;
                var user = await _userManager.GetUserAsync(claimsPrincipal);

                if (user == null)
                {
                    throw new ApplicationException("Usuário não está logado!");
                }

                var usuarioTrampo = new UsuarioTrampo();

                usuarioTrampo.TrampoId = id;
                usuarioTrampo.UserId = user.Id;
                usuarioTrampo.StatusTrampo = Enums.StatusTrampoEnum.AceiteConfirmado;

                trampo.UsuarioTrampo.Add(usuarioTrampo);
                trampo.StatusTrampo = Enums.StatusTrampoEnum.AceiteConfirmado;

                _context.SaveChanges();

                var trampoDto = _context.Trampos
                    .Include(t => t.UsuarioTrampo)
                    .Where(x => x.Id == trampo.Id)
                    .ProjectTo<ReadTrampoDto>(_mapper.ConfigurationProvider)
                    .FirstOrDefault();

                await _hubContext.Clients.All.SendAsync("StatusTrampoConfirmado", trampoDto);

                return trampo;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                throw new ApplicationException("Erro inesperado");
            }
        }

        public async Task<Trampo> CancelTrampo(int id, UpdateStatusTrampoDto dto)
        {
            try
            {
                var trampo = _context.Trampos.FirstOrDefault(t => t.Id == id);
                if (trampo == null)
                {
                    throw new ApplicationException("Erro inesperado");
                }

                var claimsPrincipal = _httpContextAccessor.HttpContext?.User;
                var user = await _userManager.GetUserAsync(claimsPrincipal);

                if (user == null)
                {
                    throw new ApplicationException("Usuário não está logado!");
                }

                var usuarioTrampo = new UsuarioTrampo()
                {
                    TrampoId = id,
                    UserId = user.Id,
                    StatusTrampo = Enums.StatusTrampoEnum.Cancelado
                };

                trampo.UsuarioTrampo.Add(usuarioTrampo);
                trampo.StatusTrampo = Enums.StatusTrampoEnum.Cancelado;

                _context.SaveChanges();

                var trampoDto = _context.Trampos
                    .Where(x => x.Id == trampo.Id)
                    .ProjectTo<ReadTrampoDto>(_mapper.ConfigurationProvider)
                    .FirstOrDefault();

                await _hubContext.Clients.All.SendAsync("StatusTrampoCancelado", trampoDto);

                return trampo;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                throw new ApplicationException("Erro inesperado");
            }
        }

        public async Task<Trampo> RejectAccept(int id, UpdateStatusTrampoDto dto)
        {
            try
            {
                var trampo = _context.Trampos.FirstOrDefault(t => t.Id == id);
                if (trampo == null)
                {
                    throw new ApplicationException("Erro inesperado");
                }

                var claimsPrincipal = _httpContextAccessor.HttpContext?.User;
                var user = await _userManager.GetUserAsync(claimsPrincipal);

                if (user == null)
                {
                    throw new ApplicationException("Usuário não está logado!");
                }

                var usuarioTrampo = new UsuarioTrampo()
                {
                    TrampoId = id,
                    UserId = user.Id,
                    StatusTrampo = Enums.StatusTrampoEnum.AceiteRejeitado
                };

                trampo.UsuarioTrampo.Add(usuarioTrampo);
                trampo.StatusTrampo = Enums.StatusTrampoEnum.AceiteRejeitado;

                _context.SaveChanges();

                var trampoDto = _context.Trampos
                    .Where(x => x.Id == trampo.Id)
                    .ProjectTo<ReadTrampoDto>(_mapper.ConfigurationProvider)
                    .FirstOrDefault();

                await _hubContext.Clients.All.SendAsync("StatusTrampoRejeitado", trampoDto);

                return trampo;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                throw new ApplicationException("Erro inesperado");
            }
        }

        public async Task<IEnumerable<ReadTrampoDto>> GetMeusTrampos()
        {
            var claimsPrincipal = _httpContextAccessor.HttpContext?.User;
            var user = await _userManager.GetUserAsync(claimsPrincipal);

            if (user == null)
            {
                throw new ApplicationException("Usuário não está logado!");
            }

            // pega somente os trampos que é do user logado
            return _context.Trampos
                .Include(t => t.UsuarioTrampo)
                .Where(x => x.UserId == user.Id)
                .ProjectTo<ReadTrampoDto>(_mapper.ConfigurationProvider)
                .ToList();
        }

        public async Task<IEnumerable<ReadTrampoDto>> GetTramposDisponiveis()
        {
            var claimsPrincipal = _httpContextAccessor.HttpContext?.User;
            var user = await _userManager.GetUserAsync(claimsPrincipal);

            if (user == null)
            {
                throw new ApplicationException("Usuário não está logado!");
            }

            // pega os trampos que não são do usuário logado e ainda estão pendentes
            return _context.Trampos
                .Include(t => t.UsuarioTrampo)
                .Where(x => x.UserId != user.Id && x.StatusTrampo == Enums.StatusTrampoEnum.Pendente)
                .ProjectTo<ReadTrampoDto>(_mapper.ConfigurationProvider)
                .ToList();
        }

        public async Task<IEnumerable<ReadTrampoDto>> GetTramposAceitos()
        {
            var claimsPrincipal = _httpContextAccessor.HttpContext?.User;
            var user = await _userManager.GetUserAsync(claimsPrincipal);

            if (user == null)
            {
                throw new ApplicationException("Usuário não está logado!");
            }

            // pega os trampos que não são do usuário logado e ainda estão pendentes
            return _context.Trampos
                .Include(t => t.UsuarioTrampo)
                .Where(x => x.UsuarioTrampo.OrderByDescending(x => x.Data).FirstOrDefault(x => x.StatusTrampo == Enums.StatusTrampoEnum.Aceito).UserId == user.Id && x.StatusTrampo != Enums.StatusTrampoEnum.Pendente)
                .GroupBy(x => x.StatusTrampo)
                .Select(g => new
                {
                    Status = g.Key,
                    Itens = g.OrderByDescending(x => x.Data).ToList(),
                })
                .ProjectTo<ReadTrampoDto>(_mapper.ConfigurationProvider)
                .ToList();
        }
    }
}
