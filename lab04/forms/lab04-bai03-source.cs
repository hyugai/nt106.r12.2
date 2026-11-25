namespace lab04.forms;

internal sealed class Bai03Source : Form
{
    public Bai03Source(Uri address, string source)
    {
        Text = $"Mã nguồn HTML · {address}";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(900, 620);
        AutoScaleMode = AutoScaleMode.Font;

        Controls.Add(new TextBox
        {
            AccessibleName = "Mã nguồn HTML",
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 10F),
            Text = source,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Both,
            WordWrap = false
        });
    }
}
