namespace lab02.forms;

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
        btnBai02 = new Button();
        btnBai03 = new Button();
        btnBai04 = new Button();
        btnBai05 = new Button();
        flpMenu = new FlowLayoutPanel();
        pnlContent = new Panel();
        flpMenu.SuspendLayout();
        SuspendLayout();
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
        // btnBai02
        // 
        btnBai02.Font = new Font("Segoe UI", 12F);
        btnBai02.Location = new Point(3, 54);
        btnBai02.Name = "btnBai02";
        btnBai02.Size = new Size(135, 45);
        btnBai02.TabIndex = 1;
        btnBai02.Text = "Bài 02";
        btnBai02.UseVisualStyleBackColor = true;
        btnBai02.Click += BtnBai02_Click;
        // 
        // btnBai03
        // 
        btnBai03.Font = new Font("Segoe UI", 12F);
        btnBai03.Location = new Point(3, 105);
        btnBai03.Name = "btnBai03";
        btnBai03.Size = new Size(135, 45);
        btnBai03.TabIndex = 3;
        btnBai03.Text = "Bài 03";
        btnBai03.UseVisualStyleBackColor = true;
        btnBai03.Click += BtnBai03_Click;
        // 
        // btnBai04
        // 
        btnBai04.Font = new Font("Segoe UI", 12F);
        btnBai04.Location = new Point(3, 156);
        btnBai04.Name = "btnBai04";
        btnBai04.Size = new Size(135, 45);
        btnBai04.TabIndex = 2;
        btnBai04.Text = "Bài 04";
        btnBai04.UseVisualStyleBackColor = true;
        btnBai04.Click += BtnBai04_Click;
        // 
        // btnBai05
        // 
        btnBai05.Font = new Font("Segoe UI", 12F);
        btnBai05.Location = new Point(3, 207);
        btnBai05.Name = "btnBai05";
        btnBai05.Size = new Size(135, 45);
        btnBai05.TabIndex = 5;
        btnBai05.Text = "Bài 05";
        btnBai05.UseVisualStyleBackColor = true;
        btnBai05.Click += BtnBai05_Click;
        // 
        // flpMenu
        // 
        flpMenu.BorderStyle = BorderStyle.FixedSingle;
        flpMenu.Controls.Add(btnBai01);
        flpMenu.Controls.Add(btnBai02);
        flpMenu.Controls.Add(btnBai03);
        flpMenu.Controls.Add(btnBai04);
        flpMenu.Controls.Add(btnBai05);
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

    private Button btnBai01;
    private Button btnBai02;
    private Button btnBai03;
    private Button btnBai04;
    private Button btnBai05;
    private FlowLayoutPanel flpMenu;
    private Panel pnlContent;
}

