using System.Text;
using System.Text.Json;
using static System.Net.WebRequestMethods;

namespace RagApi.Services
{
    public class LlmService
    {
        private readonly HttpClient _httpClient;

        public LlmService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> Generate(string prompt)
        {
            try
            {
                var body = new
                {
                    model = "phi3",
                    prompt = prompt,
                    stream = false
                };

                var response = await _httpClient.PostAsync(
                    "http://localhost:11434/api/generate",
                    new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
                );

                if (!response.IsSuccessStatusCode)
                {
                    return "Error: Failed to get response from model";
                }

                var responseString = await response.Content.ReadAsStringAsync();

                using var doc = JsonDocument.Parse(responseString);

                var result = doc.RootElement.GetProperty("response").GetString();

                return result ?? "No response from model";               

            }
            catch (Exception)
            {

                return "Error occured";
            }
        }
    }
}
