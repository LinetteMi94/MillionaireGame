using System.Drawing.Drawing2D;

namespace MillionaireGame.Forms;

public partial class MainForm : Form, IFormScaler
{
    private readonly Size _originalFormSize;
    private float _scaleX;
    private float _scaleY;
    private readonly Dictionary<Control, Rectangle> _originalControlsBounds = new();
    
    public MainForm()
    {
        InitializeComponent();
        StartPosition = FormStartPosition.CenterScreen;
        _originalFormSize = Size;
        foreach (Control control in Controls) { _originalControlsBounds.Add(control, control.Bounds); }
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        List<Control> controls = [label_About, label_Start_Game, button1];
        IFormScaler.MakeHelpControlsHexagon(8, 9, controls);
    }

    private void label_Start_Game_Click(object sender, EventArgs e)
    {
        var gameForm = new GameForm();
        gameForm.FormClosed += (s, args) => Close();
        gameForm.Show();
        Hide();
    }

    private void label_About_Click(object sender, EventArgs e)
    {
        var aboutForm = new AboutForm();
        aboutForm.Show();
    }
    
    private void label_Paint(object sender, PaintEventArgs e)
    {
        Label label = (Label)sender;
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Point[] points =
        [
            new (label.Width / 9, 1),
            new (label.Width * 8 / 9, 1),
            new (label.Width - 1, label.Height / 2),
            new (label.Width * 8 / 9, label.Height - 1),
            new (label.Width / 9, label.Height - 1),
            new (1, label.Height / 2)
        ];
        using Pen pen = new Pen(Color.Gold, 4);
        e.Graphics.DrawPolygon(pen, points);
    }
    
    private void MainForm_Resize(object sender, EventArgs e)
    {
        _scaleX = Width*1f/_originalFormSize.Width;
        _scaleY = Height*1f/_originalFormSize.Height;
        foreach (Control control in Controls)
        {
            Rectangle originalBounds = _originalControlsBounds[control];
            originalBounds.X = (int)(originalBounds.X * _scaleX);
            originalBounds.Y = (int)(originalBounds.Y * _scaleY);
            originalBounds.Width = (int)(originalBounds.Width * _scaleX);
            originalBounds.Height = (int)(originalBounds.Height * _scaleY);
            control.Bounds = originalBounds;
        }
        IFormScaler.AdjustFontSize(this);
    }
}