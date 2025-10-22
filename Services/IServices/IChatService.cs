using TextToSpeechAgentApi.Models;

namespace TextToSpeechAgentApi.Services.IServices;

public interface IChatService
{
    Task<ChatResponse> ProcessChatAsync(ChatRequest request);

}