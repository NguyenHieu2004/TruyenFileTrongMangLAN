using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Server
{
    public partial class Form1 : Form
    {
        private Socket serverSocket;
        private List<Socket> clientSockets = new List<Socket>();
        private readonly object clientLock = new object();
        private bool isRunning = false;
        private const int PORT = 9000;

        public Form1()
        {
            InitializeComponent();
        }

        private string saveFolder = "";

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (isRunning) return;

            try
            {
                serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                serverSocket.Bind(new IPEndPoint(IPAddress.Any, PORT));
                serverSocket.Listen(100);
                isRunning = true;

                Thread acceptThread = new Thread(AcceptClients) { IsBackground = true };
                acceptThread.Start();

                Log($"Server started on port {PORT}...");
                btnStart.Enabled = false;
            }
            catch (Exception ex)
            {
                Log("Start server error: " + ex.Message);
            }
        }

        private void AcceptClients()
        {
            while (isRunning)
            {
                try
                {
                    var client = serverSocket.Accept();
                    lock (clientLock) clientSockets.Add(client);

                    string endpoint = client.RemoteEndPoint?.ToString() ?? "unknown";
                    Log($"Client connected: {endpoint}");

                    Thread t = new Thread(() => HandleClient(client)) { IsBackground = true };
                    t.Start();
                }
                catch (Exception ex)
                {
                    Log("Accept error: " + ex.Message);
                }
            }
        }

        void HandleClient(Socket client)
        {
            try
            {
                byte[] buffer = new byte[2048];
                while (true)
                {
                    int received = client.Receive(buffer);
                    if (received == 0) break;

                    string msg = Encoding.UTF8.GetString(buffer, 0, received);
                    Log("Received: " + msg);

                    if (msg.StartsWith("LOGIN|"))
                    {
                        string[] parts = msg.Split('|');
                        string user = parts[1];
                        string pass = parts[2];

                        if (CheckLoginFromDB(user, pass))
                        {
                            client.Send(Encoding.UTF8.GetBytes("LOGIN_SUCCESS"));
                            UpdateLastLogin(user);
                            Log("User " + user + " login OK");
                        }
                        else
                        {
                            client.Send(Encoding.UTF8.GetBytes("LOGIN_FAIL"));
                            Log("User " + user + " login FAIL");
                        }
                    }
                    else if (msg.StartsWith("REGISTER|"))
                    {
                        string[] parts = msg.Split('|');
                        string user = parts[1];
                        string pass = parts[2];
                        string email = parts[3];
                        string dob = parts[4];

                        if (InsertUserToDB(user, pass, email, dob))
                        {
                            client.Send(Encoding.UTF8.GetBytes("REGISTER_SUCCESS"));
                            Log("User " + user + " registered OK");
                        }
                        else
                        {
                            client.Send(Encoding.UTF8.GetBytes("REGISTER_FAIL"));
                            Log("User " + user + " register FAIL");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log("Client error: " + ex.Message);
            }
        }

        bool CheckLoginFromDB(string username, string password)
        {
            try
            {
                string connStr = "Server=localhost;Database=BaoCao;User Id=sa;Password=123;";
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string sql = "SELECT COUNT(*) FROM Users WHERE Username=@u AND Password=@p";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@p", password);

                        int count = (int)cmd.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Log("DB error: " + ex.Message);
                return false;
            }
        }

        bool InsertUserToDB(string username, string password, string email, string dob)
        {
            try
            {
                string connStr = "Server=localhost;Database=BaoCao;User Id=sa;Password=123;";
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string checkSql = "SELECT COUNT(*) FROM Users WHERE Username=@u";
                    using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@u", username);
                        int exists = (int)checkCmd.ExecuteScalar();
                        if (exists > 0) return false;
                    }

                    string sql = "INSERT INTO Users (Username, Password, Email, BirthDate) VALUES (@u, @p, @e, @d)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@p", password);
                        cmd.Parameters.AddWithValue("@e", email);
                        cmd.Parameters.AddWithValue("@d", DateTime.Parse(dob));
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Log("Register DB error: " + ex.Message);
                return false;
            }
        }

        void UpdateLastLogin(string username)
        {
            try
            {
                string connStr = "Server=localhost;Database=BaoCao;User Id=sa;Password=123;";
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string sql = "UPDATE Users SET LastLogin = GETDATE() WHERE Username=@u";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Log("Update error: " + ex.Message);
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
            isRunning = false;
            try
            {
                foreach (var c in clientSockets)
                {
                    c.Close();
                }
                serverSocket?.Close();
            }
            catch { }
            base.OnFormClosing(e);
        }
    }
}
