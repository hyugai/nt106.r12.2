namespace lab02.forms;

partial class Bai05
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
        chFileName = new ColumnHeader();
        chFileSize = new ColumnHeader();
        chFileExtension = new ColumnHeader();
        chFileCreationDate = new ColumnHeader();
        lvwFileExplorer = new ListView();
        tlpSidebarAndContent = new TableLayoutPanel();
        btnSelectFolder = new Button();
        tlpSidebarAndContent.SuspendLayout();
        SuspendLayout();
        // 
        // chFileName
        // 
        chFileName.Text = "Tên file";
        // 
        // chFileSize
        // 
        chFileSize.Text = "Kích thước";
        // 
        // chFileExtension
        // 
        chFileExtension.Text = "Đuôi mở rộng";
        // 
        // chFileCreationDate
        // 
        chFileCreationDate.Text = "Ngày tạo";
        // 
        // lvwFileExplorer
        // 
        lvwFileExplorer.Columns.AddRange(new ColumnHeader[] { chFileName, chFileSize, chFileExtension, chFileCreationDate });
        lvwFileExplorer.Dock = DockStyle.Fill;
        lvwFileExplorer.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lvwFileExplorer.GridLines = true;
        lvwFileExplorer.Location = new Point(161, 3);
        lvwFileExplorer.Name = "lvwFileExplorer";
        lvwFileExplorer.Size = new Size(636, 444);
        lvwFileExplorer.TabIndex = 0;
        lvwFileExplorer.UseCompatibleStateImageBehavior = false;
        lvwFileExplorer.View = View.Details;
        lvwFileExplorer.Resize += lvwFileExplorer_Resize;
        // 
        // tlpSidebarAndContent
        // 
        tlpSidebarAndContent.ColumnCount = 2;
        tlpSidebarAndContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19.75F));
        tlpSidebarAndContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80.25F));
        tlpSidebarAndContent.Controls.Add(lvwFileExplorer, 1, 0);
        tlpSidebarAndContent.Controls.Add(btnSelectFolder, 0, 0);
        tlpSidebarAndContent.Dock = DockStyle.Fill;
        tlpSidebarAndContent.Location = new Point(0, 0);
        tlpSidebarAndContent.Name = "tlpSidebarAndContent";
        tlpSidebarAndContent.RowCount = 1;
        tlpSidebarAndContent.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tlpSidebarAndContent.Size = new Size(800, 450);
        tlpSidebarAndContent.TabIndex = 1;
        // 
        // btnSelectFolder
        // 
        btnSelectFolder.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnSelectFolder.Location = new Point(3, 3);
        btnSelectFolder.Name = "btnSelectFolder";
        btnSelectFolder.Size = new Size(152, 56);
        btnSelectFolder.TabIndex = 1;
        btnSelectFolder.Text = "Mở thư mục";
        btnSelectFolder.UseVisualStyleBackColor = true;
        btnSelectFolder.Click += btnSelectFolder_Click;
        // 
        // Bai05
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(tlpSidebarAndContent);
        Name = "Bai05";
        Text = "Bai05";
        tlpSidebarAndContent.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private ColumnHeader chFileName;
    private ColumnHeader chFileSize;
    private ColumnHeader chFileExtension;
    private ColumnHeader chFileCreationDate;
    private ListView lvwFileExplorer;
    private TableLayoutPanel tlpSidebarAndContent;
    private Button btnSelectFolder;
}

