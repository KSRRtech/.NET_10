using CatalogService.Models;

namespace CatalogService.Services;

public class FileProcessingStore
{
    private readonly Dictionary<Guid, FileProcessingItem> _items = new();

    public Task<IReadOnlyList<FileProcessingItem>> GetAllAsync() => Task.FromResult<IReadOnlyList<FileProcessingItem>>(_items.Values.OrderBy(i => i.Name).ToList());

    public Task<FileProcessingItem?> GetByIdAsync(Guid id) => Task.FromResult(_items.TryGetValue(id, out var item) ? item : null);

    public Task<FileProcessingItem> CreateAsync(FileProcessingItem item)
    {
        item.Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id;
        ApplyProcessing(item);
        _items[item.Id] = item;
        return Task.FromResult(item);
    }

    public Task<FileProcessingItem?> UpdateAsync(Guid id, FileProcessingItem updatedItem)
    {
        if (!_items.ContainsKey(id))
        {
            return Task.FromResult<FileProcessingItem?>(null);
        }

        updatedItem.Id = id;
        ApplyProcessing(updatedItem);
        _items[id] = updatedItem;
        return Task.FromResult<FileProcessingItem?>(updatedItem);
    }

    public Task<bool> DeleteAsync(Guid id)
    {
        return Task.FromResult(_items.Remove(id));
    }

    private static void ApplyProcessing(FileProcessingItem item)
    {
        item.ValidationErrors.Clear();
        item.Status = FileProcessingStatus.Processing;

        if (string.IsNullOrWhiteSpace(item.InputContent))
        {
            item.ValidationErrors.Add("Input content cannot be empty.");
            item.Status = FileProcessingStatus.Failed;
            item.TransformedContent = string.Empty;
            item.ProcessedOutput = "Validation failed";
            return;
        }

        var lines = item.InputContent
            .Split(new[] { "\r\n", "\n" }, StringSplitOptions.None)
            .Select(line => line.Trim())
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .ToList();

        item.TransformedContent = string.Join("\n", lines.Select(line => line.ToUpperInvariant()));
        item.ProcessedOutput = $"Processed {lines.Count} lines";
        item.Status = FileProcessingStatus.Processed;
    }
}
