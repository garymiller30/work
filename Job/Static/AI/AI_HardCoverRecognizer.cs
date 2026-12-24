using FtpClient;
using Interfaces;
using System;
using System.Collections.Generic;
using System.Configuration;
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

        [JsonPropertyName("koreshok_mm")]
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

    }


    public static class AI_HardCoverRecognizer
    {
        public static async Task<CoverSchema?> RecognizeAsync(string imagePath, IPdfAssistantSettings settings)
        {
            // 1. Читаємо картинку і кодуємо в Base64
            byte[] imageBytes = await File.ReadAllBytesAsync(imagePath);
            string base64Image = Convert.ToBase64String(imageBytes);

            // Визначаємо MIME-тип
            string ext = Path.GetExtension(imagePath).ToLower();
            string mimeType = ext == ".png" ? "image/png" : "image/jpeg";
            string dataUrl = $"data:{mimeType};base64,{base64Image}";

            string prompt = PromptService.GetPrompt("ai_pdf_hardcover.txt");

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

            var responseString = await LmStudioRecognizer.RecognizeAsync(settings,content);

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
