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
        SuspendLayout();
        // 
        // label_Question
        // 
        label_Question.BackColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)0)), ((int)((byte)64)));
        label_Question.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
        label_Question.Font = new System.Drawing.Font("Segoe Script", 22.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Question.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        label_Question.Location = new System.Drawing.Point(45, 122);
        label_Question.Name = "label_Question";
        label_Question.Size = new System.Drawing.Size(666, 161);
        label_Question.TabIndex = 0;
        label_Question.Text = "вопрос";
        label_Question.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // button_Answer_A
        // 
        button_Answer_A.BackColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)0)), ((int)((byte)64)));
        button_Answer_A.Font = new System.Drawing.Font("Segoe Script", 12F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)0));
        button_Answer_A.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        button_Answer_A.Location = new System.Drawing.Point(45, 286);
        button_Answer_A.Name = "button_Answer_A";
        button_Answer_A.Size = new System.Drawing.Size(313, 74);
        button_Answer_A.TabIndex = 1;
        button_Answer_A.Text = "button1";
        button_Answer_A.UseVisualStyleBackColor = false;
        button_Answer_A.Click += button_Answer_A_Click;
        // 
        // button_Answer_B
        // 
        button_Answer_B.BackColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)0)), ((int)((byte)64)));
        button_Answer_B.Font = new System.Drawing.Font("Segoe Script", 12F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)161));
        button_Answer_B.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        button_Answer_B.Location = new System.Drawing.Point(398, 286);
        button_Answer_B.Name = "button_Answer_B";
        button_Answer_B.Size = new System.Drawing.Size(313, 74);
        button_Answer_B.TabIndex = 2;
        button_Answer_B.Text = "button2";
        button_Answer_B.UseVisualStyleBackColor = false;
        button_Answer_B.Click += button_Answer_B_Click;
        // 
        // button_Answer_C
        // 
        button_Answer_C.BackColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)0)), ((int)((byte)64)));
        button_Answer_C.Font = new System.Drawing.Font("Segoe Script", 12F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)162));
        button_Answer_C.ForeColor = System.Drawing.SystemColors.ControlLightLight;
        button_Answer_C.Location = new System.Drawing.Point(45, 366);
        button_Answer_C.Name = "button_Answer_C";
        button_Answer_C.Size = new System.Drawing.Size(313, 74);
        button_Answer_C.TabIndex = 3;
        button_Answer_C.Text = "button3";
        button_Answer_C.UseVisualStyleBackColor = false;
        button_Answer_C.Click += button_Answer_C_Click;
        // 
        // button_Answer_D
        // 
        button_Answer_D.BackColor = System.Drawing.Color.FromArgb(((int)((byte)0)), ((int)((byte)0)), ((int)((byte)64)));
        button_Answer_D.Font = new System.Drawing.Font("Segoe Script", 12F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)186));
        button_Answer_D.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        button_Answer_D.Location = new System.Drawing.Point(398, 366);
        button_Answer_D.Name = "button_Answer_D";
        button_Answer_D.Size = new System.Drawing.Size(313, 74);
        button_Answer_D.TabIndex = 4;
        button_Answer_D.Text = "button4";
        button_Answer_D.UseVisualStyleBackColor = false;
        button_Answer_D.Click += button_Answer_D_Click;
        // 
        // GameForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackgroundImage = ((System.Drawing.Image)resources.GetObject("$this.BackgroundImage"));
        BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
        ClientSize = new System.Drawing.Size(739, 487);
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

    private System.Windows.Forms.Label label_Question;
    private System.Windows.Forms.Button button_Answer_A;
    private System.Windows.Forms.Button button_Answer_B;
    private System.Windows.Forms.Button button_Answer_C;
    private System.Windows.Forms.Button button_Answer_D;

    #endregion
}