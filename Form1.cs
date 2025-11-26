using System;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace TCP_Client
{
    public partial class Form1 : Form
    {
        TcpClient clientSocket = new TcpClient();
        NetworkStream stream = default(NetworkStream);
        string message = string.Empty;
        private int PORT = 5000;
        private string USER_NAME = string.Empty;
        private static string CONNECT_STATUS = "DISCONNECT";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitForm();
            this.Text = "Client";
            txtIP.Text = "TCP Server의 IP 입력";
            txtPort.Text = PORT.ToString();
            txtUserName.Text = GetPID();
            txtStatus.Text = "대기중...";
        }

        private void InitForm()
        {
            txtIP.Text = "";
            txtPort.Text = "";
            txtMessage.Text = "";
            richTextBox1.Text = "";
            listBox1.Items.Clear();
        }

        private string GetPID()
        {
            Process currentProcess = Process.GetCurrentProcess();
            return currentProcess.Id.ToString();
        }

        private void DisConnect()
        {
            try
            {
                if (stream != null && clientSocket != null)
                {
                    byte[] buffer = Encoding.Unicode.GetBytes("LeaveChat$");
                    stream.Write(buffer, 0, buffer.Length);
                    stream.Flush();
                }
            }
            catch { }

            try
            {
                stream?.Close();
                clientSocket?.Close();
            }
            catch { }

            stream = null;
            clientSocket = null;
        }

        private void Connect()
        {
            clientSocket.Connect(
                txtIP.Text.Trim(),
                int.Parse(txtPort.Text.Trim())
            );
            stream = clientSocket.GetStream();
        }

        private void GetMessage()
        {
            try
            {
                while (true)
                {
                    stream = clientSocket.GetStream();
                    byte[] buffer = new byte[1024];
                    int bytes = stream.Read(buffer, 0, buffer.Length);

                    if (bytes <= 0)
                        continue;

                    string msg = Encoding.Unicode.GetString(buffer, 0, bytes);
                    DisplayText(msg);
                }
            }
            catch
            {
                DisplayText("서버와의 연결이 끊어졌습니다.");
            }
        }

        private void btnSendMessage_Click(object sender, EventArgs e)
        {
            txtMessage.Focus();
            byte[] buffer = Encoding.Unicode.GetBytes(txtMessage.Text + "$");
            stream.Write(buffer, 0, buffer.Length);
            stream.Flush();

            txtMessage.Text = "";
        }

        private void btnDisConnect_Click(object sender, EventArgs e)
        {
            if (CONNECT_STATUS.Equals("DISCONNECT"))
            {
                MessageBox.Show("연결된 상태가 아닙니다.");
                return;
            }
            else if (CONNECT_STATUS.Equals("CONNECT"))
            {
                DisConnect();
                txtStatus.Text = "대기중...";
                CONNECT_STATUS = "DISCONNECT";
                return;
            }
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                Connect();

                message = "채팅 서버에 연결 되었습니다.";
                DisplayText(message);

                USER_NAME = txtUserName.Text.Trim();
                txtStatus.Text = "연결됨";
                CONNECT_STATUS = "CONNECT";

                byte[] buffer = Encoding.Unicode.GetBytes(USER_NAME + "$");
                stream.Write(buffer, 0, buffer.Length);
                stream.Flush();

                Thread t_handler = new Thread(GetMessage);
                t_handler.IsBackground = true;
                t_handler.Start();
            }
            catch
            {
                MessageBox.Show("서버가 실행중이 아닙니다.", "연결 실패!");
                return;
            }
        }

        private void txtMessage_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnSendMessage_Click(this, e);
        }

        private void DisplayText(string text)
        {
            richTextBox1.Invoke((MethodInvoker)delegate { richTextBox1.AppendText(text + "\r\n"); });
            richTextBox1.Invoke((MethodInvoker)delegate { richTextBox1.ScrollToCaret(); });
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DisConnect();
            Application.ExitThread();
            Environment.Exit(0);
        }
    }
}
