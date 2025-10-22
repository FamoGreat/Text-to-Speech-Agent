using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Audio;
using TextToSpeechAgentApi.Services.IServices;
using TextToSpeechAgentApi.Settings;

namespace TextToSpeechAgentApi.Services;

public class TextToSpeechService : ITextToSpeechService
{
    private readonly AudioClient _audioClient;

    public TextToSpeechService(OpenAIClient openAIClient, IOptions<OpenAISettings> openAiSettings)
    {
        _audioClient = openAIClient.GetAudioClient(openAiSettings.Value.VoiceModel);
    }

    public async Task<Stream> GenerateSpeechStreamAsync(string text)
    {
        var options = new SpeechGenerationOptions
        {
            ResponseFormat = GeneratedSpeechFormat.Mp3,
            SpeedRatio = 1.0f
        };

        BinaryData speech = await _audioClient.GenerateSpeechAsync(text, GeneratedSpeechVoice.Alloy, options);
        return speech.ToStream();
    }
}