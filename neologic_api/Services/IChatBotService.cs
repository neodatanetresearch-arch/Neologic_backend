using NeologicApi.Models;

namespace NeologicApi.Services;

public interface IChatBotService
{
    Task<ChatMessage> SendMessageAsync(int userId, string content);
    Task<List<ChatMessage>> GetHistoryAsync(int userId, int limit = 50);
}
