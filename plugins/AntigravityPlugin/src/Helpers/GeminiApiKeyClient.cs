namespace Loupedeck.AntigravityPlugin
{
    using System;
    using System.Net.Http;
    using System.Text;
    using System.Text.Json;
    using System.Threading.Tasks;

    /// <summary>
    /// Client for interacting with Google Gemini API using API Key authentication
    /// This is the recommended approach for most Gemini API usage
    /// </summary>
    public class GeminiApiKeyClient
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;
        private readonly string _model;

        /// <summary>
        /// Initialize the Gemini client with an API key
        /// </summary>
        /// <param name="apiKey">Google AI Studio API key</param>
        /// <param name="model">Model to use (default: gemini-3-pro-preview)</param>
        public GeminiApiKeyClient(string apiKey, string model = "gemini-3-pro-preview")
        {
            _apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
            _model = model;
            _httpClient = new HttpClient();
        }

        /// <summary>
        /// Generate content using Gemini API
        /// </summary>
        /// <param name="prompt">The prompt to send to Gemini</param>
        /// <param name="temperature">Temperature for generation (0.0 to 2.0, default 0.7)</param>
        /// <param name="maxTokens">Maximum tokens to generate (default 1024)</param>
        /// <param name="thinkingLevel">Thinking level: LOW, MEDIUM, or HIGH (default null)</param>
        /// <param name="useGoogleSearch">Enable Google Search tool (default false)</param>
        /// <returns>Generated text response</returns>
        public async Task<string> GenerateContentAsync(
            string prompt, 
            double temperature = 0.7, 
            int maxTokens = 1024,
            string thinkingLevel = null,
            bool useGoogleSearch = false)
        {
            try
            {
                var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={_apiKey}";

                // Build request body dynamically based on parameters
                dynamic requestBody = new System.Dynamic.ExpandoObject();
                var requestDict = (System.Collections.Generic.IDictionary<string, object>)requestBody;
                
                requestDict["contents"] = new[]
                {
                    new
                    {
                        role = "user",
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                };
                
                requestDict["generationConfig"] = new
                {
                    temperature = temperature,
                    maxOutputTokens = maxTokens
                };

                // Add thinking config if specified
                if (!string.IsNullOrEmpty(thinkingLevel))
                {
                    requestDict["thinkingConfig"] = new
                    {
                        thinkingLevel = thinkingLevel.ToUpper()
                    };
                }

                // Add tools if requested
                if (useGoogleSearch)
                {
                    requestDict["tools"] = new[]
                    {
                        new
                        {
                            googleSearch = new { }
                        }
                    };
                }

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                PluginLog.Info($"Sending request to Gemini ({_model})...");
                var response = await _httpClient.PostAsync(url, content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    PluginLog.Error($"Gemini API call failed: {responseBody}");
                    return null;
                }

                var geminiResponse = JsonSerializer.Deserialize<GeminiResponse>(responseBody);

                if (geminiResponse?.candidates != null && geminiResponse.candidates.Length > 0)
                {
                    var firstCandidate = geminiResponse.candidates[0];
                    if (firstCandidate?.content?.parts != null && firstCandidate.content.parts.Length > 0)
                    {
                        return firstCandidate.content.parts[0].text;
                    }
                }

                PluginLog.Warning("No content in Gemini response");
                return null;
            }
            catch (Exception ex)
            {
                PluginLog.Error($"Gemini API error: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Generate content with streaming (for real-time responses)
        /// </summary>
        /// <param name="prompt">The prompt to send to Gemini</param>
        /// <param name="onChunk">Callback for each chunk of text received</param>
        /// <param name="temperature">Temperature for generation</param>
        /// <param name="maxTokens">Maximum tokens to generate</param>
        public async Task<bool> GenerateContentStreamAsync(
            string prompt, 
            Action<string> onChunk, 
            double temperature = 0.7, 
            int maxTokens = 1024)
        {
            try
            {
                var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:streamGenerateContent?key={_apiKey}";

                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = prompt }
                            }
                        }
                    },
                    generationConfig = new
                    {
                        temperature = temperature,
                        maxOutputTokens = maxTokens
                    }
                };

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(url, content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    PluginLog.Error($"Gemini streaming API call failed: {responseBody}");
                    return false;
                }

                // Parse streaming response (simplified - real implementation would handle SSE)
                var geminiResponse = JsonSerializer.Deserialize<GeminiResponse>(responseBody);
                
                if (geminiResponse?.candidates != null && geminiResponse.candidates.Length > 0)
                {
                    var firstCandidate = geminiResponse.candidates[0];
                    if (firstCandidate?.content?.parts != null && firstCandidate.content.parts.Length > 0)
                    {
                        onChunk?.Invoke(firstCandidate.content.parts[0].text);
                        return true;
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                PluginLog.Error($"Gemini streaming API error: {ex.Message}");
                return false;
            }
        }

        #region JSON Models

        private class GeminiResponse
        {
            public Candidate[] candidates { get; set; }
        }

        private class Candidate
        {
            public Content content { get; set; }
        }

        private class Content
        {
            public Part[] parts { get; set; }
        }

        private class Part
        {
            public string text { get; set; }
        }

        #endregion
    }
}
