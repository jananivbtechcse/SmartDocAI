using System.Net.Http.Json;
using System.Text.Json;

namespace SmartDocAI.Services
{
    public class EmbeddingService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public EmbeddingService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;

            // Read Gemini API key from .NET User Secrets
            _apiKey = configuration["Gemini:ApiKey"] ?? "";
        }

        public async Task<List<float>> GenerateEmbeddingAsync(
            string text,
            string taskType = "RETRIEVAL_DOCUMENT")
        {
            // Step 1: Validate API key
            if (string.IsNullOrWhiteSpace(_apiKey))
            {
                throw new InvalidOperationException(
                    "Gemini API key is missing. Check User Secrets.");
            }

            // Step 2: Validate input text
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new ArgumentException(
                    "Text cannot be empty.");
            }

            // Step 3: Prepare Gemini embedding request
            var requestBody = new
            {
                model = "models/gemini-embedding-001",

                content = new
                {
                    parts = new[]
                    {
                        new { text = text }
                    }
                },

                taskType = taskType,

                outputDimensionality = 768
            };

            // Step 4: Create HTTP request
            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "https://generativelanguage.googleapis.com/v1beta/models/gemini-embedding-001:embedContent");

            // Add API key to request header
            request.Headers.Add("x-goog-api-key", _apiKey);

            request.Content = JsonContent.Create(requestBody);

            // Step 5: Send request to Gemini
            using var response =
                await _httpClient.SendAsync(request);

            // Step 6: Read Gemini response
            string responseBody =
                await response.Content.ReadAsStringAsync();

            // Step 7: Display actual Gemini error if request fails
if (!response.IsSuccessStatusCode)
{
    Console.WriteLine(
        "GEMINI ERROR STATUS: " + response.StatusCode);

    Console.WriteLine(
        "GEMINI RESPONSE CONTENT TYPE: " +
        response.Content.Headers.ContentType?.MediaType);

    // Inspect the response without printing credentials
    if (response.Content.Headers.ContentType?.MediaType
        == "application/json")
    {
        try
        {
            using var errorJson = JsonDocument.Parse(responseBody);

            if (errorJson.RootElement.TryGetProperty(
                "error", out var error))
            {
                if (error.TryGetProperty(
                    "message", out var message))
                {
                    Console.WriteLine(
                        "GEMINI ERROR MESSAGE: " +
                        message.GetString());
                }
                else
                {
                    Console.WriteLine(
                        "Gemini returned an error without a message.");
                }
            }
        }
        catch (JsonException)
        {
            Console.WriteLine(
                "The response is not valid JSON.");
        }
    }
    else
    {
        Console.WriteLine(
            "The response is not JSON. A proxy or security gateway may be involved.");
    }

    response.EnsureSuccessStatusCode();
}

            // Step 8: Extract embedding values
            using var json =
                JsonDocument.Parse(responseBody);

            var values = json.RootElement
                .GetProperty("embedding")
                .GetProperty("values");

            // Step 9: Return embedding vector
            return values.EnumerateArray()
                .Select(value => value.GetSingle())
                .ToList();
        }
    }
}