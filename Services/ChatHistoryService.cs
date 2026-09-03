using AutoMapper;
using El_3ear.Dtos;
using El_3ear.Models;
using El_3ear.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace El_3ear.Services
{
    public class ChatHistoryService : IChatHistoryService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IAIService _aiService;

        public ChatHistoryService(
            AppDbContext context,
            IMapper mapper,
            IAIService aiService)
        {
            _context = context;
            _mapper = mapper;
            _aiService = aiService;
        }

        public async Task<ChatHistoryDtos.ChatHistoryDto> SendMessageAsync(
            int chatSessionId,
            ChatHistoryDtos.SendMessageDto dto)
        {
            var session = await _context.ChatSessions
                .FirstOrDefaultAsync(s => s.Id == chatSessionId);

            if (session == null)
                throw new Exception("Chat session not found.");

            // مؤقتًا لحد ما نوصل الـ AI
            var answer = await _aiService.GetResponseAsync(
    chatSessionId,
    dto.Question);

            var chat = new ChatHistory
            {
                ChatSessionId = chatSessionId,
                Question = dto.Question,
                Answer = answer
            };

            _context.ChatHistories.Add(chat);

            await _context.SaveChangesAsync();

            return _mapper.Map<ChatHistoryDtos.ChatHistoryDto>(chat);
        }

        public async Task<List<ChatHistoryDtos.ChatHistoryDto>> GetChatHistoryAsync(
            int chatSessionId)
        {
            var chats = await _context.ChatHistories
                .Where(c => c.ChatSessionId == chatSessionId)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<ChatHistoryDtos.ChatHistoryDto>>(chats);
        }

        public async Task<bool> DeleteMessageAsync(int messageId)
        {
            var chat = await _context.ChatHistories
                .FirstOrDefaultAsync(c => c.Id == messageId);

            if (chat == null)
                return false;

            _context.ChatHistories.Remove(chat);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ClearChatAsync(int chatSessionId)
        {
            var chats = await _context.ChatHistories
                .Where(c => c.ChatSessionId == chatSessionId)
                .ToListAsync();

            if (!chats.Any())
                return false;

            _context.ChatHistories.RemoveRange(chats);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}