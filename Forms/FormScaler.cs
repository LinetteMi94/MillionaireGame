using System.Drawing.Drawing2D;

namespace MillionaireGame.Forms;

/// <summary>
/// Предоставляет методы для настройки размеров и расположения элементов форм.
/// </summary>
public static class FormScaler
{
    private static float _scaleX;
    private static float _scaleY;

    /// <summary>
    /// Настраивает размер шрифта элементов формы в зависимости от её размеров.
    /// </summary>
    /// <param name="form">Форма, элементы которой требуют настройки.</param>
    /// <param name="labelFontSize">Исходный размер шрифта надписей.</param>
    /// <param name="buttonFontSize">Исходный размер шрифта кнопок.</param>
    public static void AdjustFontSize(Form form, int labelFontSize = 22, int buttonFontSize = 15)
    {
        foreach (Control control in form.Controls)
        {
            control.Font = control is Label
                ? new Font(control.Font.FontFamily, labelFontSize)
                : new Font(control.Font.FontFamily, buttonFontSize);
            while (TextRenderer.MeasureText(control.Text, control.Font,
                       control.ClientSize, TextFormatFlags.WordBreak).Width >= control.ClientSize.Width ||
                   TextRenderer.MeasureText(control.Text, control.Font,
                       control.ClientSize, TextFormatFlags.WordBreak).Height >= control.ClientSize.Height)
            {
                control.Font = new Font(control.Font.FontFamily, control.Font.Size - 2);
            }
        }
    }

    /// <summary>
    /// Придаёт элементам подсказок форму шестиугольника.
    /// </summary>
    /// <param name="x">Горизонтальная координата расположения.</param>
    /// <param name="y">Вертикальная координата расположения.</param>
    /// <param name="controls">Список элементов управления для изменения формы.</param>
    public static void MakeButtonsHexagon(int x, int y, List<Control> controls)
    {
        foreach (Control control in controls)
        {
            Point[] points =
            {
                new(control.Width / y, 0),
                new(control.Width * x / y, 0),
                new(control.Width, control.Height / 2),
                new(control.Width * x / y, control.Height),
                new(control.Width / y, control.Height),
                new(0, control.Height / 2)
            };
            GraphicsPath path = new GraphicsPath();
            path.AddPolygon(points);
            control.Region = new Region(path);
        }
    }

    /// <summary>
    /// Изменяет размеры и расположение элементов формы при изменении её размера.
    /// </summary>
    /// <param name="form">Форма, размеры которой изменяются.</param>
    /// <param name="originalSize">Исходный размер формы.</param>
    /// <param name="originalControlsBounds">Исходные координаты и размеры элементов управления.</param>
    public static void ResizeForm(Form form, Size originalSize, Dictionary<Control, Rectangle> originalControlsBounds)
    {
        _scaleX = form.Width * 1f / originalSize.Width;
        _scaleY = form.Height * 1f / originalSize.Height;
        foreach (Control control in form.Controls)
        {
            Rectangle originalBounds = originalControlsBounds[control];
            originalBounds.X = (int)(originalBounds.X * _scaleX);
            originalBounds.Y = (int)(originalBounds.Y * _scaleY);
            originalBounds.Width = (int)(originalBounds.Width * _scaleX);
            originalBounds.Height = (int)(originalBounds.Height * _scaleY);
            control.Bounds = originalBounds;
        }
    }

    /// <summary>
    /// Отрисовывает оформление кнопки формы шестиугольника в заданных координатах.
    /// </summary>
    /// <param name="x">Координата X.</param>
    /// <param name="y">Координата Y.</param>
    /// <param name="sender">Объект, вызвавший событие отрисовки.</param>
    /// <param name="e">Данные события отрисовки.</param>
    public static void HexagonPaint(int x, int y, object sender, PaintEventArgs e)
    {
        Button button = (Button)sender;
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Point[] points =
        [
            new(button.Width / y, 1),
            new(button.Width * x / y, 1),
            new(button.Width - 1, button.Height / 2),
            new(button.Width * x / y, button.Height - 1),
            new(button.Width / y, button.Height - 1),
            new(1, button.Height / 2)
        ];
        using Pen pen = new Pen(Color.Gold, 4);
        e.Graphics.DrawPolygon(pen, points);
    }
}