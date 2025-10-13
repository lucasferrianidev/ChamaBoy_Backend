using Microsoft.AspNetCore.SignalR;
using MySqlX.XDevAPI;

namespace ChamaBoy.Hubs
{
    public class TrampoHub : Hub
    {
        public async Task AvisarNovoTrampo(string titulo)
        {
            await Clients.All.SendAsync("ReceberAviso", $"Novo trampo: {titulo}");
        }
    }
}
