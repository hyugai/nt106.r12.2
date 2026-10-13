using System.Windows.Forms;
using Lab01.Forms.Bai01;
using Lab01.Forms.Bai02;
using Lab01.Forms.Bai03;
using Lab01.Forms.Bai04;
using Lab01.Forms.Bai05;

namespace Lab01.Forms;

public partial class MainForm : Form
{
    public MainForm() => InitializeComponent();

    private void btnBai01_Click(object? sender, EventArgs e)
    {
        using var form = new Lab01_Bai01();
        form.ShowDialog(this);
    }

    private void btnBai02_Click(object? sender, EventArgs e)
    {
        using var form = new Lab01_Bai02();
        form.ShowDialog(this);
    }

    private void btnBai03_Click(object? sender, EventArgs e)
    {
        using var form = new Lab01_Bai03();
        form.ShowDialog(this);
    }

    private void btnBai04_Click(object? sender, EventArgs e)
    {
        using var form = new Lab01_Bai04();
        form.ShowDialog(this);
    }

    private void btnBai05_Click(object? sender, EventArgs e)
    {
        using var form = new Lab01_Bai05();
        form.ShowDialog(this);
    }
}
