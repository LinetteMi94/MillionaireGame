namespace MillionaireGame.Forms;

/// <summary>
/// Форма с информацией о приложении.
/// </summary>
public partial class AboutForm : Form
{
    private readonly Dictionary<Control, Rectangle> _originalControlsBounds = new();
    private readonly Size _originalFormSize;
    
    public AboutForm()
    {
        InitializeComponent();
        _originalFormSize = Size;
        StartPosition = FormStartPosition.CenterScreen;
        foreach (Control control in Controls) { _originalControlsBounds.Add(control, control.Bounds); }
    }
    
    /// <summary>
    /// Обрабатывает загрузку формы.
    /// </summary>
    private void AboutForm_Load(object sender, EventArgs e)
    {
        label_Title.BackColor = Color.Transparent;
        label_Game_Name.BackColor = Color.Transparent;
        label_Description.BackColor  = Color.Transparent;
        label_Version.BackColor = Color.Transparent;
        label_Developer.BackColor = Color.Transparent;
    }
    
    /// <summary>
    /// Обрабатывает изменение размера формы.
    /// </summary>
    private void AboutForm_Resize(object sender, EventArgs e)
    {
        FormScaler.ResizeForm(this, _originalFormSize, _originalControlsBounds);
        FormScaler.AdjustFontSize(this);
    }
}