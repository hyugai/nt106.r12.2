using System.Drawing;
using System.Windows.Forms;

namespace Lab01.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel tlpMain = null!;
    private Label lblTitle = null!;
    private TableLayoutPanel tlpExercises = null!;
    private Button btnBai01 = null!;
    private Button btnBai02 = null!;
    private Button btnBai03 = null!;
    private Button btnBai04 = null!;
    private Button btnBai05 = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        tlpMain = new TableLayoutPanel();
        lblTitle = new Label();
        tlpExercises = new TableLayoutPanel();
        btnBai01 = new Button();
        btnBai02 = new Button();
        btnBai03 = new Button();
        btnBai04 = new Button();
        btnBai05 = new Button();
        SuspendLayout();

        tlpMain.Name = "tlpMain";
        tlpMain.Dock = DockStyle.Fill;
        tlpMain.ColumnCount = 1;
        tlpMain.RowCount = 2;
        tlpMain.Padding = new Padding(14);

        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpMain.Controls.Add(lblTitle, 0, 0);
        tlpMain.Controls.Add(tlpExercises, 0, 1);

        lblTitle.Name = "lblTitle";
        lblTitle.Text = "LAB 01";
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.AutoSize = false;

        tlpExercises.Name = "tlpExercises";
        tlpExercises.Dock = DockStyle.Fill;
        tlpExercises.ColumnCount = 2;
        tlpExercises.RowCount = 3;
        tlpExercises.Padding = new Padding(8);

        tlpExercises.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpExercises.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpExercises.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
        tlpExercises.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
        tlpExercises.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));
        tlpExercises.Controls.Add(btnBai01, 0, 0);
        tlpExercises.Controls.Add(btnBai02, 1, 0);
        tlpExercises.Controls.Add(btnBai03, 0, 1);
        tlpExercises.Controls.Add(btnBai04, 1, 1);
        tlpExercises.Controls.Add(btnBai05, 0, 2);

        btnBai01.Name = "btnBai01";
        btnBai01.Text = "Bài 01";
        btnBai01.Dock = DockStyle.Fill;
        btnBai01.Margin = new Padding(8);
        btnBai01.Font = new Font("Segoe UI", 12F);
        btnBai01.Click += btnBai01_Click;

        btnBai02.Name = "btnBai02";
        btnBai02.Text = "Bài 02";
        btnBai02.Dock = DockStyle.Fill;
        btnBai02.Margin = new Padding(8);
        btnBai02.Font = new Font("Segoe UI", 12F);
        btnBai02.Click += btnBai02_Click;

        btnBai03.Name = "btnBai03";
        btnBai03.Text = "Bài 03";
        btnBai03.Dock = DockStyle.Fill;
        btnBai03.Margin = new Padding(8);
        btnBai03.Font = new Font("Segoe UI", 12F);
        btnBai03.Click += btnBai03_Click;

        btnBai04.Name = "btnBai04";
        btnBai04.Text = "Bài 04";
        btnBai04.Dock = DockStyle.Fill;
        btnBai04.Margin = new Padding(8);
        btnBai04.Font = new Font("Segoe UI", 12F);
        btnBai04.Click += btnBai04_Click;

        btnBai05.Name = "btnBai05";
        btnBai05.Text = "Bài 05";
        btnBai05.Dock = DockStyle.Fill;
        btnBai05.Margin = new Padding(8);
        btnBai05.Font = new Font("Segoe UI", 12F);
        btnBai05.Click += btnBai05_Click;

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(600, 450);
        Text = "Lab01 - Main Menu";
        StartPosition = FormStartPosition.CenterScreen;
        Controls.Add(tlpMain);
        ResumeLayout(false);
    }
}
