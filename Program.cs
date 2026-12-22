using SmartDocAI.Services;

var builder = WebApplication.CreateBuilder(args);

// PDF extraction
builder.Services.AddScoped<PdfService>();

// Text chunking
builder.Services.AddScoped<TextChunkService>();

// Gemini embeddings
builder.Services.AddHttpClient<EmbeddingService>();

// Gemini answer generation
builder.Services.AddHttpClient<GeminiService>();

// In-memory vector storage
builder.Services.AddSingleton<VectorStoreService>();

// Similarity search
builder.Services.AddScoped<SimilaritySearchService>();

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

// Temporary endpoint to test Gemini API authentication
app.MapGet("/test-gemini", async (
    SmartDocAI.Services.EmbeddingService embeddingService) =>
{
    try
    {
        var embedding =
            await embeddingService.GenerateEmbeddingAsync(
                "Hello SmartDocAI");

        return Results.Ok(new
        {
            Message = "Gemini API key is working!",
            EmbeddingDimensions = embedding.Count
        });
    }
    catch (HttpRequestException ex)
    {
        return Results.Json(new
        {
            Message = "Gemini API request failed.",
            ProviderStatus = ex.StatusCode?.ToString() ?? "Unknown"
        }, statusCode: 503);
    }
    catch (Exception)
    {
        return Results.Json(new
        {
            Message = "Gemini API test failed."
        }, statusCode: 500);
    }
});
app.Run();