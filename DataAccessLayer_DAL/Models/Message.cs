using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer_DAL.Models
{
    public class Message
    {
        public int MessageId { get; set; }

        public int ConversationId { get; set; }
        public Conversation? Conversation { get; set; }

        public int SenderId { get; set; }
        public User? Sender { get; set; }

        [Required]
        public string Content { get; set; }

        public bool IsRead { get; set; } = false;

        public bool IsRecalled { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
