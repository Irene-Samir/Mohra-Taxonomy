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

        public ChatHistoryService(
            AppDbContext context,
            IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }


        public async Task<ChatHistoryDtos.ChatHistoryDto> SendMessageAsync(
            string userId,
            ChatHistoryDtos.SendMessageDto dto)
        {
            // هنا هنستدعي AI Service بعدين
            // مؤقتًا للتجربة

            var answer = "AI response will be here";


            var chat = new ChatHistory
            {
                UserId = userId,
                Question = dto.Question,
                Answer = answer
            };


            _context.ChatHistories.Add(chat);

            await _context.SaveChangesAsync();


            return _mapper.Map<ChatHistoryDtos.ChatHistoryDto>(chat);
        }


        public async Task<List<ChatHistoryDtos.ChatHistoryDto>> GetUserHistoryAsync(string userId)
        {
            var chats = await _context.ChatHistories
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();


            return _mapper.Map<List<ChatHistoryDtos.ChatHistoryDto>>(chats);
        }


        public async Task<bool> DeleteChatAsync(string userId, int chatId)
        {
            var chat = await _context.ChatHistories
                .FirstOrDefaultAsync(c =>
                    c.Id == chatId &&
                    c.UserId == userId);


            if (chat == null)
                return false;


            _context.ChatHistories.Remove(chat);

            await _context.SaveChangesAsync();

            return true;
        }


        public async Task<bool> ClearHistoryAsync(string userId)
        {
            var chats = await _context.ChatHistories
                .Where(c => c.UserId == userId)
                .ToListAsync();


            if (!chats.Any())
                return false;


            _context.ChatHistories.RemoveRange(chats);

            await _context.SaveChangesAsync();


            return true;
        }
    }
}