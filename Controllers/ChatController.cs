using El_3ear.Dtos;
using El_3ear.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace El_3ear.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ChatController : ControllerBase
    {
        private readonly IChatSessionService _chatSessionService;
        private readonly IChatHistoryService _chatHistoryService;

        public ChatController(
            IChatSessionService chatSessionService,
            IChatHistoryService chatHistoryService)
        {
            _chatSessionService = chatSessionService;
            _chatHistoryService = chatHistoryService;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }

        // إنشاء شات جديد
        [HttpPost("session")]
        public async Task<IActionResult> CreateSession(
            ChatSessionDtos.CreateChatSessionDto dto)
        {
            var result = await _chatSessionService.CreateAsync(GetUserId(), dto);

            return Ok(result);
        }

        // كل الشاتات الخاصة بالمستخدم
        [HttpGet("sessions")]
        public async Task<IActionResult> GetSessions()
        {
            var result = await _chatSessionService.GetUserChatsAsync(GetUserId());

            return Ok(result);
        }

        // حذف شات كامل
        [HttpDelete("session/{id}")]
        public async Task<IActionResult> DeleteSession(int id)
        {
            var result = await _chatSessionService.DeleteChatAsync(GetUserId(), id);

            if (!result)
                return NotFound();

            return NoContent();
        }

        // إرسال رسالة
        [HttpPost("{sessionId}/message")]
        public async Task<IActionResult> SendMessage(
            int sessionId,
            ChatHistoryDtos.SendMessageDto dto)
        {
            var result = await _chatHistoryService.SendMessageAsync(sessionId, dto);

            return Ok(result);
        }

        // كل رسائل الشات
        [HttpGet("{sessionId}")]
        public async Task<IActionResult> GetMessages(int sessionId)
        {
            var result = await _chatHistoryService.GetChatHistoryAsync(sessionId);

            return Ok(result);
        }

        // حذف رسالة واحدة
        [HttpDelete("message/{messageId}")]
        public async Task<IActionResult> DeleteMessage(int messageId)
        {
            var result = await _chatHistoryService.DeleteMessageAsync(messageId);

            if (!result)
                return NotFound();

            return NoContent();
        }

        // مسح كل رسائل الشات
        [HttpDelete("{sessionId}/messages")]
        public async Task<IActionResult> ClearChat(int sessionId)
        {
            var result = await _chatHistoryService.ClearChatAsync(sessionId);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}