using System.Drawing.Drawing2D;

namespace MillionaireGame.Forms;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        StartPosition = FormStartPosition.CenterScreen;
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        MakeHelpLabelsHexagon();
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
    
    private void MakeHelpLabelsHexagon()
    {
        List<Label> labels = [label_About, label_Start_Game];
        foreach (Label label in labels)
        {
            Point[] points =
            {
                new (label.Width / 9, 0),
                new (label.Width * 8 / 9, 0),
                new (label.Width, label.Height / 2),
                new (label.Width * 8 / 9, label.Height),
                new (label.Width / 9, label.Height),
                new (0, label.Height / 2)
            };
            GraphicsPath path = new GraphicsPath();
            path.AddPolygon(points);
            label.Region = new Region(path);
        }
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
}