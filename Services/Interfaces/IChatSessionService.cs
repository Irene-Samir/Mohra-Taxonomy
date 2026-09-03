using El_3ear.Dtos;

namespace El_3ear.Services.Interfaces
{
    public interface IChatSessionService
    {
        Task<ChatSessionDtos.ChatSessionDto> CreateAsync(
            string userId,
            ChatSessionDtos.CreateChatSessionDto dto);

        Task<List<ChatSessionDtos.ChatSessionDto>> GetUserChatsAsync(
            string userId);

        Task<bool> DeleteChatAsync(
            string userId,
            int chatSessionId);
    }
}