namespace Lab05.forms;

partial class Bai01
{
    private System.ComponentModel.IContainer? components;
    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(855, 620);
        lblTitle = new Label();
        lblTitle.Name = "lblTitle";
        lblTitle.Location = new Point(16, 12);
        lblTitle.Size = new Size(810, 34);
        lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTitle.Text = "Bài 01 - Send Email";
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        this.Controls.Add(lblTitle);
        lblServer = new Label();
        lblServer.Name = "lblServer";
        lblServer.Location = new Point(16, 48);
        lblServer.Size = new Size(810, 23);
        lblServer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblServer.Text = "Local server: 127.0.0.1  |  SMTP 25  |  IMAP 143";
        this.Controls.Add(lblServer);
        lblFrom = new Label();
        lblFrom.Name = "lblFrom";
        lblFrom.Location = new Point(16, 85);
        lblFrom.Size = new Size(80, 24);
        lblFrom.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblFrom.Text = "From:";
        this.Controls.Add(lblFrom);
        txtFrom = new TextBox();
        txtFrom.Name = "txtFrom";
        txtFrom.Location = new Point(100, 82);
        txtFrom.Size = new Size(730, 27);
        txtFrom.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtFrom.TabIndex = 0;
        this.Controls.Add(txtFrom);
        lblPassword = new Label();
        lblPassword.Name = "lblPassword";
        lblPassword.Location = new Point(16, 123);
        lblPassword.Size = new Size(80, 24);
        lblPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblPassword.Text = "Password:";
        this.Controls.Add(lblPassword);
        txtPassword = new TextBox();
        txtPassword.Name = "txtPassword";
        txtPassword.Location = new Point(100, 120);
        txtPassword.Size = new Size(730, 27);
        txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtPassword.TabIndex = 1;
        txtPassword.UseSystemPasswordChar = true;
        this.Controls.Add(txtPassword);
        lblTo = new Label();
        lblTo.Name = "lblTo";
        lblTo.Location = new Point(16, 161);
        lblTo.Size = new Size(80, 24);
        lblTo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblTo.Text = "To:";
        this.Controls.Add(lblTo);
        txtTo = new TextBox();
        txtTo.Name = "txtTo";
        txtTo.Location = new Point(100, 158);
        txtTo.Size = new Size(730, 27);
        txtTo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtTo.TabIndex = 2;
        this.Controls.Add(txtTo);
        lblSubject = new Label();
        lblSubject.Name = "lblSubject";
        lblSubject.Location = new Point(16, 199);
        lblSubject.Size = new Size(80, 24);
        lblSubject.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblSubject.Text = "Subject:";
        this.Controls.Add(lblSubject);
        txtSubject = new TextBox();
        txtSubject.Name = "txtSubject";
        txtSubject.Location = new Point(100, 196);
        txtSubject.Size = new Size(730, 27);
        txtSubject.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSubject.TabIndex = 3;
        this.Controls.Add(txtSubject);
        lblBody = new Label();
        lblBody.Name = "lblBody";
        lblBody.Location = new Point(16, 239);
        lblBody.Size = new Size(80, 22);
        lblBody.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblBody.Text = "Body:";
        this.Controls.Add(lblBody);
        txtBody = new TextBox();
        txtBody.Name = "txtBody";
        txtBody.Location = new Point(100, 236);
        txtBody.Size = new Size(730, 267);
        txtBody.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtBody.TabIndex = 4;
        txtBody.Multiline = true;
        txtBody.ScrollBars = ScrollBars.Vertical;
        txtBody.AcceptsReturn = true;
        this.Controls.Add(txtBody);
        btnSend = new Button();
        btnSend.Name = "btnSend";
        btnSend.Location = new Point(715, 516);
        btnSend.Size = new Size(115, 34);
        btnSend.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnSend.TabIndex = 5;
        btnSend.Text = "Send";
        btnSend.UseVisualStyleBackColor = true;
        btnSend.Click += BtnSend_Click;
        this.Controls.Add(btnSend);
        lblStatus = new Label();
        lblStatus.Name = "lblStatus";
        lblStatus.Location = new Point(16, 562);
        lblStatus.Size = new Size(815, 48);
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.Text = "Ready.";
        lblStatus.BorderStyle = BorderStyle.FixedSingle;
        lblStatus.Padding = new Padding(4);
        this.Controls.Add(lblStatus);
        Name = "Lab05-Bai01";
        Text = "Lab05-Bai01 - Send Email";
        ResumeLayout(false);
        PerformLayout();
    }
    #endregion

    private Label lblTitle = null!;
    private Label lblServer = null!;
    private Label lblFrom = null!;
    private TextBox txtFrom = null!;
    private Label lblPassword = null!;
    private TextBox txtPassword = null!;
    private Label lblTo = null!;
    private TextBox txtTo = null!;
    private Label lblSubject = null!;
    private TextBox txtSubject = null!;
    private Label lblBody = null!;
    private TextBox txtBody = null!;
    private Button btnSend = null!;
    private Label lblStatus = null!;
}
