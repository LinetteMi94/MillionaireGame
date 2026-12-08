using System.ComponentModel;

namespace MillionaireGame.Forms;

partial class MainForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
        label_Name = new System.Windows.Forms.Label();
        button_Start_Game = new System.Windows.Forms.Button();
        button_About = new System.Windows.Forms.Button();
        SuspendLayout();
        // 
        // label_Name
        // 
        label_Name.BackColor = System.Drawing.Color.Transparent;
        label_Name.Font = new System.Drawing.Font("Comic Sans MS", 28.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Name.ForeColor = System.Drawing.Color.Goldenrod;
        label_Name.Location = new System.Drawing.Point(104, 9);
        label_Name.Name = "label_Name";
        label_Name.Size = new System.Drawing.Size(634, 216);
        label_Name.TabIndex = 3;
        label_Name.Text = "Игра \r\n\"Кто хочет стать миллионером?\"";
        label_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // button_Start_Game
        // 
        button_Start_Game.BackColor = System.Drawing.Color.Navy;
        button_Start_Game.Cursor = System.Windows.Forms.Cursors.Hand;
        button_Start_Game.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        button_Start_Game.Font = new System.Drawing.Font("Comic Sans MS", 25.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)));
        button_Start_Game.ForeColor = System.Drawing.Color.Goldenrod;
        button_Start_Game.Location = new System.Drawing.Point(134, 244);
        button_Start_Game.Name = "button_Start_Game";
        button_Start_Game.Size = new System.Drawing.Size(537, 86);
        button_Start_Game.TabIndex = 4;
        button_Start_Game.Text = "Начать игру";
        button_Start_Game.UseVisualStyleBackColor = false;
        button_Start_Game.Click += button_Start_Game_Click;
        button_Start_Game.Paint += button_Paint;
        // 
        // button_About
        // 
        button_About.BackColor = System.Drawing.Color.Navy;
        button_About.Cursor = System.Windows.Forms.Cursors.Hand;
        button_About.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        button_About.Font = new System.Drawing.Font("Comic Sans MS", 25.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)));
        button_About.ForeColor = System.Drawing.Color.Goldenrod;
        button_About.Location = new System.Drawing.Point(134, 357);
        button_About.Name = "button_About";
        button_About.Size = new System.Drawing.Size(537, 70);
        button_About.TabIndex = 5;
        button_About.Text = "О приложении";
        button_About.UseVisualStyleBackColor = false;
        button_About.Click += button_About_Click;
        button_About.Paint += button_Paint;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackgroundImage = ((System.Drawing.Image)resources.GetObject("$this.BackgroundImage"));
        BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
        ClientSize = new System.Drawing.Size(841, 472);
        Controls.Add(button_About);
        Controls.Add(button_Start_Game);
        Controls.Add(label_Name);
        Text = "Игра \"Кто хочет стать миллионером\"";
        Load += MainForm_Load;
        Resize += MainForm_Resize;
        ResumeLayout(false);
    }

    private System.Windows.Forms.Button button_About;

    private System.Windows.Forms.Button button_Start_Game;

    private System.Windows.Forms.Label label_Name;

    #endregion
}