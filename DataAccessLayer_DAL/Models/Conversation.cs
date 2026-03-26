using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer_DAL.Models
{
    public class Conversation
    {
        public int ConversationId { get; set; }

        public int User1Id { get; set; }
        public User? User1 { get; set; }

        public int User2Id { get; set; }
        public User? User2 { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public ICollection<Message>? Messages { get; set; }
    }
}
