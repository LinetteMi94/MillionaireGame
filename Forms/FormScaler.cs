using System.Drawing.Drawing2D;

namespace MillionaireGame.Forms;

public static class FormScaler
{
    private static float _scaleX;
    private static float _scaleY;
    
    public static void AdjustFontSize(Form form, int labelFontSize = 22, int buttonFontSize = 15)
    {
        foreach (Control control in form.Controls)
        {
            control.Font = control is Label ? new Font(control.Font.FontFamily, labelFontSize) 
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
    
    public static void MakeHelpControlsHexagon(int x, int y, List<Control> controls)
    {
        foreach (Control control in controls)
        {
            Point[] points =
            {
                new (control.Width / y, 0),
                new (control.Width * x / y, 0),
                new (control.Width, control.Height / 2),
                new (control.Width * x / y, control.Height),
                new (control.Width / y, control.Height),
                new (0, control.Height / 2)
            };
            GraphicsPath path = new GraphicsPath();
            path.AddPolygon(points);
            control.Region = new Region(path);
        }
    }
    
    public static void ResizeForm(Form form, Size originalSize, Dictionary<Control, Rectangle> originalControlsBounds)
    {
        _scaleX = form.Width*1f/originalSize.Width;
        _scaleY = form.Height*1f/originalSize.Height;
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
}