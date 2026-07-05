using CatalogService.Models;
using CatalogService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSingleton<InMemoryProductStore>();
builder.Services.AddSingleton<FileProcessingStore>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/products", async (InMemoryProductStore store) =>
{
    var products = await store.GetAllAsync();
    return Results.Ok(products);
});

app.MapGet("/products/{id:guid}", async (Guid id, InMemoryProductStore store) =>
{
    var product = await store.GetByIdAsync(id);
    return product is null ? Results.NotFound() : Results.Ok(product);
});

app.MapPost("/products", async (Product product, InMemoryProductStore store) =>
{
    var created = await store.CreateAsync(product);
    return Results.Created($"/products/{created.Id}", created);
});

app.MapPut("/products/{id:guid}", async (Guid id, Product updatedProduct, InMemoryProductStore store) =>
{
    var result = await store.UpdateAsync(id, updatedProduct);
    return result is null ? Results.NotFound() : Results.Ok(result);
});

app.MapDelete("/products/{id:guid}", async (Guid id, InMemoryProductStore store) =>
{
    var deleted = await store.DeleteAsync(id);
    return deleted ? Results.NoContent() : Results.NotFound();
});

app.MapGet("/files", async (FileProcessingStore store) =>
{
    var items = await store.GetAllAsync();
    return Results.Ok(items);
});

app.MapGet("/files/{id:guid}", async (Guid id, FileProcessingStore store) =>
{
    var item = await store.GetByIdAsync(id);
    return item is null ? Results.NotFound() : Results.Ok(item);
});

app.MapPost("/files", async (FileProcessingItem item, FileProcessingStore store) =>
{
    var created = await store.CreateAsync(item);
    return Results.Created($"/files/{created.Id}", created);
});

app.MapPut("/files/{id:guid}", async (Guid id, FileProcessingItem updatedItem, FileProcessingStore store) =>
{
    var result = await store.UpdateAsync(id, updatedItem);
    return result is null ? Results.NotFound() : Results.Ok(result);
});

app.MapDelete("/files/{id:guid}", async (Guid id, FileProcessingStore store) =>
{
    var deleted = await store.DeleteAsync(id);
    return deleted ? Results.NoContent() : Results.NotFound();
});

app.Run();
