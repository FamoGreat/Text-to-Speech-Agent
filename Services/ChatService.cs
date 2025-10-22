using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Chat;
using TextToSpeechAgentApi.Models;
using TextToSpeechAgentApi.Services.IServices;
using TextToSpeechAgentApi.Settings;

namespace TextToSpeechAgentApi.Services;

public class ChatService : IChatService
{
    private readonly ChatClient _chatClient;
    private readonly ILogger<ChatService> _logger;

    public ChatService(OpenAIClient openAIClient, ILogger<ChatService> logger, IOptions<OpenAISettings> openAiSettings)
    {
        _chatClient = openAIClient.GetChatClient(openAiSettings.Value.ChatModel);
        _logger = logger;
    }

    // Helper to build messages
    private List<ChatMessage> BuildMessages(string userQuestion)
    {
        return new List<ChatMessage>
        {
            new SystemChatMessage("You are a helpful assistant."),
            new AssistantChatMessage("Hello! How can I assist you today?"),
            new UserChatMessage(userQuestion)
        };
    }

    public async Task<ChatResponse> ProcessChatAsync(ChatRequest request)
    {
        var messages = BuildMessages(request.Question);
        ChatCompletion completion = await _chatClient.CompleteChatAsync(messages);
        return new ChatResponse { Answer = completion.Content[0].Text };
    }

}