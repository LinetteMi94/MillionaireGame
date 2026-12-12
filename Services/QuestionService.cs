using System.Text.Json;
using MillionaireGame.Models;

namespace MillionaireGame.Services;

/// <summary>
/// Предоставляет класс для работы с вопросами.
/// </summary>
public static class QuestionService
{
    /// <summary>
    /// Загружает список вопросов из указанного JSON-файла.
    /// </summary>
    /// <param name="fileName">Имя JSON-файла с вопросами.</param>
    /// <returns>Список загруженных вопросов.</returns>
    public static List<Question> GetQuestions(string fileName)
    {
        if (!File.Exists(fileName)) return [];
        var json = File.ReadAllText(fileName);
        return JsonSerializer.Deserialize<List<Question>>(json) ?? [];
    }
}