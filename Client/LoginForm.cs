using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Client
{
    public partial class LoginForm : Form
    {
        private Socket clientSocket;

        public LoginForm()
        {
            InitializeComponent();
            ConnectToServer();
        }

        void ConnectToServer()
        {
            try
            {
                clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                clientSocket.Connect("127.0.0.1", 9000);
                Task.Run(() => ListenServer());
                lblStatus.Text = "Connected to server";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Connect fail: " + ex.Message;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblStatus.Text = "Nhập username/password!";
                return;
            }

            string message = "LOGIN|" + username + "|" + password;
            byte[] data = Encoding.UTF8.GetBytes(message);

            if (clientSocket != null && clientSocket.Connected)
            {
                clientSocket.Send(data);
            }
            else
            {
                lblStatus.Text = "Chưa kết nối server!";
                ConnectToServer();
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm(clientSocket);
            registerForm.ShowDialog();
        }

        void ListenServer()
        {
            try
            {
                while (true)
                {
                    byte[] buffer = new byte[1024];
                    int received = clientSocket.Receive(buffer);
                    if (received == 0) break;

                    string response = Encoding.UTF8.GetString(buffer, 0, received);

                    if (response == "LOGIN_SUCCESS")
                    {
                        this.Invoke((MethodInvoker)delegate
                        {
                            lblStatus.Text = "Login thành công!";
                            this.Hide();
                            Form1 mainForm = new Form1();
                            mainForm.ShowDialog();
                            this.Close();
                        });
                    }
                    else if (response == "LOGIN_FAIL")
                    {
                        this.Invoke((MethodInvoker)delegate
                        {
                            lblStatus.Text = "Sai username hoặc password!";
                        });
                    }
                    else if (response == "REGISTER_SUCCESS")
                    {
                        this.Invoke((MethodInvoker)delegate
                        {
                            MessageBox.Show("Đăng ký thành công! Hãy đăng nhập.");
                        });
                    }
                    else if (response == "REGISTER_FAIL")
                    {
                        this.Invoke((MethodInvoker)delegate
                        {
                            MessageBox.Show("Đăng ký thất bại (tài khoản đã tồn tại).");
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                this.Invoke((MethodInvoker)delegate
                {
                    lblStatus.Text = "Mất kết nối server: " + ex.Message;
                });
            }
        }
    }
}
