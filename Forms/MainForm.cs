using System.Drawing.Drawing2D;

namespace MillionaireGame.Forms;

/// <summary>
/// Главная форма приложения.
/// </summary>
public partial class MainForm : Form
{
    private readonly Size _originalFormSize;
    private readonly Dictionary<Control, Rectangle> _originalControlsBounds = new();
    private readonly List<Control> _controls = [];
    private readonly List<Control> _gradeControls = [];
    
    public MainForm()
    {
        InitializeComponent();
        StartPosition = FormStartPosition.CenterScreen;
        _originalFormSize = Size;
        _controls = [button_About, button_Start_Game, button_Kids_Mode, button_Normal_Mode];
        _gradeControls = [button_Grade0, button_Grade1, button_Grade2, button_Grade3, button_Grade4,
        button_Grade5, button_Grade6, button_Grade7, button_Grade8, button_Grade9,
        button_Grade10, button_Grade11];
        foreach (Control control in Controls) { _originalControlsBounds.Add(control, control.Bounds); }
    }

    /// <summary>
    /// Обрабатывает загрузку главной формы.
    /// </summary>
    private void MainForm_Load(object sender, EventArgs e)
    {
        FormScaler.MakeButtonsHexagon(8, 9, _controls);
        FormScaler.MakeButtonsHexagon(3, 4, _gradeControls);
    }

    /// <summary>
    /// Обрабатывает нажатие кнопки начала игры.
    /// </summary>
    private void button_Start_Game_Click(object sender, EventArgs e)
    {
        button_About.Visible = false;
        button_Start_Game.Visible = false;
        button_Kids_Mode.Visible = true;
        button_Normal_Mode.Visible = true;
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
    /// Отрисовывает оформление большой кнопки.
    /// </summary>
    private void big_Button_Paint(object sender, PaintEventArgs e)
    {
        FormScaler.HexagonPaint(8,9,sender, e);
    }
    
    /// <summary>
    /// Отрисовывает оформление маленькой кнопки.
    /// </summary>
    private void small_Button_Paint(object sender, PaintEventArgs e)
    {
        FormScaler.HexagonPaint(3,4,sender, e);
    }
    
    /// <summary>
    /// Обрабатывает изменение размера главной формы.
    /// </summary>
    private void MainForm_Resize(object sender, EventArgs e)
    {
        FormScaler.ResizeForm(this, _originalFormSize, _originalControlsBounds);
        FormScaler.MakeButtonsHexagon(8, 9, _controls);
        FormScaler.MakeButtonsHexagon(3, 4, _gradeControls);
        FormScaler.AdjustFontSize(this, 48, 28);
    }

    /// <summary>
    /// Открывает игровую форму с вопросами из указанного JSON-файла.
    /// </summary>
    /// <param name="json">Путь к JSON-файлу с вопросами.</param>
    private void Open_GameForm(string json)
    {
        var gameForm = new GameForm(json);
        gameForm.FormClosed += (_, _) => Close();
        gameForm.Show();
        Hide();
    }
    
    /// <summary>
    /// Обрабатывает нажатие кнопки обычного режима игры.
    /// </summary>
    private void button_Normal_Mode_Click(object sender, EventArgs e) => Open_GameForm("Data/NormalQuestions.json");

    /// <summary>
    /// Обрабатывает нажатие кнопки детского режима игры.
    /// </summary>
    private void button_Kids_Mode_Click(object sender, EventArgs e)
    {
        label_Name.Text = "Выбери класс";
        button_Kids_Mode.Visible = false;
        button_Normal_Mode.Visible = false;
        foreach (var control in _gradeControls)
        {
            control.Visible = true;
        }
    }

    private void button_Grade0_Click(object sender, EventArgs e) => Open_GameForm("Data/Grade0_Questions.json");
    private void button_Grade1_Click(object sender, EventArgs e) => Open_GameForm("Data/Grade1_Questions.json");
    private void button_Grade2_Click(object sender, EventArgs e) => Open_GameForm("Data/Grade2_Questions.json");
    private void button_Grade3_Click(object sender, EventArgs e) => Open_GameForm("Data/Grade3_Questions.json");
    private void button_Grade4_Click(object sender, EventArgs e) => Open_GameForm("Data/Grade4_Questions.json");
    private void button_Grade5_Click(object sender, EventArgs e) => Open_GameForm("Data/Grade5_Questions.json");
    private void button_Grade6_Click(object sender, EventArgs e) => Open_GameForm("Data/Grade6_Questions.json");
    private void button_Grade7_Click(object sender, EventArgs e) => Open_GameForm("Data/Grade7_Questions.json");
    private void button_Grade8_Click(object sender, EventArgs e) => Open_GameForm("Data/Grade8_Questions.json");
    private void button_Grade9_Click(object sender, EventArgs e) => Open_GameForm("Data/Grade9_Questions.json");
    private void button_Grade10_Click(object sender, EventArgs e) => Open_GameForm("Data/Grade10_Questions.json");
    private void button_Grade11_Click(object sender, EventArgs e) => Open_GameForm("Data/Grade11_Questions.json");

}