namespace Client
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
            txtLog = new TextBox();
            btnConnect = new Button();
            btnChooseFile = new Button();
            btnSendFile = new Button();
            progressBar1 = new ProgressBar();
            SuspendLayout();
            // 
            // txtLog
            // 
            txtLog.Location = new Point(12, 12);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(460, 200);
            txtLog.TabIndex = 0;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(12, 220);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(120, 30);
            btnConnect.TabIndex = 1;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // btnChooseFile
            // 
            btnChooseFile.Location = new Point(12, 260);
            btnChooseFile.Name = "btnChooseFile";
            btnChooseFile.Size = new Size(120, 30);
            btnChooseFile.TabIndex = 2;
            btnChooseFile.Text = "Choose File";
            btnChooseFile.UseVisualStyleBackColor = true;
            btnChooseFile.Click += btnChooseFile_Click;
            // 
            // btnSendFile
            // 
            btnSendFile.Location = new Point(150, 260);
            btnSendFile.Name = "btnSendFile";
            btnSendFile.Size = new Size(120, 30);
            btnSendFile.TabIndex = 3;
            btnSendFile.Text = "Send File";
            btnSendFile.UseVisualStyleBackColor = true;
            btnSendFile.Click += btnSendFile_Click;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(12, 300);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(460, 23);
            progressBar1.TabIndex = 4;
            // 
            // Form1
            // 
            ClientSize = new Size(484, 341);
            Controls.Add(progressBar1);
            Controls.Add(btnSendFile);
            Controls.Add(btnChooseFile);
            Controls.Add(btnConnect);
            Controls.Add(txtLog);
            Name = "Form1";
            Text = "File Transfer Client";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnChooseFile;
        private System.Windows.Forms.Button btnSendFile;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lblWelcome;

    }
}
