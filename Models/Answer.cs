namespace MillionaireGame.Models;

/// <summary>
/// Представляет вариант ответа на вопрос.
/// </summary>
public class Answer
{
    public string Text { get; set; }
    public bool IsCorrect { get; set; }
}