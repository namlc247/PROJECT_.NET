using DataAccessLayer_DAL.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EprojectSem3.Controllers
{
    [Authorize(AuthenticationSchemes = "MyAuthenticationSchema")]
    public class ChatController : Controller
    {
        private readonly IConversationRepository _conversationRepository;
        private readonly IMessageRepository _messageRepository;
        private readonly IUserRepository _userRepository;

        public ChatController(IConversationRepository conversationRepository, IMessageRepository messageRepository, IUserRepository userRepository)
        {
            _conversationRepository = conversationRepository;
            _messageRepository = messageRepository;
            _userRepository = userRepository;
        }

        public async Task<IActionResult> Index(int? userId)
        {
            var myId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            ViewBag.CurrentUserId = myId;

            if (userId.HasValue && userId.Value != myId)
            {
                // Ensure conversation exists if explicitly navigating to chat with a user
                var conversation = await _conversationRepository.GetOrCreateConversationAsync(myId, userId.Value);
                ViewBag.ActiveConversationId = conversation.ConversationId;
                ViewBag.ActiveUserId = userId.Value;
                
                var otherUser = await _userRepository.GetUserByIdAsync(userId.Value);
                ViewBag.ActiveUserName = otherUser?.FullName ?? "Unknown User";
            }

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetConversations()
        {
            var myId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var conversations = await _conversationRepository.GetUserConversationsAsync(myId);

            var result = conversations.Select(c => {
                var otherUser = c.User1Id == myId ? c.User2 : c.User1;
                var lastMessage = c.Messages?.OrderByDescending(m => m.CreatedAt).FirstOrDefault();
                var unreadCount = c.Messages?.Count(m => !m.IsRead && m.SenderId != myId) ?? 0;
                
                string lastMessageContent = "";
                if (lastMessage != null)
                {
                    lastMessageContent = lastMessage.IsRecalled ? "Tin nhắn đã thu hồi" : lastMessage.Content;
                }

                return new
                {
                    conversationId = c.ConversationId,
                    otherUserId = otherUser?.UserId,
                    otherUserName = otherUser?.FullName,
                    otherUserImage = string.IsNullOrEmpty(otherUser?.Image) ? "/images/users.png" : "/" + otherUser.Image,
                    lastMessage = lastMessageContent,
                    unreadCount = unreadCount,
                    updatedAt = c.UpdatedAt ?? c.CreatedAt
                };
            }).ToList();

            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetMessages(int conversationId)
        {
            var myId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            
            // Mark messages as read
            await _messageRepository.MarkMessagesAsReadAsync(conversationId, myId);

            var messages = await _messageRepository.GetMessagesByConversationIdAsync(conversationId);

            var result = messages.Select(m => new
            {
                messageId = m.MessageId,
                senderId = m.SenderId,
                content = m.IsRecalled ? "Tin nhắn đã thu hồi" : m.Content,
                isRecalled = m.IsRecalled,
                createdAt = m.CreatedAt
            }).ToList();

            return Json(result);
        }
    }
}
