using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace HostMonitorClient
{
    class Program
    {
        private const int PORT = 9000;
        private static string serverIp = "127.0.0.1";
        private static string myFakeIp = "192.168.1.10";

        // Biến trạng thái: Để biết khi nào cần gửi tín hiệu "Alo tôi đây"
        private static bool isDeviceRunning = true;

        private const string CONFIG_SERVER_FILE = "client_config.txt";
        private const string CONFIG_MY_IP_FILE = "my_ip_config.txt";

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            string appName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name ?? "Client";
            Console.Title = "Thiết Bị: " + appName;

            // Tự động sinh IP theo tên Project (Host 1 -> .11)
            try
            {
                char lastChar = appName[appName.Length - 1];
                if (char.IsDigit(lastChar)) myFakeIp = $"192.168.1.1{lastChar}";
            }
            catch { }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"=== {appName.ToUpper()} (GIẢ LẬP THIẾT BỊ) ===");
            Console.ResetColor();

            LoadConfigs();

            Console.WriteLine($"\n[1] IP của thiết bị này: {myFakeIp}");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Nhập IP Mới (hoặc Enter để giữ nguyên): ");
            Console.ResetColor();

            string inputMyIp = Console.ReadLine() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(inputMyIp))
            {
                myFakeIp = inputMyIp.Trim();
                SaveMyIpConfig();
                Console.WriteLine($"=> Đã lưu cấu hình IP: {myFakeIp}");
            }

            Console.WriteLine($"\n[2] Kết nối đến Server: {serverIp}");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Nhập IP Server (Enter để giữ nguyên): ");
            Console.ResetColor();

            string inputServerIp = Console.ReadLine() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(inputServerIp))
            {
                serverIp = inputServerIp.Trim();
                SaveServerConfig();
            }

            Console.WriteLine("\n-----------------------------------");
            Console.WriteLine($"TRẠNG THÁI: {myFakeIp} đang kết nối tới Server {serverIp}...");
            Console.WriteLine("-----------------------------------");

            Task.Run(() => StartHeartbeatLoop());

            Console.WriteLine("Gõ lệnh: START, STOP, STATUS, EXIT");
            while (true)
            {
                Console.Write($"[{appName}] CMD> ");
                string? rawInput = Console.ReadLine();
                string command = rawInput?.Trim().ToUpper() ?? string.Empty;

                if (string.IsNullOrEmpty(command)) continue;
                if (command == "EXIT") break;

                string serverCommand = "";
                switch (command)
                {
                    case "START":
                        isDeviceRunning = true; // Bật lại tim mạch
                        // QUAN TRỌNG: Gửi kèm IP để Server biết bật ai
                        serverCommand = $"CMD:START|{myFakeIp}";
                        break;

                    case "STOP":
                        isDeviceRunning = false; // Ngừng tim mạch (giả lập tắt máy)
                        // QUAN TRỌNG: Gửi kèm IP để Server biết tắt ai
                        serverCommand = $"CMD:STOP|{myFakeIp}";
                        break;

                    case "STATUS":
                        serverCommand = "CMD:STATUS";
                        break;

                    default:
                        Console.WriteLine("Lệnh sai! Hãy thử lại.");
                        continue;
                }

                SendRequest(serverCommand);
            }
        }

        static void StartHeartbeatLoop()
        {
            while (true)
            {
                // Chỉ gửi tín hiệu khi thiết bị đang chạy (Chưa bị bấm STOP)
                if (isDeviceRunning)
                {
                    SendRequest($"CMD:HEARTBEAT|{myFakeIp}", printOutput: false);
                }
                Thread.Sleep(3000);
            }
        }

        static void SendRequest(string message, bool printOutput = true)
        {
            try
            {
                using (TcpClient client = new TcpClient())
                {
                    client.ReceiveTimeout = 2000;
                    client.SendTimeout = 2000;
                    client.Connect(serverIp, PORT);

                    using (NetworkStream stream = client.GetStream())
                    {
                        byte[] data = Encoding.ASCII.GetBytes(message);
                        stream.Write(data, 0, data.Length);

                        if (printOutput || message.Contains("CMD:STATUS"))
                        {
                            byte[] buffer = new byte[1024];
                            int bytesRead = stream.Read(buffer, 0, buffer.Length);
                            string response = Encoding.ASCII.GetString(buffer, 0, bytesRead);
                            if (printOutput) PrintResponse(response);
                        }
                    }
                }
            }
            catch
            {
                if (printOutput) Console.WriteLine($"Lỗi: Không tìm thấy Server tại {serverIp}");
            }
        }

        static void PrintResponse(string response)
        {
            if (response.Contains("OK:HEARTBEAT")) return;
            Console.WriteLine("Server trả lời: " + response);
        }

        static void SaveServerConfig() { try { File.WriteAllText(CONFIG_SERVER_FILE, serverIp); } catch { } }
        static void SaveMyIpConfig() { try { File.WriteAllText(CONFIG_MY_IP_FILE, myFakeIp); } catch { } }
        static void LoadConfigs()
        {
            try { if (File.Exists(CONFIG_SERVER_FILE)) serverIp = File.ReadAllText(CONFIG_SERVER_FILE).Trim(); } catch { }
            try { if (File.Exists(CONFIG_MY_IP_FILE)) myFakeIp = File.ReadAllText(CONFIG_MY_IP_FILE).Trim(); } catch { }
        }
    }
}