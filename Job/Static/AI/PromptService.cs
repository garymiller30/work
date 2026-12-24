using Interfaces.Profile;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobSpace.Static.AI
{
    public static class PromptService
    {
        public static string GetPrompt(string fileName) 
        {
            // шлях до файлу шаблону: папка програми\db\prompts\{fileName}
            var path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "db", "prompts", fileName);
            if (!System.IO.File.Exists(path))
            {
                throw new System.IO.FileNotFoundException($"Prompt file not found: {path}");
            }
            return System.IO.File.ReadAllText(path);
        }
    }
}
