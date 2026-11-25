namespace lab04.forms;

partial class Bai01
{
    private TextBox txtUrl = null!;
    private Button btnGet = null!;
    private TextBox txtSource = null!;
    private Label lblStatus = null!;

    private void InitializeComponent()
    {
        var layout = new TableLayoutPanel();
        var lblUrl = new Label();
        txtUrl = new TextBox();
        btnGet = new Button();
        txtSource = new TextBox();
        lblStatus = new Label();
        layout.SuspendLayout();
        SuspendLayout();

        layout.ColumnCount = 3;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.RowCount = 3;
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Dock = DockStyle.Fill;
        layout.Padding = new Padding(10);
        layout.Controls.Add(lblUrl, 0, 0);
        layout.Controls.Add(txtUrl, 1, 0);
        layout.Controls.Add(btnGet, 2, 0);
        layout.Controls.Add(txtSource, 0, 1);
        layout.SetColumnSpan(txtSource, 3);
        layout.Controls.Add(lblStatus, 0, 2);
        layout.SetColumnSpan(lblStatus, 3);

        lblUrl.Anchor = AnchorStyles.Left;
        lblUrl.AutoSize = true;
        lblUrl.Text = "&URL";
        txtUrl.AccessibleName = "URL";
        txtUrl.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtUrl.PlaceholderText = "https://example.com";
        txtUrl.TabIndex = 1;
        btnGet.AutoSize = true;
        btnGet.Text = "&GET";
        btnGet.TabIndex = 2;
        btnGet.Click += BtnGet_Click;

        txtSource.AccessibleName = "Mã nguồn HTML";
        txtSource.Dock = DockStyle.Fill;
        txtSource.Font = new Font("Consolas", 10F);
        txtSource.Multiline = true;
        txtSource.ReadOnly = true;
        txtSource.ScrollBars = ScrollBars.Both;
        txtSource.TabIndex = 3;
        txtSource.WordWrap = false;
        lblStatus.AutoEllipsis = true;
        lblStatus.Dock = DockStyle.Fill;
        lblStatus.Text = " ";

        AcceptButton = btnGet;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(650, 450);
        Controls.Add(layout);
        Text = "Bài 01";
        layout.ResumeLayout(false);
        layout.PerformLayout();
        ResumeLayout(false);
    }
}
