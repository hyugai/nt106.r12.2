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
        Bttn1 = new Button();
        Bttn2 = new Button();
        Bttn3 = new Button();
        Bttn4 = new Button();
        Bttn5 = new Button();
        SuspendLayout();
        // 
        // Bttn1
        // 
        Bttn1.Location = new Point(205, 71);
        Bttn1.Name = "Bttn1";
        Bttn1.Size = new Size(93, 45);
        Bttn1.TabIndex = 0;
        Bttn1.Text = "Bai01";
        Bttn1.UseVisualStyleBackColor = true;
        Bttn1.Click += Bttn1_Click;
        // 
        // Bttn2
        // 
        Bttn2.Location = new Point(330, 71);
        Bttn2.Name = "Bttn2";
        Bttn2.Size = new Size(93, 45);
        Bttn2.TabIndex = 1;
        Bttn2.Text = "Bai02";
        Bttn2.UseVisualStyleBackColor = true;
        // 
        // Bttn3
        // 
        Bttn3.Location = new Point(205, 139);
        Bttn3.Name = "Bttn3";
        Bttn3.Size = new Size(93, 45);
        Bttn3.TabIndex = 3;
        Bttn3.Text = "Bai03";
        Bttn3.UseVisualStyleBackColor = true;
        Bttn3.Click += Bttn3_Click;
        // 
        // Bttn4
        // 
        Bttn4.Location = new Point(330, 139);
        Bttn4.Name = "Bttn4";
        Bttn4.Size = new Size(93, 45);
        Bttn4.TabIndex = 2;
        Bttn4.Text = "Bai04";
        Bttn4.UseVisualStyleBackColor = true;
        Bttn4.Click += Bttn4_Click;
        // 
        // Bttn5
        // 
        Bttn5.Location = new Point(205, 205);
        Bttn5.Name = "Bttn5";
        Bttn5.Size = new Size(93, 45);
        Bttn5.TabIndex = 5;
        Bttn5.Text = "Bai05";
        Bttn5.UseVisualStyleBackColor = true;
        // 
        // Menu
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(Bttn5);
        Controls.Add(Bttn3);
        Controls.Add(Bttn4);
        Controls.Add(Bttn2);
        Controls.Add(Bttn1);
        Name = "Menu";
        Text = "Menu";
        ResumeLayout(false);
    }

    #endregion

    private Button Bttn1;
    private Button Bttn2;
    private Button Bttn3;
    private Button Bttn4;
    private Button Bttn5;
}

