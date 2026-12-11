using Microsoft.AspNetCore.SignalR;

namespace semana6.Hubs
{
    public class Chat : Hub
    {
        public async Task SendMessage(string usuario, string mensaje)
        {
            await Clients.All.SendAsync("ReceiveMessage", usuario, mensaje);
        }
    }
}
