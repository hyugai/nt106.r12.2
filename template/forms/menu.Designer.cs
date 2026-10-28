namespace template.forms;

partial class Menu
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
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
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        btnBai01 = new Button();
        flpMenu = new FlowLayoutPanel();
        pnlContent = new Panel();
        flpMenu.SuspendLayout();
        SuspendLayout();
        // 
        // flpMenu
        // 
        flpMenu.BorderStyle = BorderStyle.FixedSingle;
        flpMenu.Controls.Add(btnBai01);
        flpMenu.Dock = DockStyle.Left;
        flpMenu.Location = new Point(0, 0);
        flpMenu.Name = "flpMenu";
        flpMenu.Size = new Size(145, 450);
        flpMenu.TabIndex = 6;
        // 
        // pnlContent
        // 
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(145, 0);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(655, 450);
        pnlContent.TabIndex = 7;
        // 
        // btnBai01
        // 
        btnBai01.Font = new Font("Segoe UI", 12F);
        btnBai01.Location = new Point(3, 3);
        btnBai01.Name = "btnBai01";
        btnBai01.Size = new Size(135, 45);
        btnBai01.TabIndex = 0;
        btnBai01.Text = "Bài 01";
        btnBai01.UseVisualStyleBackColor = true;
        btnBai01.Click += BtnBai01_Click;
        // 
        // Menu
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(pnlContent);
        Controls.Add(flpMenu);
        Name = "Menu";
        Text = "Menu";
        flpMenu.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private FlowLayoutPanel flpMenu;
    private Panel pnlContent;

    private Button btnBai01;
}

