using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.NetworkInformation;

namespace HostMonitor
{
    // --- SERVER MONITOR: Logic Bật/Tắt riêng lẻ hoàn chỉnh ---
    public partial class HostMonitorForm : Form
    {
        private List<HostInfo> hosts = new List<HostInfo>();

        private TcpListener tcpServer = null!;
        private Thread serverThread = null!;
        private System.Windows.Forms.Timer monitoringTimer;
        private string dataFilePath = "danh_sach_host.txt";
        private const int PORT = 9000;

        private Dictionary<string, DateTime> activeClients = new Dictionary<string, DateTime>();

        public HostMonitorForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            monitoringTimer = new System.Windows.Forms.Timer();
            monitoringTimer.Interval = 1000;
            monitoringTimer.Tick += MonitoringTimer_Tick;

            if (!this.DesignMode)
            {
                LoadHostsFromFile();
                UpdateListView();
                StartTcpServer();
                monitoringTimer.Start(); // Server luôn chạy để lắng nghe
                btnStartStop.Visible = false; // Ẩn nút tổng
            }
        }

        // --- SỰ KIỆN NÚT BẤM ---
        private void BtnAddHost_Click(object? sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string address = txtAddress.Text.Trim();

            if (string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(address)) name = address;

            if (!string.IsNullOrEmpty(address))
            {
                foreach (var h in hosts)
                {
                    if (h.Address.ToLower() == address.ToLower())
                    {
                        MessageBox.Show($"Địa chỉ '{address}' đã có trong bảng rồi!", "Đã tồn tại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                hosts.Add(new HostInfo(name, address));
                SaveHostsToFile();
                txtName.Clear();
                txtAddress.Clear();
                txtName.Focus();
                RedrawListView();
            }
            else MessageBox.Show("Vui lòng nhập địa chỉ IP!", "Thiếu thông tin");
        }

        private void BtnDeleteHost_Click(object? sender, EventArgs e)
        {
            if (lvHosts.SelectedIndices.Count > 0)
            {
                var confirm = MessageBox.Show("Bạn có chắc muốn xóa thiết bị này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    for (int i = lvHosts.SelectedIndices.Count - 1; i >= 0; i--)
                    {
                        int index = lvHosts.SelectedIndices[i];
                        if (index < hosts.Count) hosts.RemoveAt(index);
                    }
                    SaveHostsToFile();
                    RedrawListView();
                }
            }
            else MessageBox.Show("Vui lòng chọn dòng cần xóa!", "Thông báo");
        }

        private void BtnStartStop_Click(object? sender, EventArgs e)
        {
            // Nút này không dùng nữa, hoặc để làm nút Reset
        }

        // --- LOGIC MONITORING ---
        private void MonitoringTimer_Tick(object? sender, EventArgs e)
        {
            foreach (var host in hosts)
            {
                // ƯU TIÊN 1: Kiểm tra xem Host có bị tắt chủ động không
                if (host.IsActive == false)
                {
                    host.Status = "Stopped";
                    host.StatusColor = Color.Orange; // Màu cam báo hiệu đã dừng
                    host.LatencyMs = 0;
                }
                // ƯU TIÊN 2: Nếu đang bật -> Kiểm tra tín hiệu mạng
                else
                {
                    if (IsFakeClientActive(host.Address))
                    {
                        host.Status = "Online";
                        host.LatencyMs = 1;
                        host.StatusColor = Color.FromArgb(40, 167, 69); // Xanh
                    }
                    else
                    {
                        host.Status = "Not Found";
                        host.LatencyMs = 0;
                        host.StatusColor = Color.Gray;
                    }
                }
            }
            UpdateListView();
        }

        private bool IsFakeClientActive(string ip)
        {
            if (activeClients.ContainsKey(ip))
            {
                if ((DateTime.Now - activeClients[ip]).TotalSeconds < 5) return true;
            }
            return false;
        }

        // --- HÀM CẬP NHẬT GIAO DIỆN ---
        private void UpdateListView()
        {
            if (lvHosts.InvokeRequired) { lvHosts.Invoke(new MethodInvoker(UpdateListView)); return; }
            if (lvHosts.Items.Count != hosts.Count) { RedrawListView(); return; }

            lvHosts.BeginUpdate();
            for (int i = 0; i < hosts.Count; i++)
            {
                var host = hosts[i];
                var item = lvHosts.Items[i];

                item.SubItems[0].Text = host.Name;
                item.SubItems[1].Text = host.Address;
                item.SubItems[2].Text = host.Status;

                if (host.Status == "Online") item.SubItems[3].Text = "< 1 ms";
                else item.SubItems[3].Text = "-";

                // --- CẬP NHẬT THỜI GIAN LIÊN TỤC ---
                // Luôn cập nhật giờ hiện tại mỗi khi Timer tick (1 giây/lần)
                item.SubItems[4].Text = DateTime.Now.ToString("HH:mm:ss");

                item.BackColor = host.StatusColor.Equals(Color.Gray) ? Color.White : host.StatusColor;

                if (host.StatusColor.Equals(Color.Gray) || host.Status == "Not Found" || host.Status == "Stopped")
                {
                    item.ForeColor = (host.Status == "Not Found") ? Color.Red :
                                     (host.Status == "Stopped") ? Color.DarkRed : Color.DimGray;
                }
                else
                {
                    item.ForeColor = Color.White;
                }
            }
            lvHosts.EndUpdate();
        }

        private void RedrawListView()
        {
            if (lvHosts.InvokeRequired) { lvHosts.Invoke(new MethodInvoker(RedrawListView)); return; }
            lvHosts.BeginUpdate();
            lvHosts.Items.Clear();
            foreach (var host in hosts)
            {
                var item = new ListViewItem(host.Name);
                item.SubItems.Add(host.Address);
                item.SubItems.Add(host.Status);
                item.SubItems.Add("-");
                item.SubItems.Add(DateTime.Now.ToString("HH:mm:ss"));
                lvHosts.Items.Add(item);
            }
            lvHosts.EndUpdate();
            UpdateListView();
        }

        // --- XỬ LÝ LỆNH TỪ CLIENT ---
        private void HandleClient(TcpClient client)
        {
            try
            {
                NetworkStream stream = client.GetStream();
                byte[] buffer = new byte[1024];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                string request = Encoding.ASCII.GetString(buffer, 0, bytesRead).Trim();
                string response = "ERROR";

                string[] parts = request.Split('|');
                string command = parts[0];
                string paramIp = parts.Length > 1 ? parts[1] : "";

                this.Invoke((MethodInvoker)delegate
                {
                    // 1. HEARTBEAT
                    if (command == "CMD:HEARTBEAT" && !string.IsNullOrEmpty(paramIp))
                    {
                        activeClients[paramIp] = DateTime.Now;
                        response = "OK:HEARTBEAT_RECEIVED";
                    }
                    // 2. START RIÊNG LẺ
                    else if (command == "CMD:START" && !string.IsNullOrEmpty(paramIp))
                    {
                        var targetHost = hosts.Find(h => h.Address == paramIp);
                        if (targetHost != null)
                        {
                            targetHost.IsActive = true;
                            response = $"OK:STARTED_{paramIp}";
                            UpdateListView(); // Cập nhật ngay
                        }
                        else response = "ERROR:HOST_NOT_FOUND_IN_LIST";
                    }
                    // 3. STOP RIÊNG LẺ
                    else if (command == "CMD:STOP" && !string.IsNullOrEmpty(paramIp))
                    {
                        var targetHost = hosts.Find(h => h.Address == paramIp);
                        if (targetHost != null)
                        {
                            targetHost.IsActive = false;
                            response = $"OK:STOPPED_{paramIp}";
                            UpdateListView(); // Cập nhật ngay
                        }
                        else response = "ERROR:HOST_NOT_FOUND_IN_LIST";
                    }
                    else if (request == "CMD:STATUS") response = "STATUS:RUNNING";
                });

                byte[] responseBytes = Encoding.ASCII.GetBytes(response);
                stream.Write(responseBytes, 0, responseBytes.Length);
            }
            catch { }
            finally { client.Close(); }
        }

        // --- CÁC HÀM HỖ TRỢ KHÁC (File, Server Start...) ---
        private void SaveHostsToFile()
        {
            try { using (StreamWriter w = new StreamWriter(dataFilePath)) foreach (var h in hosts) w.WriteLine($"{h.Name}|{h.Address}"); } catch { }
        }
        private void LoadHostsFromFile()
        {
            if (!File.Exists(dataFilePath)) return;
            try { hosts.Clear(); foreach (string l in File.ReadAllLines(dataFilePath)) { if (string.IsNullOrWhiteSpace(l)) continue; string[] p = l.Split('|'); if (p.Length >= 2) hosts.Add(new HostInfo(p[0], p[1])); else hosts.Add(new HostInfo(p[0], p[0])); } } catch { }
        }
        private void StartTcpServer()
        {
            try { tcpServer = new TcpListener(IPAddress.Any, PORT); tcpServer.Start(); serverThread = new Thread(ServerLoop); serverThread.IsBackground = true; serverThread.Start(); }
            catch (Exception ex) { MessageBox.Show("Lỗi Server: " + ex.Message); }
        }
        private void ServerLoop()
        {
            while (true) { try { TcpClient client = tcpServer.AcceptTcpClient(); Task.Run(() => HandleClient(client)); } catch { break; } }
        }
        protected override void OnFormClosing(FormClosingEventArgs e) { base.OnFormClosing(e); if (!this.DesignMode) SaveHostsToFile(); try { tcpServer?.Stop(); } catch { } }
    }

    public class HostInfo
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string Status { get; set; } = "Wait";
        public long LatencyMs { get; set; } = 0;
        public Color StatusColor { get; set; } = Color.Gray;
        public bool IsActive { get; set; } = true; // Cờ bật/tắt riêng
        public HostInfo(string name, string address) { Name = name; Address = address; }
    }
}