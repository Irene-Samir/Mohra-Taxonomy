namespace El_3ear.Services.Interfaces
{
    public interface IAIService
    {
        Task<string> GetResponseAsync(int chatSessionId, string question);
    }
}