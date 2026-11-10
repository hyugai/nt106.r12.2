namespace lab03.forms;

partial class TcpClientFormBai04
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
        lvwMessages = new ListView();
        txtName = new TextBox();
        lblName = new Label();
        lblMessage = new Label();
        txtMessage = new TextBox();
        btnSend = new Button();
        SuspendLayout();
        // 
        // lvwMessages
        // 
        lvwMessages.Location = new Point(12, 12);
        lvwMessages.Name = "lvwMessages";
        lvwMessages.Size = new Size(776, 242);
        lvwMessages.TabIndex = 0;
        lvwMessages.View = View.Details;
        lvwMessages.HeaderStyle = ColumnHeaderStyle.None;
        lvwMessages.FullRowSelect = true;
        lvwMessages.UseCompatibleStateImageBehavior = false;
        // 
        // txtName
        // 
        txtName.Location = new Point(12, 275);
        txtName.Name = "txtName";
        txtName.Size = new Size(171, 23);
        txtName.TabIndex = 1;
        // 
        // lblName
        // 
        lblName.AutoSize = true;
        lblName.Location = new Point(12, 257);
        lblName.Name = "lblName";
        lblName.Size = new Size(66, 15);
        lblName.TabIndex = 2;
        lblName.Text = "Your Name";
        // 
        // lblMessage
        // 
        lblMessage.AutoSize = true;
        lblMessage.Location = new Point(12, 301);
        lblMessage.Name = "lblMessage";
        lblMessage.Size = new Size(53, 15);
        lblMessage.TabIndex = 4;
        lblMessage.Text = "Message";
        // 
        // txtMessage
        // 
        txtMessage.Location = new Point(12, 319);
        txtMessage.Name = "txtMessage";
        txtMessage.Size = new Size(225, 23);
        txtMessage.TabIndex = 3;
        // 
        // btnSend
        // 
        btnSend.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnSend.Location = new Point(258, 312);
        btnSend.Name = "btnSend";
        btnSend.Size = new Size(100, 33);
        btnSend.TabIndex = 5;
        btnSend.Text = "Send";
        btnSend.UseVisualStyleBackColor = true;
        btnSend.Click += btnSend_Click;
        // 
        // TcpClientFormBai04
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(btnSend);
        Controls.Add(lblMessage);
        Controls.Add(txtMessage);
        Controls.Add(lblName);
        Controls.Add(txtName);
        Controls.Add(lvwMessages);
        Name = "TcpClientFormBai04";
        Text = "TCP Client";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private ListView lvwMessages;
    private TextBox txtName;
    private Label lblName;
    private Label lblMessage;
    private TextBox txtMessage;
    private Button btnSend;
}

