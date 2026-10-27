namespace lab02.forms;

partial class Bai03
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
        btnReadFile = new Button();
        btnWriteFile = new Button();
        txtFileContent = new TextBox();
        SuspendLayout();
        // 
        // btnReadFile
        // 
        btnReadFile.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
        btnReadFile.Location = new Point(12, 12);
        btnReadFile.Name = "btnReadFile";
        btnReadFile.Size = new Size(139, 63);
        btnReadFile.TabIndex = 0;
        btnReadFile.Text = "Đọc File";
        btnReadFile.UseVisualStyleBackColor = true;
        btnReadFile.Click += btnReadFile_Click;
        // 
        // btnWriteFile
        // 
        btnWriteFile.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
        btnWriteFile.Location = new Point(12, 81);
        btnWriteFile.Name = "btnWriteFile";
        btnWriteFile.Size = new Size(139, 63);
        btnWriteFile.TabIndex = 1;
        btnWriteFile.Text = "Ghi File";
        btnWriteFile.UseVisualStyleBackColor = true;
        btnWriteFile.Click += btnWriteFile_Click;
        // 
        // txtFileContent
        // 
        txtFileContent.Location = new Point(157, 12);
        txtFileContent.Multiline = true;
        txtFileContent.Name = "txtFileContent";
        txtFileContent.ReadOnly = true;
        txtFileContent.Size = new Size(631, 426);
        txtFileContent.TabIndex = 2;
        // 
        // Bai03
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(txtFileContent);
        Controls.Add(btnWriteFile);
        Controls.Add(btnReadFile);
        Name = "Bai03";
        Text = "Bai03";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button btnReadFile;
    private Button btnWriteFile;
    private TextBox txtFileContent;
}

