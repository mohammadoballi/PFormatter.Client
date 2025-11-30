using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http.Json;

namespace PFormatter.Client.Services
{
    public class AiService
    {
        private readonly HttpClient _http;

        public AiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<string?> AskAsync(string prompt)
        {
            var response = await _http.PostAsJsonAsync("ai/ask", new { prompt });

            if (!response.IsSuccessStatusCode)
                return "Error: AI request failed.";

            var result = await response.Content.ReadFromJsonAsync<AiResponse>();
            return result?.Reply;
        }

        // === NOTE AI FEATURES ===

        public async Task<string> ImproveNoteAsync(string content)
        {
            var prompt = $"حسّن الملاحظة التالية واجعلها مرتبة ومختصرة وواضحة:\n\n{content}";
            return await SendPromptAsync(prompt);
        }

        public async Task<string> SummarizeNoteAsync(string content)
        {
            var prompt = $"لخّص النص التالي في نقاط مختصرة:\n\n{content}";
            return await SendPromptAsync(prompt);
        }

        public async Task<string> ExpandNoteAsync(string content)
        {
            var prompt = $"وسّع الفكرة التالية وأضف تفاصيل مفيدة:\n\n{content}";
            return await SendPromptAsync(prompt);
        }

        public async Task<string> TranslateNoteAsync(string content, string targetLang = "English")
        {
            var prompt = $"ترجم النص التالي إلى {targetLang}:\n\n{content}";
            return await SendPromptAsync(prompt);
        }

        // === TODO AI FEATURES ===

        public async Task<string> SuggestSubtasksAsync(string taskTitle)
        {
            var prompt = $"اقترح مهام فرعية للمهمة التالية (أعطني قائمة مرقمة فقط):\n\n{taskTitle}";
            return await SendPromptAsync(prompt);
        }

        public async Task<string> ImproveTaskAsync(string taskTitle)
        {
            var prompt = $"حسّن صياغة المهمة التالية واجعلها أوضح وأكثر تحديداً:\n\n{taskTitle}";
            return await SendPromptAsync(prompt);
        }

        public async Task<string> EstimateTimeAsync(string taskTitle)
        {
            var prompt = $"قدّر الوقت اللازم لإنجاز المهمة التالية مع تفسير مختصر:\n\n{taskTitle}";
            return await SendPromptAsync(prompt);
        }

        public async Task<string> PrioritizeTasksAsync(List<string> tasks)
        {
            var taskList = string.Join("\n", tasks.Select((t, i) => $"{i + 1}. {t}"));
            var prompt = $"رتّب المهام التالية حسب الأولوية مع تفسير مختصر:\n\n{taskList}";
            return await SendPromptAsync(prompt);
        }

        public async Task<string> GenerateTasksFromGoalAsync(string goal)
        {
            var prompt = $"اقترح قائمة مهام لتحقيق الهدف التالي:\n\n{goal}";
            return await SendPromptAsync(prompt);
        }

        // === HELPER ===

        private async Task<string> SendPromptAsync(string prompt)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("ai/ask", new { prompt });

                if (!response.IsSuccessStatusCode)
                    return "❌ فشل الطلب - حاول مرة أخرى";

                var result = await response.Content.ReadFromJsonAsync<AiResponse>();
                return result?.Reply ?? "❌ لم يتم الحصول على رد";
            }
            catch (Exception ex)
            {
                return $"❌ خطأ: {ex.Message}";
            }
        }
    }

    public class AiResponse
    {
        public string? Reply { get; set; }
    }
}
