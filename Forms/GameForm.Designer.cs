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
        label_Winnings.Location = new System.Drawing.Point(175, 91);
        label_Winnings.Name = "label_Winnings";
        label_Winnings.Size = new System.Drawing.Size(666, 161);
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
        button_FiftyFifty.Location = new System.Drawing.Point(821, 80);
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
        button_Audience.Location = new System.Drawing.Point(919, 27);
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
        button_CallFriend.Location = new System.Drawing.Point(1017, 91);
        button_CallFriend.Name = "button_CallFriend";
        button_CallFriend.Size = new System.Drawing.Size(92, 68);
        button_CallFriend.TabIndex = 9;
        button_CallFriend.Text = "Друг";
        button_CallFriend.UseVisualStyleBackColor = false;
        button_CallFriend.Click += button_CallFriend_Click;
        button_CallFriend.Paint += button_Help_Paint;
        // 
        // GameForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackgroundImage = ((System.Drawing.Image)resources.GetObject("$this.BackgroundImage"));
        BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
        ClientSize = new System.Drawing.Size(1151, 751);
        Controls.Add(button_CallFriend);
        Controls.Add(button_Audience);
        Controls.Add(button_FiftyFifty);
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
        ResumeLayout(false);
    }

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