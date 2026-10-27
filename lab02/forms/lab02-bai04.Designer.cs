namespace lab02.forms;

partial class Bai04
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
        btnSaveInput = new Button();
        btnReadFile = new Button();
        btnAddStudent = new Button();
        txtMathScore = new TextBox();
        lblLiteratureScore = new Label();
        txtLiteratureScore = new TextBox();
        lblMathScore = new Label();
        txtPhoneNumber = new TextBox();
        txtName = new TextBox();
        lblName = new Label();
        txtMSSV = new TextBox();
        lblPhoneNumber = new Label();
        lblMSSV = new Label();
        txtContent = new RichTextBox();
        SuspendLayout();
        // 
        // btnSaveInput
        // 
        btnSaveInput.Location = new Point(210, 12);
        btnSaveInput.Name = "btnSaveInput";
        btnSaveInput.Size = new Size(90, 33);
        btnSaveInput.TabIndex = 14;
        btnSaveInput.Text = "LƯU INPUT";
        btnSaveInput.UseVisualStyleBackColor = true;
        btnSaveInput.Click += btnSaveInput_Click;
        // 
        // btnReadFile
        // 
        btnReadFile.Location = new Point(210, 51);
        btnReadFile.Name = "btnReadFile";
        btnReadFile.Size = new Size(90, 29);
        btnReadFile.TabIndex = 11;
        btnReadFile.Text = "ĐỌC FILE";
        btnReadFile.UseVisualStyleBackColor = true;
        btnReadFile.Click += btnReadFile_Click;
        // 
        // btnAddStudent
        // 
        btnAddStudent.Location = new Point(12, 271);
        btnAddStudent.Name = "btnAddStudent";
        btnAddStudent.Size = new Size(123, 31);
        btnAddStudent.TabIndex = 10;
        btnAddStudent.Text = "THÊM HỌC VIÊN";
        btnAddStudent.UseVisualStyleBackColor = true;
        btnAddStudent.Click += btnAddStudent_Click;
        // 
        // txtMathScore
        // 
        txtMathScore.Font = new Font("Segoe UI", 11.25F);
        txtMathScore.Location = new Point(12, 185);
        txtMathScore.Name = "txtMathScore";
        txtMathScore.Size = new Size(192, 27);
        txtMathScore.TabIndex = 3;
        // 
        // lblLiteratureScore
        // 
        lblLiteratureScore.AutoSize = true;
        lblLiteratureScore.Font = new Font("Segoe UI", 11.25F);
        lblLiteratureScore.Location = new Point(12, 215);
        lblLiteratureScore.Name = "lblLiteratureScore";
        lblLiteratureScore.Size = new Size(72, 20);
        lblLiteratureScore.TabIndex = 9;
        lblLiteratureScore.Text = "Điểm văn";
        // 
        // txtLiteratureScore
        // 
        txtLiteratureScore.Font = new Font("Segoe UI", 11.25F);
        txtLiteratureScore.Location = new Point(12, 238);
        txtLiteratureScore.Name = "txtLiteratureScore";
        txtLiteratureScore.Size = new Size(192, 27);
        txtLiteratureScore.TabIndex = 4;
        // 
        // lblMathScore
        // 
        lblMathScore.AutoSize = true;
        lblMathScore.Font = new Font("Segoe UI", 11.25F);
        lblMathScore.Location = new Point(12, 162);
        lblMathScore.Name = "lblMathScore";
        lblMathScore.Size = new Size(79, 20);
        lblMathScore.TabIndex = 8;
        lblMathScore.Text = "Điểm toán";
        // 
        // txtPhoneNumber
        // 
        txtPhoneNumber.Font = new Font("Segoe UI", 11.25F);
        txtPhoneNumber.Location = new Point(12, 132);
        txtPhoneNumber.Name = "txtPhoneNumber";
        txtPhoneNumber.Size = new Size(192, 27);
        txtPhoneNumber.TabIndex = 2;
        // 
        // txtName
        // 
        txtName.Font = new Font("Segoe UI", 11.25F);
        txtName.Location = new Point(12, 79);
        txtName.Name = "txtName";
        txtName.Size = new Size(192, 27);
        txtName.TabIndex = 1;
        // 
        // lblName
        // 
        lblName.AutoSize = true;
        lblName.Font = new Font("Segoe UI", 11.25F);
        lblName.Location = new Point(12, 56);
        lblName.Name = "lblName";
        lblName.Size = new Size(73, 20);
        lblName.TabIndex = 6;
        lblName.Text = "Họ và tên";
        // 
        // txtMSSV
        // 
        txtMSSV.Font = new Font("Segoe UI", 11.25F);
        txtMSSV.Location = new Point(12, 26);
        txtMSSV.Name = "txtMSSV";
        txtMSSV.Size = new Size(192, 27);
        txtMSSV.TabIndex = 0;
        // 
        // lblPhoneNumber
        // 
        lblPhoneNumber.AutoSize = true;
        lblPhoneNumber.Font = new Font("Segoe UI", 11.25F);
        lblPhoneNumber.Location = new Point(12, 109);
        lblPhoneNumber.Name = "lblPhoneNumber";
        lblPhoneNumber.Size = new Size(97, 20);
        lblPhoneNumber.TabIndex = 7;
        lblPhoneNumber.Text = "Số điện thoại";
        // 
        // lblMSSV
        // 
        lblMSSV.AutoSize = true;
        lblMSSV.Font = new Font("Segoe UI", 11.25F);
        lblMSSV.Location = new Point(12, 3);
        lblMSSV.Name = "lblMSSV";
        lblMSSV.Size = new Size(47, 20);
        lblMSSV.TabIndex = 5;
        lblMSSV.Text = "MSSV";
        // 
        // txtContent
        // 
        txtContent.Location = new Point(306, 12);
        txtContent.Name = "txtContent";
        txtContent.Size = new Size(459, 426);
        txtContent.TabIndex = 15;
        txtContent.Text = "";
        // 
        // Bai04
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(777, 450);
        Controls.Add(txtContent);
        Controls.Add(btnAddStudent);
        Controls.Add(txtLiteratureScore);
        Controls.Add(lblMathScore);
        Controls.Add(btnReadFile);
        Controls.Add(btnSaveInput);
        Controls.Add(lblLiteratureScore);
        Controls.Add(txtPhoneNumber);
        Controls.Add(txtMathScore);
        Controls.Add(lblPhoneNumber);
        Controls.Add(lblMSSV);
        Controls.Add(txtName);
        Controls.Add(lblName);
        Controls.Add(txtMSSV);
        Name = "Bai04";
        Text = "Bai04";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button btnSaveInput;
    private Button btnReadFile;
    private Button btnAddStudent;

    private Label lblMSSV;
    private Label lblName;
    private Label lblPhoneNumber;
    private Label lblMathScore;
    private Label lblLiteratureScore;

    private TextBox txtMSSV;
    private TextBox txtName;
    private TextBox txtPhoneNumber;
    private TextBox txtMathScore;
    private TextBox txtLiteratureScore;

    private RichTextBox txtContent;
}

