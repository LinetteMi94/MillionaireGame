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
        button_Normal_Mode = new System.Windows.Forms.Button();
        button_Kids_Mode = new System.Windows.Forms.Button();
        button_Grade0 = new System.Windows.Forms.Button();
        button_Grade1 = new System.Windows.Forms.Button();
        button_Grade2 = new System.Windows.Forms.Button();
        button_Grade3 = new System.Windows.Forms.Button();
        button_Grade4 = new System.Windows.Forms.Button();
        button_Grade8 = new System.Windows.Forms.Button();
        button_Grade5 = new System.Windows.Forms.Button();
        button_Grade6 = new System.Windows.Forms.Button();
        button_Grade7 = new System.Windows.Forms.Button();
        button_Grade9 = new System.Windows.Forms.Button();
        button_Grade10 = new System.Windows.Forms.Button();
        button_Grade11 = new System.Windows.Forms.Button();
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
        button_Start_Game.Paint += big_Button_Paint;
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
        button_About.Paint += big_Button_Paint;
        // 
        // button_Normal_Mode
        // 
        button_Normal_Mode.BackColor = System.Drawing.Color.Navy;
        button_Normal_Mode.Cursor = System.Windows.Forms.Cursors.Hand;
        button_Normal_Mode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        button_Normal_Mode.Font = new System.Drawing.Font("Comic Sans MS", 25.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)));
        button_Normal_Mode.ForeColor = System.Drawing.Color.Goldenrod;
        button_Normal_Mode.Location = new System.Drawing.Point(134, 244);
        button_Normal_Mode.Name = "button_Normal_Mode";
        button_Normal_Mode.Size = new System.Drawing.Size(537, 86);
        button_Normal_Mode.TabIndex = 6;
        button_Normal_Mode.Text = "Обычная игра";
        button_Normal_Mode.UseVisualStyleBackColor = false;
        button_Normal_Mode.Visible = false;
        button_Normal_Mode.Click += button_Normal_Mode_Click;
        button_Normal_Mode.Paint += big_Button_Paint;
        // 
        // button_Kids_Mode
        // 
        button_Kids_Mode.BackColor = System.Drawing.Color.Navy;
        button_Kids_Mode.Cursor = System.Windows.Forms.Cursors.Hand;
        button_Kids_Mode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        button_Kids_Mode.Font = new System.Drawing.Font("Comic Sans MS", 25.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)));
        button_Kids_Mode.ForeColor = System.Drawing.Color.Goldenrod;
        button_Kids_Mode.Location = new System.Drawing.Point(134, 349);
        button_Kids_Mode.Name = "button_Kids_Mode";
        button_Kids_Mode.Size = new System.Drawing.Size(537, 86);
        button_Kids_Mode.TabIndex = 7;
        button_Kids_Mode.Text = "Детская игра";
        button_Kids_Mode.UseVisualStyleBackColor = false;
        button_Kids_Mode.Visible = false;
        button_Kids_Mode.Click += button_Kids_Mode_Click;
        button_Kids_Mode.Paint += big_Button_Paint;
        // 
        // button_Grade0
        // 
        button_Grade0.BackColor = System.Drawing.Color.Navy;
        button_Grade0.Cursor = System.Windows.Forms.Cursors.Hand;
        button_Grade0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        button_Grade0.Font = new System.Drawing.Font("Comic Sans MS", 25.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)));
        button_Grade0.ForeColor = System.Drawing.Color.Goldenrod;
        button_Grade0.Location = new System.Drawing.Point(46, 167);
        button_Grade0.Name = "button_Grade0";
        button_Grade0.Size = new System.Drawing.Size(130, 87);
        button_Grade0.TabIndex = 8;
        button_Grade0.Text = "Сад";
        button_Grade0.UseVisualStyleBackColor = false;
        button_Grade0.Visible = false;
        button_Grade0.Click += button_Grade0_Click;
        button_Grade0.Paint += small_Button_Paint;
        // 
        // button_Grade1
        // 
        button_Grade1.BackColor = System.Drawing.Color.Navy;
        button_Grade1.Cursor = System.Windows.Forms.Cursors.Hand;
        button_Grade1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        button_Grade1.Font = new System.Drawing.Font("Comic Sans MS", 25.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)));
        button_Grade1.ForeColor = System.Drawing.Color.Goldenrod;
        button_Grade1.Location = new System.Drawing.Point(262, 167);
        button_Grade1.Name = "button_Grade1";
        button_Grade1.Size = new System.Drawing.Size(130, 87);
        button_Grade1.TabIndex = 9;
        button_Grade1.Text = "1";
        button_Grade1.UseVisualStyleBackColor = false;
        button_Grade1.Visible = false;
        button_Grade1.Click += button_Grade1_Click;
        button_Grade1.Paint += small_Button_Paint;
        // 
        // button_Grade2
        // 
        button_Grade2.BackColor = System.Drawing.Color.Navy;
        button_Grade2.Cursor = System.Windows.Forms.Cursors.Hand;
        button_Grade2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        button_Grade2.Font = new System.Drawing.Font("Comic Sans MS", 25.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)));
        button_Grade2.ForeColor = System.Drawing.Color.Goldenrod;
        button_Grade2.Location = new System.Drawing.Point(460, 167);
        button_Grade2.Name = "button_Grade2";
        button_Grade2.Size = new System.Drawing.Size(130, 87);
        button_Grade2.TabIndex = 10;
        button_Grade2.Text = "2";
        button_Grade2.UseVisualStyleBackColor = false;
        button_Grade2.Visible = false;
        button_Grade2.Click += button_Grade2_Click;
        button_Grade2.Paint += small_Button_Paint;
        // 
        // button_Grade3
        // 
        button_Grade3.BackColor = System.Drawing.Color.Navy;
        button_Grade3.Cursor = System.Windows.Forms.Cursors.Hand;
        button_Grade3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        button_Grade3.Font = new System.Drawing.Font("Comic Sans MS", 25.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)));
        button_Grade3.ForeColor = System.Drawing.Color.Goldenrod;
        button_Grade3.Location = new System.Drawing.Point(665, 167);
        button_Grade3.Name = "button_Grade3";
        button_Grade3.Size = new System.Drawing.Size(130, 87);
        button_Grade3.TabIndex = 11;
        button_Grade3.Text = "3";
        button_Grade3.UseVisualStyleBackColor = false;
        button_Grade3.Visible = false;
        button_Grade3.Click += button_Grade3_Click;
        button_Grade3.Paint += small_Button_Paint;
        // 
        // button_Grade4
        // 
        button_Grade4.BackColor = System.Drawing.Color.Navy;
        button_Grade4.Cursor = System.Windows.Forms.Cursors.Hand;
        button_Grade4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        button_Grade4.Font = new System.Drawing.Font("Comic Sans MS", 25.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)));
        button_Grade4.ForeColor = System.Drawing.Color.Goldenrod;
        button_Grade4.Location = new System.Drawing.Point(46, 276);
        button_Grade4.Name = "button_Grade4";
        button_Grade4.Size = new System.Drawing.Size(130, 87);
        button_Grade4.TabIndex = 12;
        button_Grade4.Text = "4";
        button_Grade4.UseVisualStyleBackColor = false;
        button_Grade4.Visible = false;
        button_Grade4.Click += button_Grade4_Click;
        button_Grade4.Paint += small_Button_Paint;
        // 
        // button_Grade8
        // 
        button_Grade8.BackColor = System.Drawing.Color.Navy;
        button_Grade8.Cursor = System.Windows.Forms.Cursors.Hand;
        button_Grade8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        button_Grade8.Font = new System.Drawing.Font("Comic Sans MS", 25.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)));
        button_Grade8.ForeColor = System.Drawing.Color.Goldenrod;
        button_Grade8.Location = new System.Drawing.Point(46, 383);
        button_Grade8.Name = "button_Grade8";
        button_Grade8.Size = new System.Drawing.Size(130, 87);
        button_Grade8.TabIndex = 13;
        button_Grade8.Text = "8";
        button_Grade8.UseVisualStyleBackColor = false;
        button_Grade8.Visible = false;
        button_Grade8.Click += button_Grade8_Click;
        button_Grade8.Paint += small_Button_Paint;
        // 
        // button_Grade5
        // 
        button_Grade5.BackColor = System.Drawing.Color.Navy;
        button_Grade5.Cursor = System.Windows.Forms.Cursors.Hand;
        button_Grade5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        button_Grade5.Font = new System.Drawing.Font("Comic Sans MS", 25.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)));
        button_Grade5.ForeColor = System.Drawing.Color.Goldenrod;
        button_Grade5.Location = new System.Drawing.Point(262, 276);
        button_Grade5.Name = "button_Grade5";
        button_Grade5.Size = new System.Drawing.Size(130, 87);
        button_Grade5.TabIndex = 14;
        button_Grade5.Text = "5";
        button_Grade5.UseVisualStyleBackColor = false;
        button_Grade5.Visible = false;
        button_Grade5.Click += button_Grade5_Click;
        button_Grade5.Paint += small_Button_Paint;
        // 
        // button_Grade6
        // 
        button_Grade6.BackColor = System.Drawing.Color.Navy;
        button_Grade6.Cursor = System.Windows.Forms.Cursors.Hand;
        button_Grade6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        button_Grade6.Font = new System.Drawing.Font("Comic Sans MS", 25.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)));
        button_Grade6.ForeColor = System.Drawing.Color.Goldenrod;
        button_Grade6.Location = new System.Drawing.Point(460, 276);
        button_Grade6.Name = "button_Grade6";
        button_Grade6.Size = new System.Drawing.Size(130, 87);
        button_Grade6.TabIndex = 15;
        button_Grade6.Text = "6";
        button_Grade6.UseVisualStyleBackColor = false;
        button_Grade6.Visible = false;
        button_Grade6.Click += button_Grade6_Click;
        button_Grade6.Paint += small_Button_Paint;
        // 
        // button_Grade7
        // 
        button_Grade7.BackColor = System.Drawing.Color.Navy;
        button_Grade7.Cursor = System.Windows.Forms.Cursors.Hand;
        button_Grade7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        button_Grade7.Font = new System.Drawing.Font("Comic Sans MS", 25.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)));
        button_Grade7.ForeColor = System.Drawing.Color.Goldenrod;
        button_Grade7.Location = new System.Drawing.Point(665, 276);
        button_Grade7.Name = "button_Grade7";
        button_Grade7.Size = new System.Drawing.Size(130, 87);
        button_Grade7.TabIndex = 16;
        button_Grade7.Text = "7";
        button_Grade7.UseVisualStyleBackColor = false;
        button_Grade7.Visible = false;
        button_Grade7.Click += button_Grade7_Click;
        button_Grade7.Paint += small_Button_Paint;
        // 
        // button_Grade9
        // 
        button_Grade9.BackColor = System.Drawing.Color.Navy;
        button_Grade9.Cursor = System.Windows.Forms.Cursors.Hand;
        button_Grade9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        button_Grade9.Font = new System.Drawing.Font("Comic Sans MS", 25.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)));
        button_Grade9.ForeColor = System.Drawing.Color.Goldenrod;
        button_Grade9.Location = new System.Drawing.Point(262, 383);
        button_Grade9.Name = "button_Grade9";
        button_Grade9.Size = new System.Drawing.Size(130, 87);
        button_Grade9.TabIndex = 17;
        button_Grade9.Text = "9";
        button_Grade9.UseVisualStyleBackColor = false;
        button_Grade9.Visible = false;
        button_Grade9.Click += button_Grade9_Click;
        button_Grade9.Paint += small_Button_Paint;
        // 
        // button_Grade10
        // 
        button_Grade10.BackColor = System.Drawing.Color.Navy;
        button_Grade10.Cursor = System.Windows.Forms.Cursors.Hand;
        button_Grade10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        button_Grade10.Font = new System.Drawing.Font("Comic Sans MS", 25.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)));
        button_Grade10.ForeColor = System.Drawing.Color.Goldenrod;
        button_Grade10.Location = new System.Drawing.Point(460, 383);
        button_Grade10.Name = "button_Grade10";
        button_Grade10.Size = new System.Drawing.Size(130, 87);
        button_Grade10.TabIndex = 18;
        button_Grade10.Text = "10";
        button_Grade10.UseVisualStyleBackColor = false;
        button_Grade10.Visible = false;
        button_Grade10.Click += button_Grade10_Click;
        button_Grade10.Paint += small_Button_Paint;
        // 
        // button_Grade11
        // 
        button_Grade11.BackColor = System.Drawing.Color.Navy;
        button_Grade11.Cursor = System.Windows.Forms.Cursors.Hand;
        button_Grade11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        button_Grade11.Font = new System.Drawing.Font("Comic Sans MS", 25.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)));
        button_Grade11.ForeColor = System.Drawing.Color.Goldenrod;
        button_Grade11.Location = new System.Drawing.Point(665, 383);
        button_Grade11.Name = "button_Grade11";
        button_Grade11.Size = new System.Drawing.Size(130, 87);
        button_Grade11.TabIndex = 19;
        button_Grade11.Text = "11";
        button_Grade11.UseVisualStyleBackColor = false;
        button_Grade11.Visible = false;
        button_Grade11.Click += button_Grade11_Click;
        button_Grade11.Paint += small_Button_Paint;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackgroundImage = ((System.Drawing.Image)resources.GetObject("$this.BackgroundImage"));
        BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
        ClientSize = new System.Drawing.Size(841, 496);
        Controls.Add(button_Grade11);
        Controls.Add(button_Grade10);
        Controls.Add(button_Grade9);
        Controls.Add(button_Grade7);
        Controls.Add(button_Grade6);
        Controls.Add(button_Grade5);
        Controls.Add(button_Grade8);
        Controls.Add(button_Grade4);
        Controls.Add(button_Grade3);
        Controls.Add(button_Grade2);
        Controls.Add(button_Grade1);
        Controls.Add(button_Grade0);
        Controls.Add(button_Kids_Mode);
        Controls.Add(button_Normal_Mode);
        Controls.Add(button_About);
        Controls.Add(button_Start_Game);
        Controls.Add(label_Name);
        Text = "Игра \"Кто хочет стать миллионером\"";
        Load += MainForm_Load;
        Resize += MainForm_Resize;
        ResumeLayout(false);
    }

    private System.Windows.Forms.Button button_Grade0;
    private System.Windows.Forms.Button button_Grade1;
    private System.Windows.Forms.Button button_Grade2;
    private System.Windows.Forms.Button button_Grade3;
    private System.Windows.Forms.Button button_Grade4;
    private System.Windows.Forms.Button button_Grade8;
    private System.Windows.Forms.Button button_Grade5;
    private System.Windows.Forms.Button button_Grade6;
    private System.Windows.Forms.Button button_Grade7;
    private System.Windows.Forms.Button button_Grade9;
    private System.Windows.Forms.Button button_Grade10;
    private System.Windows.Forms.Button button_Grade11;

    private System.Windows.Forms.Button button_Normal_Mode;
    private System.Windows.Forms.Button button_Kids_Mode;

    private System.Windows.Forms.Button button_About;

    private System.Windows.Forms.Button button_Start_Game;

    private System.Windows.Forms.Label label_Name;

    #endregion
}