using System.Drawing.Drawing2D;

namespace MillionaireGame.Forms;

/// <summary>
/// Главная форма приложения.
/// </summary>
public partial class MainForm : Form
{
    private readonly Size _originalFormSize;
    private readonly Dictionary<Control, Rectangle> _originalControlsBounds = new();
    
    public MainForm()
    {
        InitializeComponent();
        StartPosition = FormStartPosition.CenterScreen;
        _originalFormSize = Size;
        foreach (Control control in Controls) { _originalControlsBounds.Add(control, control.Bounds); }
    }

    /// <summary>
    /// Обрабатывает загрузку главной формы.
    /// </summary>
    private void MainForm_Load(object sender, EventArgs e)
    {
        List<Control> controls = [button_About, button_Start_Game];
        FormScaler.MakeHelpControlsHexagon(8, 9, controls);
    }

    /// <summary>
    /// Обрабатывает нажатие кнопки начала игры.
    /// </summary>
    private void button_Start_Game_Click(object sender, EventArgs e)
    {
        var gameForm = new GameForm("Data/Questions.json");
        gameForm.FormClosed += (_, _) => Close();
        gameForm.Show();
        Hide();
    }

    /// <summary>
    /// Открывает форму с информацией о приложении.
    /// </summary>
    private void button_About_Click(object sender, EventArgs e)
    {
        var aboutForm = new AboutForm();
        aboutForm.Show();
    }
    
    /// <summary>
    /// Отрисовывает оформление кнопки.
    /// </summary>
    private void button_Paint(object sender, PaintEventArgs e)
    {
        Button button = (Button)sender;
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Point[] points =
        [
            new (button.Width / 9, 1),
            new (button.Width * 8 / 9, 1),
            new (button.Width - 1, button.Height / 2),
            new (button.Width * 8 / 9, button.Height - 1),
            new (button.Width / 9, button.Height - 1),
            new (1, button.Height / 2)
        ];
        using Pen pen = new Pen(Color.Gold, 4);
        e.Graphics.DrawPolygon(pen, points);
    }
    
    /// <summary>
    /// Обрабатывает изменение размера главной формы.
    /// </summary>
    private void MainForm_Resize(object sender, EventArgs e)
    {
        FormScaler.ResizeForm(this, _originalFormSize, _originalControlsBounds);
        List<Control> controls = [button_Start_Game, button_About];
        FormScaler.MakeHelpControlsHexagon(8, 9, controls);
        FormScaler.AdjustFontSize(this, 48, 28);
    }
}