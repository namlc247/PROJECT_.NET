using DataAccessLayer_DAL.Models;

namespace DataAccessLayer_DAL.Repositories
{
    public interface IConversationRepository
    {
        Task<Conversation> GetOrCreateConversationAsync(int user1Id, int user2Id);
        Task<IEnumerable<Conversation>> GetUserConversationsAsync(int userId);
        Task<Conversation> GetConversationByIdAsync(int conversationId);
    }
}
