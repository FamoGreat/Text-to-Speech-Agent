namespace TextToSpeechAgentApi.Services.IServices;

public interface ITextToSpeechService
{
    Task<Stream> GenerateSpeechStreamAsync(string text);
}