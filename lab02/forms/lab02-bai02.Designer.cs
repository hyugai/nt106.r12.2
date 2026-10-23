namespace lab02.forms;

partial class Bai02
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
        lblFileName = new Label();
        lblUrl = new Label();
        lblLineCount = new Label();
        lblWordCount = new Label();
        lblCharCount = new Label();
        txtFileName = new RichTextBox();
        txtUrl = new RichTextBox();
        txtLineCount = new RichTextBox();
        txtWordCount = new RichTextBox();
        txtCharCount = new RichTextBox();
        txtFileContent = new RichTextBox();
        SuspendLayout();
        // 
        // btnReadFile
        // 
        btnReadFile.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnReadFile.Location = new Point(12, 12);
        btnReadFile.Name = "btnReadFile";
        btnReadFile.Size = new Size(167, 65);
        btnReadFile.TabIndex = 0;
        btnReadFile.Text = "ĐỌC FILE";
        btnReadFile.UseVisualStyleBackColor = true;
        btnReadFile.Click += btnReadFile_Click;
        // 
        // lblFileName
        // 
        lblFileName.AutoSize = true;
        lblFileName.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblFileName.Location = new Point(12, 97);
        lblFileName.Name = "lblFileName";
        lblFileName.Size = new Size(57, 20);
        lblFileName.TabIndex = 1;
        lblFileName.Text = "Tên file";
        // 
        // lblUrl
        // 
        lblUrl.AutoSize = true;
        lblUrl.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblUrl.Location = new Point(12, 141);
        lblUrl.Name = "lblUrl";
        lblUrl.Size = new Size(28, 20);
        lblUrl.TabIndex = 2;
        lblUrl.Text = "Url";
        // 
        // lblLineCount
        // 
        lblLineCount.AutoSize = true;
        lblLineCount.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblLineCount.Location = new Point(12, 184);
        lblLineCount.Name = "lblLineCount";
        lblLineCount.Size = new Size(65, 20);
        lblLineCount.TabIndex = 3;
        lblLineCount.Text = "Số dòng";
        // 
        // lblWordCount
        // 
        lblWordCount.AutoSize = true;
        lblWordCount.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblWordCount.Location = new Point(12, 227);
        lblWordCount.Name = "lblWordCount";
        lblWordCount.Size = new Size(44, 20);
        lblWordCount.TabIndex = 4;
        lblWordCount.Text = "Số từ";
        // 
        // lblCharCount
        // 
        lblCharCount.AutoSize = true;
        lblCharCount.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblCharCount.Location = new Point(12, 268);
        lblCharCount.Name = "lblCharCount";
        lblCharCount.Size = new Size(59, 20);
        lblCharCount.TabIndex = 5;
        lblCharCount.Text = "Số kí tự";
        // 
        // txtFileName
        // 
        txtFileName.Location = new Point(84, 97);
        txtFileName.Name = "txtFileName";
        txtFileName.Size = new Size(226, 20);
        txtFileName.TabIndex = 6;
        txtFileName.Text = "";
        // 
        // txtUrl
        // 
        txtUrl.Location = new Point(84, 141);
        txtUrl.Name = "txtUrl";
        txtUrl.Size = new Size(226, 20);
        txtUrl.TabIndex = 7;
        txtUrl.Text = "";
        // 
        // txtLineCount
        // 
        txtLineCount.Location = new Point(84, 184);
        txtLineCount.Name = "txtLineCount";
        txtLineCount.Size = new Size(226, 20);
        txtLineCount.TabIndex = 8;
        txtLineCount.Text = "";
        // 
        // txtWordCount
        // 
        txtWordCount.Location = new Point(84, 227);
        txtWordCount.Name = "txtWordCount";
        txtWordCount.Size = new Size(226, 20);
        txtWordCount.TabIndex = 9;
        txtWordCount.Text = "";
        // 
        // txtCharCount
        // 
        txtCharCount.Location = new Point(84, 269);
        txtCharCount.Name = "txtCharCount";
        txtCharCount.Size = new Size(226, 20);
        txtCharCount.TabIndex = 10;
        txtCharCount.Text = "";
        // 
        // txtFileContent
        // 
        txtFileContent.Location = new Point(316, 12);
        txtFileContent.Name = "txtFileContent";
        txtFileContent.Size = new Size(478, 426);
        txtFileContent.TabIndex = 11;
        txtFileContent.Text = "";
        // 
        // Bai02
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(794, 450);
        Controls.Add(txtCharCount);
        Controls.Add(txtWordCount);
        Controls.Add(txtLineCount);
        Controls.Add(txtUrl);
        Controls.Add(txtFileName);
        Controls.Add(lblCharCount);
        Controls.Add(lblWordCount);
        Controls.Add(lblLineCount);
        Controls.Add(lblUrl);
        Controls.Add(lblFileName);
        Controls.Add(btnReadFile);
        Controls.Add(txtFileContent);
        Name = "Bai02";
        Text = "Form1";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button btnReadFile;
    private Label lblFileName;
    private Label lblUrl;
    private Label lblLineCount;
    private Label lblWordCount;
    private Label lblCharCount;
    private RichTextBox txtFileName;
    private RichTextBox txtUrl;
    private RichTextBox txtLineCount;
    private RichTextBox txtWordCount;
    private RichTextBox txtCharCount;
    private RichTextBox txtFileContent;
}

