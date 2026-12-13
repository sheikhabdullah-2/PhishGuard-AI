
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace PhishGuard_AI
{
    public class AIManager
    {
        private static readonly HttpClient client = new HttpClient();

        private string apiUrl = "http://127.0.0.1:1234/v1/chat/completions";
     

        public async Task<string> GetExplanation( string url, int score, string result)
        {
            try
            {
                string prompt =
                    "You are a cybersecurity assistant. " +
                    "Explain the URL security analysis in simple language. " +
                    "URL: " + url +
                    "\nRisk Score: " + score +
                    "\nDetection Result: " + result +
                    "\nExplain why this URL may be risky. " +
                    "Do not claim that the URL is confirmed malicious " +
                    "based only on the score. Keep the explanation short as possible.";

                var requestData = new
                {
                    model = "qwen3-4b-instruct-2507",
                    messages = new[]
                    {
                        new
                        {
                            role = "system",
                            content = "You are a helpful cybersecurity assistant."
                        },
                        new
                        {
                            role = "user",
                            content = prompt
                        }
                    },
                    temperature = 0.3,
                    max_tokens = 200,
                    stream = false
                };

                string json = JsonSerializer.Serialize(requestData);

                var content = new StringContent( json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(apiUrl, content);

                response.EnsureSuccessStatusCode();

                string responseText =  await response.Content.ReadAsStringAsync();

                using (JsonDocument doc = JsonDocument.Parse(responseText))
                {
                    string explanation = doc.RootElement
                        .GetProperty("choices")[0]
                        .GetProperty("message")
                        .GetProperty("content")
                        .GetString();

                    return explanation;
                }
            }
            catch (Exception ex)
            {
                return "AI Error: " + ex.Message;
            }
        }
    }
}
