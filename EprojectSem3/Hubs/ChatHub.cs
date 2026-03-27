using DataAccessLayer_DAL.Models;
using DataAccessLayer_DAL.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace EprojectSem3.Hubs
{
    [Authorize(AuthenticationSchemes = "MyAuthenticationSchema")]
    public class ChatHub : Hub
    {
        private readonly IMessageRepository _messageRepository;
        private readonly IConversationRepository _conversationRepository;

        public ChatHub(IMessageRepository messageRepository, IConversationRepository conversationRepository)
        {
            _messageRepository = messageRepository;
            _conversationRepository = conversationRepository;
        }

        public async Task SendMessage(int receiverId, string content)
        {
            var senderIdStr = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(senderIdStr) || !int.TryParse(senderIdStr, out int senderId))
            {
                return;
            }

            // Get or Create Conversation
            var conversation = await _conversationRepository.GetOrCreateConversationAsync(senderId, receiverId);

            // Create and Save Message
            var message = new Message
            {
                ConversationId = conversation.ConversationId,
                SenderId = senderId,
                Content = content,
                IsRead = false
            };

            var savedMessage = await _messageRepository.AddMessageAsync(message);

            // Send to Receiver
            await Clients.User(receiverId.ToString()).SendAsync("ReceiveMessage", new
            {
                MessageId = savedMessage.MessageId,
                ConversationId = savedMessage.ConversationId,
                SenderId = savedMessage.SenderId,
                Content = savedMessage.Content,
                CreatedAt = savedMessage.CreatedAt
            });

            // Send back to Caller
            await Clients.Caller.SendAsync("MessageSent", new
            {
                MessageId = savedMessage.MessageId,
                ConversationId = savedMessage.ConversationId,
                SenderId = savedMessage.SenderId,
                Content = savedMessage.Content,
                CreatedAt = savedMessage.CreatedAt
            });
        }
        public async Task RecallMessage(int messageId, int receiverId, int conversationId)
        {
            var senderIdStr = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(senderIdStr) || !int.TryParse(senderIdStr, out int senderId))
            {
                return;
            }

            var result = await _messageRepository.RecallMessageAsync(messageId, senderId);
            if (result)
            {
                // Send back to Caller
                await Clients.Caller.SendAsync("MessageRecalled", new
                {
                    MessageId = messageId,
                    ConversationId = conversationId,
                    Content = "Tin nhắn đã thu hồi"
                });

                // Send to Receiver
                await Clients.User(receiverId.ToString()).SendAsync("MessageRecalled", new
                {
                    MessageId = messageId,
                    ConversationId = conversationId,
                    Content = "Tin nhắn đã thu hồi"
                });
            }
        }
    }
}
