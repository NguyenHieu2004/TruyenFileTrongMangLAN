using System;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace Client
{
    public partial class RegisterForm : Form
    {
        private Socket clientSocket;

        public RegisterForm(Socket socket)
        {
            InitializeComponent();
            clientSocket = socket;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string email = txtEmail.Text.Trim();
            string dob = dtpBirthDate.Value.ToString("yyyy-MM-dd");

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            string msg = $"REGISTER|{username}|{password}|{email}|{dob}";
            byte[] data = Encoding.UTF8.GetBytes(msg);
            if (clientSocket != null && clientSocket.Connected)
            {
                clientSocket.Send(data);
            }
            else
            {
                MessageBox.Show("Chưa kết nối tới server!");
            }
        }
    }
}
