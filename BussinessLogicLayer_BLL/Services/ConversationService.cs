using DataAccessLayer_DAL.Models;
using DataAccessLayer_DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BussinessLogicLayer_BLL.Services
{
    public class ConversationService : IConversationRepository
    {
        private readonly AppDbContext _context;

        public ConversationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Conversation> GetOrCreateConversationAsync(int user1Id, int user2Id)
        {
            // Ensure smaller ID is always User1Id for consistency
            var u1 = Math.Min(user1Id, user2Id);
            var u2 = Math.Max(user1Id, user2Id);

            var conversation = await _context.Conversations
                .FirstOrDefaultAsync(c => c.User1Id == u1 && c.User2Id == u2);

            if (conversation == null)
            {
                conversation = new Conversation
                {
                    User1Id = u1,
                    User2Id = u2,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Conversations.Add(conversation);
                await _context.SaveChangesAsync();
            }

            return conversation;
        }

        public async Task<IEnumerable<Conversation>> GetUserConversationsAsync(int userId)
        {
            return await _context.Conversations
                .Include(c => c.User1)
                .Include(c => c.User2)
                .Include(c => c.Messages) // Fetch latest messages or unread state if needed
                .Where(c => c.User1Id == userId || c.User2Id == userId)
                .OrderByDescending(c => c.UpdatedAt ?? c.CreatedAt)
                .ToListAsync();
        }

        public async Task<Conversation> GetConversationByIdAsync(int conversationId)
        {
            return await _context.Conversations
                .Include(c => c.User1)
                .Include(c => c.User2)
                .FirstOrDefaultAsync(c => c.ConversationId == conversationId);
        }
    }
}
