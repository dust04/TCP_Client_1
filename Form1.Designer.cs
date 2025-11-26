namespace TCP_Client
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            txtIP = new TextBox();
            label2 = new Label();
            txtPort = new TextBox();
            label3 = new Label();
            txtStatus = new TextBox();
            btnConnect = new Button();
            btnDisConnect = new Button();
            label4 = new Label();
            txtUserName = new TextBox();
            richTextBox1 = new RichTextBox();
            listBox1 = new ListBox();
            txtMessage = new TextBox();
            btnSendMessage = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(17, 15);
            label1.TabIndex = 0;
            label1.Text = "IP";
            // 
            // txtIP
            // 
            txtIP.Location = new Point(12, 27);
            txtIP.Name = "txtIP";
            txtIP.Size = new Size(240, 23);
            txtIP.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(258, 9);
            label2.Name = "label2";
            label2.Size = new Size(29, 15);
            label2.TabIndex = 2;
            label2.Text = "Port";
            // 
            // txtPort
            // 
            txtPort.Location = new Point(258, 27);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(126, 23);
            txtPort.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(390, 9);
            label3.Name = "label3";
            label3.Size = new Size(40, 15);
            label3.TabIndex = 4;
            label3.Text = "Status";
            // 
            // txtStatus
            // 
            txtStatus.Location = new Point(390, 27);
            txtStatus.Name = "txtStatus";
            txtStatus.Size = new Size(126, 23);
            txtStatus.TabIndex = 5;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(522, 12);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(80, 38);
            btnConnect.TabIndex = 6;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // btnDisConnect
            // 
            btnDisConnect.Location = new Point(608, 12);
            btnDisConnect.Name = "btnDisConnect";
            btnDisConnect.Size = new Size(80, 38);
            btnDisConnect.TabIndex = 7;
            btnDisConnect.Text = "Disconnect";
            btnDisConnect.UseVisualStyleBackColor = true;
            btnDisConnect.Click += btnDisConnect_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(694, 9);
            label4.Name = "label4";
            label4.Size = new Size(54, 15);
            label4.TabIndex = 8;
            label4.Text = "Client ID";
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(694, 27);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(212, 23);
            txtUserName.TabIndex = 9;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(12, 56);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(676, 394);
            richTextBox1.TabIndex = 10;
            richTextBox1.Text = "";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(694, 56);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(212, 394);
            listBox1.TabIndex = 11;
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(12, 456);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(812, 23);
            txtMessage.TabIndex = 12;
            // 
            // btnSendMessage
            // 
            btnSendMessage.Location = new Point(831, 456);
            btnSendMessage.Name = "btnSendMessage";
            btnSendMessage.Size = new Size(75, 23);
            btnSendMessage.TabIndex = 13;
            btnSendMessage.Text = "Send";
            btnSendMessage.UseVisualStyleBackColor = true;
            btnSendMessage.Click += btnSendMessage_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(913, 493);
            Controls.Add(btnSendMessage);
            Controls.Add(txtMessage);
            Controls.Add(listBox1);
            Controls.Add(richTextBox1);
            Controls.Add(txtUserName);
            Controls.Add(label4);
            Controls.Add(btnDisConnect);
            Controls.Add(btnConnect);
            Controls.Add(txtStatus);
            Controls.Add(label3);
            Controls.Add(txtPort);
            Controls.Add(label2);
            Controls.Add(txtIP);
            Controls.Add(label1);
            Name = "Form1";
            Text = "TCP Client";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtIP;
        private Label label2;
        private TextBox txtPort;
        private Label label3;
        private TextBox txtStatus;
        private Button btnConnect;
        private Button btnDisConnect;
        private Label label4;
        private TextBox txtUserName;
        private RichTextBox richTextBox1;
        private ListBox listBox1;
        private TextBox txtMessage;
        private Button btnSendMessage;
    }
}
