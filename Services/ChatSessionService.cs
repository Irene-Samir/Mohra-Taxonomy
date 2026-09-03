using AutoMapper;
using El_3ear.Dtos;
using El_3ear.Models;
using El_3ear.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace El_3ear.Services
{
    public class ChatSessionService : IChatSessionService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ChatSessionService(
            AppDbContext context,
            IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ChatSessionDtos.ChatSessionDto> CreateAsync(
            string userId,
            ChatSessionDtos.CreateChatSessionDto dto)
        {
            var session = new ChatSession
            {
                UserId = userId,
                Title = string.IsNullOrWhiteSpace(dto.Title)
                    ? "New Chat"
                    : dto.Title
            };

            _context.ChatSessions.Add(session);

            await _context.SaveChangesAsync();

            return _mapper.Map<ChatSessionDtos.ChatSessionDto>(session);
        }

        public async Task<List<ChatSessionDtos.ChatSessionDto>> GetUserChatsAsync(
            string userId)
        {
            var chats = await _context.ChatSessions
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<ChatSessionDtos.ChatSessionDto>>(chats);
        }

        public async Task<bool> DeleteChatAsync(
            string userId,
            int chatSessionId)
        {
            var chat = await _context.ChatSessions
                .FirstOrDefaultAsync(c =>
                    c.Id == chatSessionId &&
                    c.UserId == userId);

            if (chat == null)
                return false;

            _context.ChatSessions.Remove(chat);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}