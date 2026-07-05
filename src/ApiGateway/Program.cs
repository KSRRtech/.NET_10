var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddHttpClient();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

var catalogServiceBaseUrl = builder.Configuration["CatalogService:BaseUrl"] ?? "http://localhost:5250";

app.MapGet("/gateway/products", async (HttpClient client) =>
{
    var response = await client.GetAsync($"{catalogServiceBaseUrl}/products");
    var content = await response.Content.ReadAsStringAsync();
    return Results.Text(content, "application/json", statusCode: (int)response.StatusCode);
});

app.Run();
