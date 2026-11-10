namespace template.forms;

partial class TcpServerFormBai04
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
        lvwReceivedMessages = new ListView();
        btnListen = new Button();
        SuspendLayout();
        // 
        // lvwReceivedMessages
        // 
        lvwReceivedMessages.HeaderStyle = ColumnHeaderStyle.None;
        lvwReceivedMessages.Location = new Point(12, 61);
        lvwReceivedMessages.Name = "lvwReceivedMessages";
        lvwReceivedMessages.Size = new Size(776, 377);
        lvwReceivedMessages.TabIndex = 3;
        lvwReceivedMessages.UseCompatibleStateImageBehavior = false;
        lvwReceivedMessages.View = View.Details;
        // 
        // btnListen
        // 
        btnListen.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnListen.Location = new Point(12, 12);
        btnListen.Name = "btnListen";
        btnListen.Size = new Size(106, 43);
        btnListen.TabIndex = 2;
        btnListen.Text = "Listen";
        btnListen.UseVisualStyleBackColor = true;
        btnListen.Click += btnListen_Click;
        // 
        // TcpServerFormBai04
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(lvwReceivedMessages);
        Controls.Add(btnListen);
        Name = "TcpServerFormBai04";
        Text = "TCP Server";
        ResumeLayout(false);
    }

    #endregion

    private ListView lvwReceivedMessages;
    private Button btnListen;
}

