using DataAccessLayer_DAL.Models;
using DataAccessLayer_DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BussinessLogicLayer_BLL.Services
{
    public class MessageService : IMessageRepository
    {
        private readonly AppDbContext _context;

        public MessageService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Message>> GetMessagesByConversationIdAsync(int conversationId)
        {
            return await _context.Messages
                .Include(m => m.Sender)
                .Where(m => m.ConversationId == conversationId)
                .OrderBy(m => m.CreatedAt)
                .ToListAsync();
        }

        public async Task<Message> AddMessageAsync(Message message)
        {
            message.CreatedAt = DateTime.UtcNow;
            _context.Messages.Add(message);
            
            // Update conversation's UpdatedAt
            var conversation = await _context.Conversations.FindAsync(message.ConversationId);
            if (conversation != null)
            {
                conversation.UpdatedAt = message.CreatedAt;
            }

            await _context.SaveChangesAsync();
            return message;
        }

        public async Task MarkMessagesAsReadAsync(int conversationId, int currentUserId)
        {
            var unreadMessages = await _context.Messages
                .Where(m => m.ConversationId == conversationId && m.SenderId != currentUserId && !m.IsRead)
                .ToListAsync();

            if (unreadMessages.Any())
            {
                foreach (var msg in unreadMessages)
                {
                    msg.IsRead = true;
                }
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> GetUnreadMessageCountAsync(int userId)
        {
            return await _context.Messages
                .Include(m => m.Conversation)
                .Where(m => (m.Conversation.User1Id == userId || m.Conversation.User2Id == userId)
                         && m.SenderId != userId
                         && !m.IsRead)
                .Select(m => m.ConversationId)
                .Distinct()
                .CountAsync();
        }

        public async Task<bool> RecallMessageAsync(int messageId, int userId)
        {
            var message = await _context.Messages.FindAsync(messageId);
            if (message == null || message.SenderId != userId || message.IsRecalled)
            {
                return false;
            }

            message.IsRecalled = true;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
