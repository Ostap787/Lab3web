using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lab1Web.Hubs
{
    public class ChatHub : Hub
    {
        private static Dictionary<string, string> Users = new Dictionary<string, string>();

        public override Task OnConnectedAsync()
        {
            string user = Context.User?.Identity?.Name ?? $"User_{Context.ConnectionId}";
            Users[Context.ConnectionId] = user;

            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            if (Users.ContainsKey(Context.ConnectionId))
                Users.Remove(Context.ConnectionId);

            return base.OnDisconnectedAsync(exception);
        }

        // Загальне повідомлення
        public async Task SendMessage(string message)
        {
            string user = Users[Context.ConnectionId];
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }

        // Приватне повідомлення
        public async Task SendPrivate(string connectionId, string message)
        {
            string from = Users[Context.ConnectionId];
            await Clients.Client(connectionId).SendAsync("ReceivePrivate", from, message);
        }

        // Відправка файлу
        public async Task SendFile(string filename, string base64)
        {
            string user = Users[Context.ConnectionId];
            await Clients.All.SendAsync("ReceiveFile", user, filename, base64);
        }

        public Dictionary<string, string> GetUsers() => Users;
    }
}
