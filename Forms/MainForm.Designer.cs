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
        label_Start_Game = new System.Windows.Forms.Label();
        label_About = new System.Windows.Forms.Label();
        label_Name = new System.Windows.Forms.Label();
        button1 = new System.Windows.Forms.Button();
        SuspendLayout();
        // 
        // label_Start_Game
        // 
        label_Start_Game.BackColor = System.Drawing.Color.Navy;
        label_Start_Game.Cursor = System.Windows.Forms.Cursors.Hand;
        label_Start_Game.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        label_Start_Game.Font = new System.Drawing.Font("Comic Sans MS", 25.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Start_Game.ForeColor = System.Drawing.Color.Goldenrod;
        label_Start_Game.Location = new System.Drawing.Point(134, 268);
        label_Start_Game.Name = "label_Start_Game";
        label_Start_Game.Size = new System.Drawing.Size(537, 82);
        label_Start_Game.TabIndex = 0;
        label_Start_Game.Text = "Начать игру";
        label_Start_Game.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        label_Start_Game.Click += label_Start_Game_Click;
        label_Start_Game.Paint += label_Paint;
        // 
        // label_About
        // 
        label_About.BackColor = System.Drawing.Color.Navy;
        label_About.Cursor = System.Windows.Forms.Cursors.Hand;
        label_About.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        label_About.Font = new System.Drawing.Font("Comic Sans MS", 24F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_About.ForeColor = System.Drawing.Color.Goldenrod;
        label_About.Location = new System.Drawing.Point(134, 369);
        label_About.Name = "label_About";
        label_About.Size = new System.Drawing.Size(537, 67);
        label_About.TabIndex = 2;
        label_About.Text = "О приложении";
        label_About.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        label_About.Click += label_About_Click;
        label_About.Paint += label_Paint;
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
        // button1
        // 
        button1.Location = new System.Drawing.Point(37, 163);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(147, 76);
        button1.TabIndex = 4;
        button1.Text = "button1";
        button1.UseVisualStyleBackColor = true;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackgroundImage = ((System.Drawing.Image)resources.GetObject("$this.BackgroundImage"));
        ClientSize = new System.Drawing.Size(841, 472);
        Controls.Add(button1);
        Controls.Add(label_Name);
        Controls.Add(label_About);
        Controls.Add(label_Start_Game);
        Text = "Игра \"Кто хочет стать миллионером\"";
        Load += MainForm_Load;
        Resize += MainForm_Resize;
        ResumeLayout(false);
    }

    private System.Windows.Forms.Button button1;

    private System.Windows.Forms.Label label_Name;

    private System.Windows.Forms.Label label_About;

    private System.Windows.Forms.Label label_Start_Game;

    #endregion
}