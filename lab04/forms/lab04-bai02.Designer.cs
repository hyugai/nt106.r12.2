namespace lab04.forms;

partial class Bai02
{
    private TextBox txtUrl = null!;
    private Button btnDownload = null!;
    private TextBox txtDestination = null!;
    private TextBox txtSource = null!;
    private Label lblStatus = null!;

    private void InitializeComponent()
    {
        var layout = new TableLayoutPanel();
        var lblUrl = new Label();
        var lblDestination = new Label();
        txtUrl = new TextBox();
        btnDownload = new Button();
        txtDestination = new TextBox();
        txtSource = new TextBox();
        lblStatus = new Label();
        layout.SuspendLayout();
        SuspendLayout();

        layout.ColumnCount = 3;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.RowCount = 4;
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Dock = DockStyle.Fill;
        layout.Padding = new Padding(10);
        layout.Controls.Add(lblUrl, 0, 0);
        layout.Controls.Add(txtUrl, 1, 0);
        layout.Controls.Add(btnDownload, 2, 0);
        layout.Controls.Add(lblDestination, 0, 1);
        layout.Controls.Add(txtDestination, 1, 1);
        layout.SetColumnSpan(txtDestination, 2);
        layout.Controls.Add(txtSource, 0, 2);
        layout.SetColumnSpan(txtSource, 3);
        layout.Controls.Add(lblStatus, 0, 3);
        layout.SetColumnSpan(lblStatus, 3);

        lblUrl.Anchor = AnchorStyles.Left;
        lblUrl.AutoSize = true;
        lblUrl.Text = "&URL";
        txtUrl.AccessibleName = "URL";
        txtUrl.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtUrl.PlaceholderText = "https://example.com";
        txtUrl.TabIndex = 1;
        btnDownload.AutoSize = true;
        btnDownload.Text = "&Tải HTML…";
        btnDownload.TabIndex = 2;
        btnDownload.Click += BtnDownload_Click;

        lblDestination.Anchor = AnchorStyles.Left;
        lblDestination.AutoSize = true;
        lblDestination.TabIndex = 3;
        lblDestination.Text = "Tệp đã lưu";
        txtDestination.AccessibleName = "Tệp đã lưu";
        txtDestination.Dock = DockStyle.Fill;
        txtDestination.ReadOnly = true;
        txtDestination.TabIndex = 4;

        txtSource.AccessibleName = "Mã nguồn HTML";
        txtSource.Dock = DockStyle.Fill;
        txtSource.Font = new Font("Consolas", 10F);
        txtSource.Multiline = true;
        txtSource.ReadOnly = true;
        txtSource.ScrollBars = ScrollBars.Both;
        txtSource.TabIndex = 5;
        txtSource.WordWrap = false;
        lblStatus.AutoEllipsis = true;
        lblStatus.Dock = DockStyle.Fill;
        lblStatus.Text = " ";

        AcceptButton = btnDownload;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(650, 450);
        Controls.Add(layout);
        Text = "Bài 02";
        layout.ResumeLayout(false);
        layout.PerformLayout();
        ResumeLayout(false);
    }
}
