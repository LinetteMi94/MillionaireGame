using System.ComponentModel;

namespace MillionaireGame.Forms;

partial class AboutForm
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutForm));
        label_Title = new System.Windows.Forms.Label();
        label_Game_Name = new System.Windows.Forms.Label();
        label_Description = new System.Windows.Forms.Label();
        label_Version = new System.Windows.Forms.Label();
        label_Developer = new System.Windows.Forms.Label();
        SuspendLayout();
        // 
        // label_Title
        // 
        label_Title.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Title.ForeColor = System.Drawing.SystemColors.ControlLightLight;
        label_Title.Location = new System.Drawing.Point(281, 24);
        label_Title.Name = "label_Title";
        label_Title.Size = new System.Drawing.Size(483, 34);
        label_Title.TabIndex = 0;
        label_Title.Text = "КТО ХОЧЕТ СТАТЬ МИЛЛИОНЕРОМ?";
        // 
        // label_Game_Name
        // 
        label_Game_Name.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Game_Name.ForeColor = System.Drawing.SystemColors.ControlLightLight;
        label_Game_Name.Location = new System.Drawing.Point(281, 58);
        label_Game_Name.Name = "label_Game_Name";
        label_Game_Name.Size = new System.Drawing.Size(483, 34);
        label_Game_Name.TabIndex = 1;
        label_Game_Name.Text = "MillionaireGame";
        // 
        // label_Description
        // 
        label_Description.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Description.ForeColor = System.Drawing.SystemColors.ControlLightLight;
        label_Description.Location = new System.Drawing.Point(281, 92);
        label_Description.Name = "label_Description";
        label_Description.Size = new System.Drawing.Size(483, 263);
        label_Description.TabIndex = 2;
        label_Description.Text = resources.GetString("label_Description.Text");
        // 
        // label_Version
        // 
        label_Version.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Version.ForeColor = System.Drawing.SystemColors.ControlLightLight;
        label_Version.Location = new System.Drawing.Point(281, 415);
        label_Version.Name = "label_Version";
        label_Version.Size = new System.Drawing.Size(483, 34);
        label_Version.TabIndex = 3;
        label_Version.Text = "Версия: 1.0";
        // 
        // label_Developer
        // 
        label_Developer.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label_Developer.ForeColor = System.Drawing.SystemColors.ControlLightLight;
        label_Developer.Location = new System.Drawing.Point(281, 469);
        label_Developer.Name = "label_Developer";
        label_Developer.Size = new System.Drawing.Size(483, 34);
        label_Developer.TabIndex = 4;
        label_Developer.Text = "Разработчик: LinetteMi\r\n";
        // 
        // AboutForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackgroundImage = ((System.Drawing.Image)resources.GetObject("$this.BackgroundImage"));
        ClientSize = new System.Drawing.Size(801, 512);
        Controls.Add(label_Developer);
        Controls.Add(label_Version);
        Controls.Add(label_Description);
        Controls.Add(label_Game_Name);
        Controls.Add(label_Title);
        Text = "О приложении";
        Load += AboutForm_Load;
        Resize += AboutForm_Resize;
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label label_Version;
    private System.Windows.Forms.Label label_Developer;

    private System.Windows.Forms.Label label_Game_Name;

    private System.Windows.Forms.Label label_Description;

    private System.Windows.Forms.Label label_Title;

    #endregion
}