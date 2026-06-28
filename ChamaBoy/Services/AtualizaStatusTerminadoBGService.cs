using AutoMapper;
using ChamaBoy.Context;
using ChamaBoy.Data.Dtos;
using ChamaBoy.Hubs;
using ChamaBoy.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

public class AtualizaStatusTerminadoBGService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AtualizaStatusTerminadoBGService> _logger;

    public AtualizaStatusTerminadoBGService(IServiceScopeFactory scopeFactory, ILogger<AtualizaStatusTerminadoBGService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("🕒 Serviço de atualização de trampos iniciado.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ChamaBoyDbContext>();
                var hub = scope.ServiceProvider.GetRequiredService<IHubContext<TrampoHub>>();
                var mapper = scope.ServiceProvider.GetRequiredService<IMapper>();

                TimeOnly agora = TimeOnly.FromDateTime(DateTime.UtcNow);
                DateOnly hoje = DateOnly.FromDateTime(DateTime.UtcNow);

                // Busca trampos que deveriam terminar agora
                var trampos = await db.Trampos
                    .Include(t => t.UsuarioTrampo)
                    .Where(t =>
                        t.StatusTrampo == ChamaBoy.Enums.StatusTrampoEnum.EmAndamento
                        &&
                            (
                               (/*t.HorarioFim < t.HorarioInicio && t.*/
                               t.Data.AddDays(1) == hoje && t.HorarioFim <= agora)
                              || (t.HorarioFim > t.HorarioInicio && t.Data == hoje && t.HorarioFim <= agora)
                            )
                          )
                    .ToListAsync(stoppingToken);
                        

                foreach (var trampo in trampos)
                {
                    var userAceitou = trampo.UsuarioTrampo
                        .OrderByDescending(ut => ut.Data)
                        .FirstOrDefault(ut => ut.StatusTrampo == ChamaBoy.Enums.StatusTrampoEnum.EmAndamento);

                    var usuarioTrampo = new UsuarioTrampo()
                    {
                        TrampoId = trampo.Id,
                        UserId = userAceitou.UserId,
                        StatusTrampo = ChamaBoy.Enums.StatusTrampoEnum.Terminado
                    };

                    trampo.StatusTrampo = ChamaBoy.Enums.StatusTrampoEnum.Terminado;
                    trampo.UsuarioTrampo.Add(usuarioTrampo);
                }

                if (trampos.Count > 0)
                {
                    await db.SaveChangesAsync(stoppingToken);
                    var tramposDto = mapper.Map<List<ReadTrampoDto>>(trampos);
                    await hub.Clients.All.SendAsync("StatusTrampoEmAndamentoTerminado", tramposDto);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar status dos trampos");
            }

            // Espera 1 minuto antes de verificar novamente
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
