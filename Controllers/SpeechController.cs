using Microsoft.AspNetCore.Mvc;
using TextToSpeechAgentApi.Models;
using TextToSpeechAgentApi.Services.IServices;

namespace TextToSpeechAgentApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SpeechController : ControllerBase
{
    private readonly ITextToSpeechService _ttsService;
    private readonly IChatService _chatService;

    public SpeechController(ITextToSpeechService ttsService, IChatService chatService)
    {
        _ttsService = ttsService;
        _chatService = chatService;
    }

    [HttpPost("speak")]
    public async Task<IActionResult> Speak([FromBody] ChatRequest request)
    {
        // First, get the AI response to the user's question
        var chatResponse = await _chatService.ProcessChatAsync(request);

        // Then, convert the AI's answer to speech
        var audioStream = await _ttsService.GenerateSpeechStreamAsync(chatResponse.Answer);

        return File(audioStream, "audio/mpeg", "speech.mp3", enableRangeProcessing: true);
    }
}
