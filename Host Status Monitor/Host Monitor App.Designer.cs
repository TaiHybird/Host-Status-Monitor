namespace HostMonitor
{
    partial class HostMonitorForm
    {
        private System.ComponentModel.IContainer components = null;

        // --- KHAI BÁO CONTROL ---
        private System.Windows.Forms.ListView lvHosts;
        private System.Windows.Forms.ColumnHeader colName;
        private System.Windows.Forms.ColumnHeader colAddress;
        private System.Windows.Forms.ColumnHeader colStatus;
        private System.Windows.Forms.ColumnHeader colLatency;
        private System.Windows.Forms.ColumnHeader colLastCheck;

        private System.Windows.Forms.Panel pnlInput;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Button btnAddHost;
        private System.Windows.Forms.Button btnDeleteHost;
        private System.Windows.Forms.Button btnStartStop;
        private System.Windows.Forms.Label lblNameHint;
        private System.Windows.Forms.Label lblIpHint;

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
            this.components = new System.ComponentModel.Container();
            this.lvHosts = new System.Windows.Forms.ListView();
            this.colName = new System.Windows.Forms.ColumnHeader();
            this.colAddress = new System.Windows.Forms.ColumnHeader();
            this.colStatus = new System.Windows.Forms.ColumnHeader();
            this.colLatency = new System.Windows.Forms.ColumnHeader();
            this.colLastCheck = new System.Windows.Forms.ColumnHeader();
            this.pnlInput = new System.Windows.Forms.Panel();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.btnAddHost = new System.Windows.Forms.Button();
            this.btnDeleteHost = new System.Windows.Forms.Button();
            this.btnStartStop = new System.Windows.Forms.Button();
            this.lblNameHint = new System.Windows.Forms.Label();
            this.lblIpHint = new System.Windows.Forms.Label();

            this.pnlInput.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlInput
            // 
            this.pnlInput.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlInput.Controls.Add(this.lblIpHint);
            this.pnlInput.Controls.Add(this.lblNameHint);
            this.pnlInput.Controls.Add(this.btnStartStop);
            this.pnlInput.Controls.Add(this.btnDeleteHost);
            this.pnlInput.Controls.Add(this.btnAddHost);
            this.pnlInput.Controls.Add(this.txtAddress);
            this.pnlInput.Controls.Add(this.txtName);
            this.pnlInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlInput.Location = new System.Drawing.Point(0, 0);
            this.pnlInput.Size = new System.Drawing.Size(750, 55);
            this.pnlInput.Padding = new System.Windows.Forms.Padding(5);

            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(10, 20);
            this.txtName.Size = new System.Drawing.Size(140, 25);
            this.txtName.PlaceholderText = "VD: Máy chủ Camera";

            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(160, 20);
            this.txtAddress.Size = new System.Drawing.Size(180, 25);
            this.txtAddress.PlaceholderText = "VD: 192.168.1.10";

            // 
            // btnAddHost
            // 
            this.btnAddHost.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
            this.btnAddHost.FlatAppearance.BorderSize = 0;
            this.btnAddHost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddHost.ForeColor = System.Drawing.Color.White;
            this.btnAddHost.Location = new System.Drawing.Point(350, 19);
            this.btnAddHost.Size = new System.Drawing.Size(80, 27);
            this.btnAddHost.Text = "Thêm";
            this.btnAddHost.Click += new System.EventHandler(this.BtnAddHost_Click);

            // 
            // btnDeleteHost
            // 
            this.btnDeleteHost.BackColor = System.Drawing.Color.FromArgb(255, 193, 7);
            this.btnDeleteHost.FlatAppearance.BorderSize = 0;
            this.btnDeleteHost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteHost.ForeColor = System.Drawing.Color.Black;
            this.btnDeleteHost.Location = new System.Drawing.Point(440, 19);
            this.btnDeleteHost.Size = new System.Drawing.Size(80, 27);
            this.btnDeleteHost.Text = "Xóa";
            this.btnDeleteHost.Click += new System.EventHandler(this.BtnDeleteHost_Click);

            // 
            // btnStartStop
            // 
            this.btnStartStop.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnStartStop.FlatAppearance.BorderSize = 0;
            this.btnStartStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartStop.ForeColor = System.Drawing.Color.White;
            this.btnStartStop.Location = new System.Drawing.Point(530, 19);
            this.btnStartStop.Size = new System.Drawing.Size(130, 27);
            this.btnStartStop.Text = "Bắt đầu Giám sát";
            this.btnStartStop.Click += new System.EventHandler(this.BtnStartStop_Click);

            // 
            // Labels
            // 
            this.lblNameHint.Text = "Tên thiết bị / Tên miền:";
            this.lblNameHint.Location = new System.Drawing.Point(10, 3);
            this.lblNameHint.Size = new System.Drawing.Size(140, 15);
            this.lblNameHint.ForeColor = System.Drawing.Color.Gray;
            this.lblNameHint.Font = new System.Drawing.Font("Segoe UI", 8F);

            this.lblIpHint.Text = "IP hoặc Domain:";
            this.lblIpHint.Location = new System.Drawing.Point(160, 3);
            this.lblIpHint.Size = new System.Drawing.Size(180, 15);
            this.lblIpHint.ForeColor = System.Drawing.Color.Gray;
            this.lblIpHint.Font = new System.Drawing.Font("Segoe UI", 8F);

            // 
            // lvHosts
            // 
            this.lvHosts.BackColor = System.Drawing.Color.White;
            this.lvHosts.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colName,
            this.colAddress,
            this.colStatus,
            this.colLatency,
            this.colLastCheck});
            this.lvHosts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvHosts.FullRowSelect = true;
            this.lvHosts.GridLines = true;
            this.lvHosts.View = System.Windows.Forms.View.Details;
            this.lvHosts.Location = new System.Drawing.Point(0, 55);

            // Cấu hình cột
            this.colName.Text = "Tên thiết bị";
            this.colName.Width = 150;
            this.colAddress.Text = "IP / Domain";
            this.colAddress.Width = 150;
            this.colStatus.Text = "Trạng thái";
            this.colStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colStatus.Width = 100;
            this.colLatency.Text = "Ping (ms)";
            this.colLatency.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colLatency.Width = 100;
            this.colLastCheck.Text = "Lần cuối";
            this.colLastCheck.Width = 100;

            // 
            // Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(750, 450);
            this.Controls.Add(this.lvHosts);
            this.Controls.Add(this.pnlInput);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "HostMonitorForm";
            this.Text = "Hệ thống Giám sát Mạng Nội Bộ (LAN Monitor)";
            this.pnlInput.ResumeLayout(false);
            this.pnlInput.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
    }
}