using CatalogService.Models;
using CatalogService.Services;

namespace CatalogService.Tests;

public class FileProcessingStoreTests
{
    [Fact]
    public async Task CreateAsync_WithValidContent_ProcessesAndValidatesSuccessfully()
    {
        var store = new FileProcessingStore();

        var created = await store.CreateAsync(new FileProcessingItem
        {
            Name = "invoice.txt",
            InputContent = "alpha\nbeta"
        });

        Assert.Equal(FileProcessingStatus.Processed, created.Status);
        Assert.Equal("ALPHA\nBETA", created.TransformedContent);
        Assert.Equal("Processed 2 lines", created.ProcessedOutput);
        Assert.Empty(created.ValidationErrors);
    }

    [Fact]
    public async Task CreateAsync_WithEmptyContent_MarksItemAsFailed()
    {
        var store = new FileProcessingStore();

        var created = await store.CreateAsync(new FileProcessingItem
        {
            Name = "empty.txt",
            InputContent = "   "
        });

        Assert.Equal(FileProcessingStatus.Failed, created.Status);
        Assert.Contains("Input content cannot be empty.", created.ValidationErrors);
    }

    [Fact]
    public async Task UpdateAsync_ExistingItem_ReprocessesContent()
    {
        var store = new FileProcessingStore();
        var created = await store.CreateAsync(new FileProcessingItem
        {
            Name = "sample.txt",
            InputContent = "one"
        });

        var updated = await store.UpdateAsync(created.Id, new FileProcessingItem
        {
            Name = "sample.txt",
            InputContent = "two\nthree"
        });

        Assert.NotNull(updated);
        Assert.Equal("TWO\nTHREE", updated!.TransformedContent);
        Assert.Equal("Processed 2 lines", updated.ProcessedOutput);
    }

    [Fact]
    public async Task GetAll_ReturnsItemsSortedByName()
    {
        var store = new FileProcessingStore();
        await store.CreateAsync(new FileProcessingItem { Name = "z.txt", InputContent = "x" });
        await store.CreateAsync(new FileProcessingItem { Name = "a.txt", InputContent = "y" });

        var all = await store.GetAllAsync();

        Assert.Equal(new[] { "a.txt", "z.txt" }, all.Select(i => i.Name));
    }

    [Fact]
    public async Task UpdateAsync_NonexistentItem_ReturnsNull()
    {
        var store = new FileProcessingStore();

        var updated = await store.UpdateAsync(Guid.NewGuid(), new FileProcessingItem { Name = "missing.txt", InputContent = "data" });

        Assert.Null(updated);
    }
}
