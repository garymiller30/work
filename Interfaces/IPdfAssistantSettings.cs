namespace Interfaces
{
    public interface IPdfAssistantSettings
    {
        string ApiUrl { get; set; }
        string SttUrl { get; set; }
        string ApiKey { get; set; }
        string ModelName { get; set; }
        string AudioModel { get; set; }
    }
}