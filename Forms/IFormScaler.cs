using System.Drawing.Drawing2D;

namespace MillionaireGame.Forms;

public interface IFormScaler
{
    public static void AdjustFontSize(Form form)
    {
        foreach (Control control in form.Controls)
        {
            control.Font = control is Label ? new Font(control.Font.FontFamily, 22) 
                : new Font(control.Font.FontFamily, 15);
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
}