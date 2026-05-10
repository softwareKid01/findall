using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using findall.Models;
using findall.Models.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace findall.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly AppDbContext _context;

        private ChatHub(AppDbContext context)
        {
            _context = context;
        }

        public async Task SendMessage(string receiverId, string message)
        {
         var senderId = Context.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if(string.IsNullOrEmpty(senderId) || string.IsNullOrEmpty(message)) return;

        var newMessage = new Message
        {
            SenderId = senderId,
            ReceiverId = receiverId,
            Content = message,
            SentAt = DateTime.UtcNow
        };

        _context.Messages.Add(newMessage);
        await _context.SaveChangesAsync();


        await Clients.User(receiverId).SendAsync("ReceiveMessage",senderId, message);
        }
    }
}