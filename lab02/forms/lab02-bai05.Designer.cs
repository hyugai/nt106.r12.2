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
        lvwFileExplorer.GridLines = true;
        lvwFileExplorer.Location = new Point(0, 0);
        lvwFileExplorer.Name = "lvwFileExplorer";
        lvwFileExplorer.Size = new Size(800, 450);
        lvwFileExplorer.TabIndex = 0;
        lvwFileExplorer.UseCompatibleStateImageBehavior = false;
        lvwFileExplorer.View = View.Details;
        lvwFileExplorer.Resize += lvwFileExplorer_Resize;
        // 
        // Bai05
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(lvwFileExplorer);
        Name = "Bai05";
        Text = "Bai05";
        ResumeLayout(false);
    }

    #endregion

    private ColumnHeader chFileName;
    private ColumnHeader chFileSize;
    private ColumnHeader chFileExtension;
    private ColumnHeader chFileCreationDate;
    private ListView lvwFileExplorer;
}

