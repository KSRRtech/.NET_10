namespace CatalogService.Models;

public enum FileProcessingStatus
{
    Pending,
    Processing,
    Processed,
    Failed
}

public class FileProcessingItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string InputContent { get; set; } = string.Empty;
    public string TransformedContent { get; set; } = string.Empty;
    public string ProcessedOutput { get; set; } = string.Empty;
    public FileProcessingStatus Status { get; set; } = FileProcessingStatus.Pending;
    public List<string> ValidationErrors { get; set; } = new();
}
