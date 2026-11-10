namespace template.forms;

partial class Bai03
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
        btnOpenTcpServer = new Button();
        btnOpenNewTcpClient = new Button();
        SuspendLayout();
        // 
        // btnOpenTcpServer
        // 
        btnOpenTcpServer.Font = new Font("Segoe UI", 11.25F);
        btnOpenTcpServer.Location = new Point(12, 12);
        btnOpenTcpServer.Name = "btnOpenTcpServer";
        btnOpenTcpServer.Size = new Size(387, 50);
        btnOpenTcpServer.TabIndex = 0;
        btnOpenTcpServer.Text = "Open TCP Server";
        btnOpenTcpServer.UseVisualStyleBackColor = true;
        btnOpenTcpServer.Click += btnOpenTcpServer_Click;
        // 
        // btnOpenNewTcpClient
        // 
        btnOpenNewTcpClient.Font = new Font("Segoe UI", 11.25F);
        btnOpenNewTcpClient.Location = new Point(12, 88);
        btnOpenNewTcpClient.Name = "btnOpenNewTcpClient";
        btnOpenNewTcpClient.Size = new Size(387, 50);
        btnOpenNewTcpClient.TabIndex = 1;
        btnOpenNewTcpClient.Text = "Open new TCP client";
        btnOpenNewTcpClient.UseVisualStyleBackColor = true;
        btnOpenNewTcpClient.Click += btnOpenNewTcpClient_Click;
        // 
        // Bai03
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(btnOpenNewTcpClient);
        Controls.Add(btnOpenTcpServer);
        Name = "Bai03";
        Text = "Lab3_Bai03";
        ResumeLayout(false);
    }

    #endregion

    private Button btnOpenTcpServer;
    private Button btnOpenNewTcpClient;
}
