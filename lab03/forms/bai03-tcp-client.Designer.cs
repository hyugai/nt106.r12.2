namespace template.forms;

partial class TcpClientForm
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
        btnSendMessage = new Button();
        txtMessage = new RichTextBox();
        btnConnect = new Button();
        SuspendLayout();
        // 
        // btnSendMessage
        // 
        btnSendMessage.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnSendMessage.Location = new Point(12, 12);
        btnSendMessage.Name = "btnSendMessage";
        btnSendMessage.Size = new Size(128, 40);
        btnSendMessage.TabIndex = 0;
        btnSendMessage.Text = "Send message";
        btnSendMessage.UseVisualStyleBackColor = true;
        btnSendMessage.Click += btnSendMessage_Click;
        // 
        // txtMessage
        // 
        txtMessage.Location = new Point(12, 58);
        txtMessage.Name = "txtMessage";
        txtMessage.Size = new Size(776, 380);
        txtMessage.TabIndex = 1;
        txtMessage.Text = "";
        // 
        // btnConnect
        // 
        btnConnect.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnConnect.Location = new Point(146, 12);
        btnConnect.Name = "btnConnect";
        btnConnect.Size = new Size(128, 40);
        btnConnect.TabIndex = 2;
        btnConnect.Text = "Connect";
        btnConnect.UseVisualStyleBackColor = true;
        btnConnect.Click += btnConnect_Click;
        // 
        // TcpClientForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(btnConnect);
        Controls.Add(txtMessage);
        Controls.Add(btnSendMessage);
        Name = "TcpClientForm";
        Text = "TCP Client";
        ResumeLayout(false);
    }

    #endregion

    private Button btnSendMessage;
    private RichTextBox txtMessage;
    private Button btnConnect;
}


