using DataAccessLayer_DAL.Models;

namespace DataAccessLayer_DAL.Repositories
{
    public interface IMessageRepository
    {
        Task<IEnumerable<Message>> GetMessagesByConversationIdAsync(int conversationId);
        Task<Message> AddMessageAsync(Message message);
        Task MarkMessagesAsReadAsync(int conversationId, int currentUserId);
        Task<int> GetUnreadMessageCountAsync(int userId);
        Task<bool> RecallMessageAsync(int messageId, int userId);
    }
}
