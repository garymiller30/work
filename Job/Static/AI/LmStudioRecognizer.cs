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
   

    public static class LmStudioRecognizer
    {
        private static readonly HttpClient client = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(2) // Запас часу, якщо модель тільки завантажується
        };

        public static async Task<string> RecognizeAsync(IPdfAssistantSettings settings, StringContent content)
        {

            // 3. Відправляємо запит на локальний сервер LM Studio
            var response = await client.PostAsync(settings.ApiUrl, content);
            response.EnsureSuccessStatusCode();

            string responseString = await response.Content.ReadAsStringAsync();

            return responseString;

        }
    }
}
