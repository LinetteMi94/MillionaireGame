using System.Text.Json;
using MillionaireGame.Models;

namespace MillionaireGame.Services;

public static class QuestionService
{
    public static List<Question> GetQuestions(string fileName)
    {
        if (!File.Exists(fileName)) return [];
        var json = File.ReadAllText(fileName);
        return JsonSerializer.Deserialize<List<Question>>(json) ?? [];
    }
}