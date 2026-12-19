using Interfaces;
using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace JobSpace.Static.AI
{
    public class CoverSchema
    {
        [JsonPropertyName("board_width")]
        public double BoardWidth { get; set; }

        [JsonPropertyName("board_height")]
        public double BoardHeight { get; set; }

        [JsonPropertyName("rasstav_mm")]
        public double Hinge { get; set; }

        [JsonPropertyName("spine")]
        public double Spine { get; set; }

        [JsonPropertyName("wrap")]
        public double Wrap { get; set; }

        [JsonPropertyName("total_width")]
        public double TotalWidth { get; set; }

        [JsonPropertyName("total_height")]
        public double TotalHeight { get; set; }

        // Математична перевірка геометрії схеми
        public bool IsValid()
        {
            double calcWidth = (Wrap * 2) + (BoardWidth * 2) + (Hinge * 2) + Spine;
            double calcHeight = (Wrap * 2) + BoardHeight;

            return Math.Abs(calcWidth - TotalWidth) < 0.1 &&
                   Math.Abs(calcHeight - TotalHeight) < 0.1;
        }

        // Автоматично виправляє переплутані місцями board і total
        public void Normalize()
        {
            if (BoardWidth > TotalWidth)
            {
                (BoardWidth, TotalWidth) = (TotalWidth, BoardWidth);
            }

            if (BoardHeight > TotalHeight)
            {
                (BoardHeight, TotalHeight) = (TotalHeight, BoardHeight);
            }
        }

        public void RecalculateHinge()
        {
            double remaining = TotalWidth - (2 * Wrap) - (2 * BoardWidth) - Spine;
            double calculatedHinge = remaining / 2.0;

            // Перевіряємо, що значення адекватне (наприклад, від 3 до 15 мм)
            if (calculatedHinge >= 3 && calculatedHinge <= 15)
            {
                Hinge = calculatedHinge;
            }
        }
    }

    public static class LmStudioRecognizer
    {
        private static readonly HttpClient client = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(2) // Запас часу, якщо модель тільки завантажується
        };

        public static async Task<CoverSchema?> RecognizeAsync(string imagePath, IPdfAssistantSettings settings)
        {
            // 1. Читаємо картинку і кодуємо в Base64
            byte[] imageBytes = await File.ReadAllBytesAsync(imagePath);
            string base64Image = Convert.ToBase64String(imageBytes);

            // Визначаємо MIME-тип
            string ext = Path.GetExtension(imagePath).ToLower();
            string mimeType = ext == ".png" ? "image/png" : "image/jpeg";
            string dataUrl = $"data:{mimeType};base64,{base64Image}";

            string prompt = @"Analyze this hardcover book cover layout diagram (схема твердої палітурки).
Find the exact numeric dimensions in millimeters using these visual rules:
- ""board_width"" and ""board_height"": Look inside the ""Сторонка"" (cover board) rectangle for the format ""WIDTH x HEIGHT"" (e.g., ""208 x 216""). The first number is board_width, the second number is board_height. These are SMALLER than total_width and total_height.
- ""rasstav_mm"": The number labeled ""Расстав"" (between board and spine).
- ""spine"": The number labeled ""Корешок"" (the center vertical strip).
- ""wrap"": The outer margin number labeled ""На загин"" (top, bottom, left, and right edges).
- ""total_width"": The LARGEST number located along the very bottom outer edge of the entire diagram (sum of wrap + board_width + rasstav_mm + spine + rasstav_mm + board_width + wrap).
- ""total_height"": The number located along the very right outer edge of the entire diagram (sum of wrap + board_height + wrap).

Return ONLY a valid JSON object matching this exact structure, with no markdown (no ```json) and no explanations:
{
  ""board_width"": number,
  ""board_height"": number,
  ""rasstav_mm"": number,
  ""spine"": number,
  ""wrap"": number,
  ""total_width"": number,
  ""total_height"": number
}";

            // 2. Формуємо тіло запиту в OpenAI-форматі для LM Studio
            var requestBody = new
            {
                model = settings.ModelName,
                temperature = 0.0, // Мінімальна креативність для точності цифр
                messages = new[]
                {
                new
                {
                    role = "user",
                    content = new object[]
                    {
                        new { type = "text", text = prompt },
                        new { type = "image_url", image_url = new { url = dataUrl } }
                    }
                }
            }
            };

            string jsonPayload = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            // 3. Відправляємо запит на локальний сервер LM Studio
            var response = await client.PostAsync(settings.ApiUrl, content);
            response.EnsureSuccessStatusCode();

            string responseString = await response.Content.ReadAsStringAsync();

            // 4. Витягуємо текст відповіді
            using JsonDocument doc = JsonDocument.Parse(responseString);
            string rawText = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "";

            // 5. На випадок, якщо модель все ж обгорне JSON у ```json ... ```
            string cleanJson = rawText
                .Replace("```json", "")
                .Replace("```", "")
                .Trim();

            return JsonSerializer.Deserialize<CoverSchema>(cleanJson);
        }
    }
}
