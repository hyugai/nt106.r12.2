namespace template.forms;

partial class UdpClientForm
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
        txtIpRemoteHost = new RichTextBox();
        txtPort = new RichTextBox();
        txtMessage = new RichTextBox();
        btnSendMessage = new Button();
        lblIpRemoteHost = new Label();
        lblPort = new Label();
        lblMessage = new Label();
        SuspendLayout();
        // 
        // txtIpRemoteHost
        // 
        txtIpRemoteHost.Font = new Font("Segoe UI", 9.75F);
        txtIpRemoteHost.Location = new Point(12, 57);
        txtIpRemoteHost.Name = "txtIpRemoteHost";
        txtIpRemoteHost.Size = new Size(324, 36);
        txtIpRemoteHost.TabIndex = 0;
        txtIpRemoteHost.Text = "";
        // 
        // txtPort
        // 
        txtPort.Font = new Font("Segoe UI", 9.75F);
        txtPort.Location = new Point(444, 57);
        txtPort.Name = "txtPort";
        txtPort.Size = new Size(146, 36);
        txtPort.TabIndex = 1;
        txtPort.Text = "";
        // 
        // txtMessage
        // 
        txtMessage.Font = new Font("Segoe UI", 9.75F);
        txtMessage.Location = new Point(12, 151);
        txtMessage.Name = "txtMessage";
        txtMessage.Size = new Size(324, 120);
        txtMessage.TabIndex = 2;
        txtMessage.Text = "";
        // 
        // btnSendMessage
        // 
        btnSendMessage.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnSendMessage.Location = new Point(12, 289);
        btnSendMessage.Name = "btnSendMessage";
        btnSendMessage.Size = new Size(101, 35);
        btnSendMessage.TabIndex = 3;
        btnSendMessage.Text = "Send";
        btnSendMessage.UseVisualStyleBackColor = true;
        btnSendMessage.Click += btnSendMessage_Click;
        // 
        // lblIpRemoteHost
        // 
        lblIpRemoteHost.AutoSize = true;
        lblIpRemoteHost.Font = new Font("Segoe UI", 11.25F);
        lblIpRemoteHost.Location = new Point(12, 23);
        lblIpRemoteHost.Name = "lblIpRemoteHost";
        lblIpRemoteHost.Size = new Size(112, 20);
        lblIpRemoteHost.TabIndex = 4;
        lblIpRemoteHost.Text = "IP Remote Host";
        // 
        // lblPort
        // 
        lblPort.AutoSize = true;
        lblPort.Font = new Font("Segoe UI", 11.25F);
        lblPort.Location = new Point(444, 23);
        lblPort.Name = "lblPort";
        lblPort.Size = new Size(35, 20);
        lblPort.TabIndex = 5;
        lblPort.Text = "Port";
        // 
        // lblMessage
        // 
        lblMessage.AutoSize = true;
        lblMessage.Font = new Font("Segoe UI", 11.25F);
        lblMessage.Location = new Point(12, 120);
        lblMessage.Name = "lblMessage";
        lblMessage.Size = new Size(67, 20);
        lblMessage.TabIndex = 6;
        lblMessage.Text = "Message";
        // 
        // UdpClient
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(lblMessage);
        Controls.Add(lblPort);
        Controls.Add(lblIpRemoteHost);
        Controls.Add(btnSendMessage);
        Controls.Add(txtMessage);
        Controls.Add(txtPort);
        Controls.Add(txtIpRemoteHost);
        Name = "UdpClient";
        Text = "UDP Client";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private RichTextBox txtIpRemoteHost;
    private RichTextBox txtPort;
    private RichTextBox txtMessage;
    private Button btnSendMessage;
    private Label lblIpRemoteHost;
    private Label lblPort;
    private Label lblMessage;
}


