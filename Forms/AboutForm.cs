namespace MillionaireGame.Forms;

public partial class AboutForm : Form
{
    public AboutForm()
    {
        InitializeComponent();
    }
    
    private void AboutForm_Load(object sender, EventArgs e)
    {
        label_Title.BackColor = Color.Transparent;
        label_Game_Name.BackColor = Color.Transparent;
        label_Description.BackColor  = Color.Transparent;
        label_Version.BackColor = Color.Transparent;
        label_Developer.BackColor = Color.Transparent;
    }
}