namespace template.forms;

partial class UdpServerForm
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
        btnListen = new Button();
        txtPort = new RichTextBox();
        txtReceivedMessages = new RichTextBox();
        lblPort = new Label();
        lblReceivedMessages = new Label();
        SuspendLayout();
        // 
        // btnListen
        // 
        btnListen.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnListen.Location = new Point(350, 37);
        btnListen.Name = "btnListen";
        btnListen.Size = new Size(99, 41);
        btnListen.TabIndex = 0;
        btnListen.Text = "Listen";
        btnListen.UseVisualStyleBackColor = true;
        btnListen.Click += btnListen_Click;
        // 
        // txtPort
        // 
        txtPort.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtPort.Location = new Point(12, 37);
        txtPort.Name = "txtPort";
        txtPort.Size = new Size(270, 41);
        txtPort.TabIndex = 1;
        txtPort.Text = "";
        // 
        // txtReceivedMessages
        // 
        txtReceivedMessages.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtReceivedMessages.Location = new Point(12, 131);
        txtReceivedMessages.Name = "txtReceivedMessages";
        txtReceivedMessages.Size = new Size(437, 211);
        txtReceivedMessages.TabIndex = 2;
        txtReceivedMessages.Text = "";
        // 
        // lblPort
        // 
        lblPort.AutoSize = true;
        lblPort.Font = new Font("Segoe UI", 11.25F);
        lblPort.Location = new Point(12, 14);
        lblPort.Name = "lblPort";
        lblPort.Size = new Size(35, 20);
        lblPort.TabIndex = 3;
        lblPort.Text = "Port";
        // 
        // lblReceivedMessages
        // 
        lblReceivedMessages.AutoSize = true;
        lblReceivedMessages.Font = new Font("Segoe UI", 11.25F);
        lblReceivedMessages.Location = new Point(12, 108);
        lblReceivedMessages.Name = "lblReceivedMessages";
        lblReceivedMessages.Size = new Size(137, 20);
        lblReceivedMessages.TabIndex = 4;
        lblReceivedMessages.Text = "Received messages";
        // 
        // UdpServer
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(lblReceivedMessages);
        Controls.Add(lblPort);
        Controls.Add(txtReceivedMessages);
        Controls.Add(txtPort);
        Controls.Add(btnListen);
        Name = "UdpServer";
        Text = "UDP Server";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button btnListen;
    private RichTextBox txtPort;
    private RichTextBox txtReceivedMessages;
    private Label lblPort;
    private Label lblReceivedMessages;
}


