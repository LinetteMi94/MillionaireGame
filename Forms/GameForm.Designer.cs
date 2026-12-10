using System.ComponentModel;

namespace MillionaireGame.Forms;

partial class GameForm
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GameForm));
        label_Question = new System.Windows.Forms.Label();
        button_Answer_A = new System.Windows.Forms.Button();
        button_Answer_B = new System.Windows.Forms.Button();
        button_Answer_C = new System.Windows.Forms.Button();
        button_Answer_D = new System.Windows.Forms.Button();
        button_Take_Money = new System.Windows.Forms.Button();
        label_Winnings = new System.Windows.Forms.Label();
        button_FiftyFifty = new System.Windows.Forms.Button();
        button_Audience = new System.Windows.Forms.Button();
        button_CallFriend = new System.Windows.Forms.Button();
        panel_Prizes = new System.Windows.Forms.Panel();
        label_Prize_Level15 = new System.Windows.Forms.Label();
        label_Prize_Level14 = new System.Windows.Forms.Label();
        label_Prize_Level13 = new System.Windows.Forms.Label();
        label_Prize_Level12 = new System.Windows.Forms.Label();
        label_Prize_Level11 = new System.Windows.Forms.Label();
        label_Prize_Level10 = new System.Windows.Forms.Label();
        label_Prize_Level9 = new System.Windows.Forms.Label();
        label_Prize_Level8 = new System.Windows.Forms.Label();
        label_Prize_Level7 = new System.Windows.Forms.Label();
        label_Prize_Level6 = new System.Windows.Forms.Label();
        label_Prize_Level5 = new System.Windows.Forms.Label();
        label_Prize_Level4 = new System.Windows.Forms.Label();
        label_Prize_Level3 = new System.Windows.Forms.Label();
        label_Prize_Level2 = new System.Windows.Forms.Label();
        label_Prize_Level1 = new System.Windows.Forms.Label();
        panel_Prizes.SuspendLayout();
        SuspendLayout();
        // 
        // label_Question
        // 
        label_Question.BackColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)0)), ((int)((byte)64)));
        label_Question.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
        label_Question.Font = new System.Drawing.Font("Segoe Script", 22.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Question.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        label_Question.Location = new System.Drawing.Point(45, 320);
        label_Question.Name = "label_Question";
        label_Question.Size = new System.Drawing.Size(743, 177);
        label_Question.TabIndex = 0;
        label_Question.Text = "вопрос";
        label_Question.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // button_Answer_A
        // 
        button_Answer_A.BackColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)0)), ((int)((byte)64)));
        button_Answer_A.Cursor = System.Windows.Forms.Cursors.Hand;
        button_Answer_A.Font = new System.Drawing.Font("Segoe Script", 12F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)0));
        button_Answer_A.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        button_Answer_A.Location = new System.Drawing.Point(45, 525);
        button_Answer_A.Name = "button_Answer_A";
        button_Answer_A.Size = new System.Drawing.Size(347, 98);
        button_Answer_A.TabIndex = 1;
        button_Answer_A.Text = "button1";
        button_Answer_A.UseVisualStyleBackColor = false;
        button_Answer_A.Click += button_Answer_A_Click;
        // 
        // button_Answer_B
        // 
        button_Answer_B.BackColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)0)), ((int)((byte)64)));
        button_Answer_B.Cursor = System.Windows.Forms.Cursors.Hand;
        button_Answer_B.Font = new System.Drawing.Font("Segoe Script", 12F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)161));
        button_Answer_B.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        button_Answer_B.Location = new System.Drawing.Point(441, 525);
        button_Answer_B.Name = "button_Answer_B";
        button_Answer_B.Size = new System.Drawing.Size(347, 98);
        button_Answer_B.TabIndex = 2;
        button_Answer_B.Text = "button2";
        button_Answer_B.UseVisualStyleBackColor = false;
        button_Answer_B.Click += button_Answer_B_Click;
        // 
        // button_Answer_C
        // 
        button_Answer_C.BackColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)0)), ((int)((byte)64)));
        button_Answer_C.Cursor = System.Windows.Forms.Cursors.Hand;
        button_Answer_C.Font = new System.Drawing.Font("Segoe Script", 12F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)162));
        button_Answer_C.ForeColor = System.Drawing.SystemColors.ControlLightLight;
        button_Answer_C.Location = new System.Drawing.Point(45, 641);
        button_Answer_C.Name = "button_Answer_C";
        button_Answer_C.Size = new System.Drawing.Size(347, 98);
        button_Answer_C.TabIndex = 3;
        button_Answer_C.Text = "button3";
        button_Answer_C.UseVisualStyleBackColor = false;
        button_Answer_C.Click += button_Answer_C_Click;
        // 
        // button_Answer_D
        // 
        button_Answer_D.BackColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)0)), ((int)((byte)64)));
        button_Answer_D.Cursor = System.Windows.Forms.Cursors.Hand;
        button_Answer_D.Font = new System.Drawing.Font("Segoe Script", 12F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)186));
        button_Answer_D.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        button_Answer_D.Location = new System.Drawing.Point(441, 641);
        button_Answer_D.Name = "button_Answer_D";
        button_Answer_D.Size = new System.Drawing.Size(347, 98);
        button_Answer_D.TabIndex = 4;
        button_Answer_D.Text = "button4";
        button_Answer_D.UseVisualStyleBackColor = false;
        button_Answer_D.Click += button_Answer_D_Click;
        // 
        // button_Take_Money
        // 
        button_Take_Money.BackColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)64)), ((int)((byte)0)));
        button_Take_Money.Cursor = System.Windows.Forms.Cursors.Hand;
        button_Take_Money.Font = new System.Drawing.Font("Segoe Script", 12F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)0));
        button_Take_Money.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        button_Take_Money.Location = new System.Drawing.Point(809, 651);
        button_Take_Money.Name = "button_Take_Money";
        button_Take_Money.Size = new System.Drawing.Size(300, 88);
        button_Take_Money.TabIndex = 5;
        button_Take_Money.Text = "Забрать деньги";
        button_Take_Money.UseVisualStyleBackColor = false;
        button_Take_Money.Visible = false;
        button_Take_Money.Click += button_Take_Money_Click;
        // 
        // label_Winnings
        // 
        label_Winnings.BackColor = System.Drawing.Color.DarkGreen;
        label_Winnings.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
        label_Winnings.Font = new System.Drawing.Font("Segoe Script", 22.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Winnings.ForeColor = System.Drawing.Color.Goldenrod;
        label_Winnings.Location = new System.Drawing.Point(45, 56);
        label_Winnings.Name = "label_Winnings";
        label_Winnings.Size = new System.Drawing.Size(743, 295);
        label_Winnings.TabIndex = 6;
        label_Winnings.Text = "поздравления";
        label_Winnings.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // button_FiftyFifty
        // 
        button_FiftyFifty.BackColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)0)), ((int)((byte)64)));
        button_FiftyFifty.Cursor = System.Windows.Forms.Cursors.Hand;
        button_FiftyFifty.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
        button_FiftyFifty.Font = new System.Drawing.Font("Segoe Script", 10.8F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)204));
        button_FiftyFifty.ForeColor = System.Drawing.Color.Cyan;
        button_FiftyFifty.Location = new System.Drawing.Point(15, 11);
        button_FiftyFifty.Name = "button_FiftyFifty";
        button_FiftyFifty.Size = new System.Drawing.Size(92, 68);
        button_FiftyFifty.TabIndex = 7;
        button_FiftyFifty.Text = "50/50";
        button_FiftyFifty.UseVisualStyleBackColor = false;
        button_FiftyFifty.Click += button_FiftyFifty_Click;
        button_FiftyFifty.Paint += button_Help_Paint;
        // 
        // button_Audience
        // 
        button_Audience.BackColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)0)), ((int)((byte)64)));
        button_Audience.Cursor = System.Windows.Forms.Cursors.Hand;
        button_Audience.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
        button_Audience.Font = new System.Drawing.Font("Segoe Script", 10.8F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)204));
        button_Audience.ForeColor = System.Drawing.Color.Cyan;
        button_Audience.Location = new System.Drawing.Point(126, 11);
        button_Audience.Name = "button_Audience";
        button_Audience.Size = new System.Drawing.Size(92, 68);
        button_Audience.TabIndex = 8;
        button_Audience.Text = "Зал";
        button_Audience.UseVisualStyleBackColor = false;
        button_Audience.Click += button_Audience_Click;
        button_Audience.Paint += button_Help_Paint;
        // 
        // button_CallFriend
        // 
        button_CallFriend.BackColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)0)), ((int)((byte)64)));
        button_CallFriend.Cursor = System.Windows.Forms.Cursors.Hand;
        button_CallFriend.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
        button_CallFriend.Font = new System.Drawing.Font("Segoe Script", 10.8F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)204));
        button_CallFriend.ForeColor = System.Drawing.Color.Cyan;
        button_CallFriend.Location = new System.Drawing.Point(233, 11);
        button_CallFriend.Name = "button_CallFriend";
        button_CallFriend.Size = new System.Drawing.Size(92, 68);
        button_CallFriend.TabIndex = 9;
        button_CallFriend.Text = "Друг";
        button_CallFriend.UseVisualStyleBackColor = false;
        button_CallFriend.Click += button_CallFriend_Click;
        button_CallFriend.Paint += button_Help_Paint;
        // 
        // panel_Prizes
        // 
        panel_Prizes.BackColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)0)), ((int)((byte)64)));
        panel_Prizes.Controls.Add(label_Prize_Level15);
        panel_Prizes.Controls.Add(label_Prize_Level14);
        panel_Prizes.Controls.Add(label_Prize_Level13);
        panel_Prizes.Controls.Add(label_Prize_Level12);
        panel_Prizes.Controls.Add(label_Prize_Level11);
        panel_Prizes.Controls.Add(label_Prize_Level10);
        panel_Prizes.Controls.Add(label_Prize_Level9);
        panel_Prizes.Controls.Add(label_Prize_Level8);
        panel_Prizes.Controls.Add(label_Prize_Level7);
        panel_Prizes.Controls.Add(label_Prize_Level6);
        panel_Prizes.Controls.Add(label_Prize_Level5);
        panel_Prizes.Controls.Add(label_Prize_Level4);
        panel_Prizes.Controls.Add(label_Prize_Level3);
        panel_Prizes.Controls.Add(label_Prize_Level2);
        panel_Prizes.Controls.Add(label_Prize_Level1);
        panel_Prizes.Controls.Add(button_CallFriend);
        panel_Prizes.Controls.Add(button_Audience);
        panel_Prizes.Controls.Add(button_FiftyFifty);
        panel_Prizes.Location = new System.Drawing.Point(797, 7);
        panel_Prizes.Name = "panel_Prizes";
        panel_Prizes.Size = new System.Drawing.Size(342, 634);
        panel_Prizes.TabIndex = 10;
        panel_Prizes.Paint += panel_Prizes_Paint;
        // 
        // label_Prize_Level15
        // 
        label_Prize_Level15.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Prize_Level15.ForeColor = System.Drawing.Color.Goldenrod;
        label_Prize_Level15.Location = new System.Drawing.Point(10, 82);
        label_Prize_Level15.Name = "label_Prize_Level15";
        label_Prize_Level15.Size = new System.Drawing.Size(297, 26);
        label_Prize_Level15.TabIndex = 24;
        label_Prize_Level15.Text = "15.  3 000 000 $";
        // 
        // label_Prize_Level14
        // 
        label_Prize_Level14.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Prize_Level14.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        label_Prize_Level14.Location = new System.Drawing.Point(10, 120);
        label_Prize_Level14.Name = "label_Prize_Level14";
        label_Prize_Level14.Size = new System.Drawing.Size(297, 26);
        label_Prize_Level14.TabIndex = 23;
        label_Prize_Level14.Text = "14.  1 500 000 $";
        // 
        // label_Prize_Level13
        // 
        label_Prize_Level13.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Prize_Level13.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        label_Prize_Level13.Location = new System.Drawing.Point(10, 155);
        label_Prize_Level13.Name = "label_Prize_Level13";
        label_Prize_Level13.Size = new System.Drawing.Size(297, 26);
        label_Prize_Level13.TabIndex = 22;
        label_Prize_Level13.Text = "13.  800 000 $";
        // 
        // label_Prize_Level12
        // 
        label_Prize_Level12.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Prize_Level12.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        label_Prize_Level12.Location = new System.Drawing.Point(10, 191);
        label_Prize_Level12.Name = "label_Prize_Level12";
        label_Prize_Level12.Size = new System.Drawing.Size(297, 26);
        label_Prize_Level12.TabIndex = 21;
        label_Prize_Level12.Text = "12.  400 000 $";
        // 
        // label_Prize_Level11
        // 
        label_Prize_Level11.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Prize_Level11.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        label_Prize_Level11.Location = new System.Drawing.Point(10, 228);
        label_Prize_Level11.Name = "label_Prize_Level11";
        label_Prize_Level11.Size = new System.Drawing.Size(297, 26);
        label_Prize_Level11.TabIndex = 20;
        label_Prize_Level11.Text = "11.  200 000 $";
        // 
        // label_Prize_Level10
        // 
        label_Prize_Level10.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Prize_Level10.ForeColor = System.Drawing.Color.Goldenrod;
        label_Prize_Level10.Location = new System.Drawing.Point(10, 263);
        label_Prize_Level10.Name = "label_Prize_Level10";
        label_Prize_Level10.Size = new System.Drawing.Size(297, 26);
        label_Prize_Level10.TabIndex = 19;
        label_Prize_Level10.Text = "10.  100 000 $";
        // 
        // label_Prize_Level9
        // 
        label_Prize_Level9.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Prize_Level9.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        label_Prize_Level9.Location = new System.Drawing.Point(15, 299);
        label_Prize_Level9.Name = "label_Prize_Level9";
        label_Prize_Level9.Size = new System.Drawing.Size(297, 26);
        label_Prize_Level9.TabIndex = 18;
        label_Prize_Level9.Text = "9.   80 000 $";
        // 
        // label_Prize_Level8
        // 
        label_Prize_Level8.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Prize_Level8.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        label_Prize_Level8.Location = new System.Drawing.Point(15, 334);
        label_Prize_Level8.Name = "label_Prize_Level8";
        label_Prize_Level8.Size = new System.Drawing.Size(297, 26);
        label_Prize_Level8.TabIndex = 17;
        label_Prize_Level8.Text = "8.   60 000 $";
        // 
        // label_Prize_Level7
        // 
        label_Prize_Level7.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Prize_Level7.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        label_Prize_Level7.Location = new System.Drawing.Point(15, 371);
        label_Prize_Level7.Name = "label_Prize_Level7";
        label_Prize_Level7.Size = new System.Drawing.Size(297, 26);
        label_Prize_Level7.TabIndex = 16;
        label_Prize_Level7.Text = "7.   40 000 $";
        // 
        // label_Prize_Level6
        // 
        label_Prize_Level6.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Prize_Level6.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        label_Prize_Level6.Location = new System.Drawing.Point(15, 408);
        label_Prize_Level6.Name = "label_Prize_Level6";
        label_Prize_Level6.Size = new System.Drawing.Size(297, 26);
        label_Prize_Level6.TabIndex = 15;
        label_Prize_Level6.Text = "6.   30 000 $";
        // 
        // label_Prize_Level5
        // 
        label_Prize_Level5.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Prize_Level5.ForeColor = System.Drawing.Color.Goldenrod;
        label_Prize_Level5.Location = new System.Drawing.Point(15, 445);
        label_Prize_Level5.Name = "label_Prize_Level5";
        label_Prize_Level5.Size = new System.Drawing.Size(297, 26);
        label_Prize_Level5.TabIndex = 14;
        label_Prize_Level5.Text = "5.   15 000 $";
        // 
        // label_Prize_Level4
        // 
        label_Prize_Level4.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Prize_Level4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        label_Prize_Level4.Location = new System.Drawing.Point(14, 480);
        label_Prize_Level4.Name = "label_Prize_Level4";
        label_Prize_Level4.Size = new System.Drawing.Size(297, 26);
        label_Prize_Level4.TabIndex = 13;
        label_Prize_Level4.Text = "4.   10 000 $";
        // 
        // label_Prize_Level3
        // 
        label_Prize_Level3.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Prize_Level3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        label_Prize_Level3.Location = new System.Drawing.Point(15, 516);
        label_Prize_Level3.Name = "label_Prize_Level3";
        label_Prize_Level3.Size = new System.Drawing.Size(297, 26);
        label_Prize_Level3.TabIndex = 12;
        label_Prize_Level3.Text = "3.   5 000 $";
        // 
        // label_Prize_Level2
        // 
        label_Prize_Level2.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Prize_Level2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        label_Prize_Level2.Location = new System.Drawing.Point(15, 552);
        label_Prize_Level2.Name = "label_Prize_Level2";
        label_Prize_Level2.Size = new System.Drawing.Size(297, 26);
        label_Prize_Level2.TabIndex = 11;
        label_Prize_Level2.Text = "2.   3 000 $";
        // 
        // label_Prize_Level1
        // 
        label_Prize_Level1.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Prize_Level1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        label_Prize_Level1.Location = new System.Drawing.Point(15, 588);
        label_Prize_Level1.Name = "label_Prize_Level1";
        label_Prize_Level1.Size = new System.Drawing.Size(297, 26);
        label_Prize_Level1.TabIndex = 10;
        label_Prize_Level1.Text = "1.   1 000 $";
        // 
        // GameForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackgroundImage = ((System.Drawing.Image)resources.GetObject("$this.BackgroundImage"));
        BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
        ClientSize = new System.Drawing.Size(1151, 751);
        Controls.Add(panel_Prizes);
        Controls.Add(label_Winnings);
        Controls.Add(button_Take_Money);
        Controls.Add(button_Answer_D);
        Controls.Add(button_Answer_C);
        Controls.Add(button_Answer_B);
        Controls.Add(button_Answer_A);
        Controls.Add(label_Question);
        Text = "Игра \"Кто хочет стать миллионером\"";
        Load += GameForm_Load;
        Resize += GameForm_Resize;
        panel_Prizes.ResumeLayout(false);
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label label_Prize_Level2;
    private System.Windows.Forms.Label label_Prize_Level3;
    private System.Windows.Forms.Label label_Prize_Level4;
    private System.Windows.Forms.Label label_Prize_Level5;
    private System.Windows.Forms.Label label_Prize_Level6;
    private System.Windows.Forms.Label label_Prize_Level7;
    private System.Windows.Forms.Label label_Prize_Level8;
    private System.Windows.Forms.Label label_Prize_Level9;
    private System.Windows.Forms.Label label_Prize_Level10;
    private System.Windows.Forms.Label label_Prize_Level11;
    private System.Windows.Forms.Label label_Prize_Level12;
    private System.Windows.Forms.Label label_Prize_Level13;
    private System.Windows.Forms.Label label_Prize_Level14;
    private System.Windows.Forms.Label label_Prize_Level15;

    private System.Windows.Forms.Label label_Prize_Level1;

    private System.Windows.Forms.Panel panel_Prizes;

    private System.Windows.Forms.Button button_Audience;
    private System.Windows.Forms.Button button_CallFriend;

    private System.Windows.Forms.Button button_FiftyFifty;

    private System.Windows.Forms.Label label_Winnings;

    private System.Windows.Forms.Button button_Take_Money;

    private System.Windows.Forms.Label label_Question;
    private System.Windows.Forms.Button button_Answer_A;
    private System.Windows.Forms.Button button_Answer_B;
    private System.Windows.Forms.Button button_Answer_C;
    private System.Windows.Forms.Button button_Answer_D;

    #endregion
}