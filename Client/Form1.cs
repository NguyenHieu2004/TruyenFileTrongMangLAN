using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Client
{
    public partial class Form1 : Form
    {
        Socket clientSocket;
        string selectedFile = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                clientSocket.Connect(IPAddress.Loopback, 9000);

                Log("Connected to server.");
                btnConnect.Enabled = false;
            }
            catch (Exception ex)
            {
                Log("Error: " + ex.Message);
            }
        }

        private void btnChooseFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedFile = ofd.FileName;
                Log("Selected file: " + selectedFile);
            }
        }

        private void btnSendFile_Click(object sender, EventArgs e)
        {
            if (clientSocket == null || !clientSocket.Connected)
            {
                Log("Not connected to server.");
                return;
            }

            if (string.IsNullOrEmpty(selectedFile))
            {
                Log("No file selected.");
                return;
            }

            try
            {
                byte[] fileData = File.ReadAllBytes(selectedFile);
                int totalBytes = fileData.Length;
                int chunkSize = 4096;
                int sentBytes = 0;

                // Gửi tên file
                string fileName = Path.GetFileName(selectedFile);
                byte[] nameBytes = Encoding.UTF8.GetBytes("FILENAME:" + fileName);
                clientSocket.Send(nameBytes);

                Thread.Sleep(200); // đợi server chuẩn bị

                // Gửi dữ liệu file
                while (sentBytes < totalBytes)
                {
                    int remaining = totalBytes - sentBytes;
                    int size = Math.Min(chunkSize, remaining);
                    clientSocket.Send(fileData, sentBytes, size, SocketFlags.None);
                    sentBytes += size;

                    int percent = (int)((sentBytes / (double)totalBytes) * 100);
                    progressBar1.Value = percent;
                }

                Log("File sent successfully!");
            }
            catch (Exception ex)
            {
                Log("Send error: " + ex.Message);
            }
        }

        void Log(string message)
        {
            if (txtLog.InvokeRequired)
                txtLog.Invoke(new Action(() => txtLog.AppendText(message + Environment.NewLine)));
            else
                txtLog.AppendText(message + Environment.NewLine);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                clientSocket?.Close();
            }
            catch { }
            base.OnFormClosing(e);
        }

        
    }
}
