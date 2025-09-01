using LinuxMonitoring.Models;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace LinuxMonitoring.Services
{
    public class NetworkMonitorService : INetworkMonitorService
    {
        public async Task<List<NetworkInfo>> GetNetworkInterfacesAsync()
        {
            var networkInterfaces = new List<NetworkInfo>();

            // 네트워크 인터페이스 정보 가져오기
            var ifconfigOutput = await ExecuteCommandAsync("ip -s addr show");
            var interfaces = ParseNetworkInterfaces(ifconfigOutput);

            return interfaces;
        }

        public async Task<List<NetworkConnection>> GetActiveConnectionsAsync()
        {
            var connections = new List<NetworkConnection>();

            // 활성 연결 정보
            var ssOutput = await ExecuteCommandAsync("ss -tuln");
            var lines = ssOutput.Split('\n').Skip(1);

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 5)
                {
                    connections.Add(new NetworkConnection
                    {
                        Protocol = parts[0],
                        State = parts[1],
                        LocalAddress = parts[4],
                        RemoteAddress = parts.Length > 5 ? parts[5] : "*:*"
                    });
                }
            }

            return connections;
        }

        private List<NetworkInfo> ParseNetworkInterfaces(string ifconfigOutput)
        {
            var interfaces = new List<NetworkInfo>();
            var sections = ifconfigOutput.Split(new[] { "\n\n" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var section in sections)
            {
                var lines = section.Split('\n');
                if (lines.Length == 0) continue;

                var interfaceLine = lines[0];
                var interfaceName = interfaceLine.Split(':')[0].Trim();

                if (interfaceName == "lo") continue; // loopback 인터페이스 제외

                var networkInfo = new NetworkInfo
                {
                    InterfaceName = interfaceName,
                    Status = interfaceLine.Contains("UP") ? "UP" : "DOWN"
                };

                // IP 주소 추출
                foreach (var line in lines)
                {
                    var ipMatch = Regex.Match(line, @"inet (\d+\.\d+\.\d+\.\d+)");
                    if (ipMatch.Success)
                    {
                        networkInfo.IpAddress = ipMatch.Groups[1].Value;
                        break;
                    }
                }

                // 트래픽 통계 (간단화된 버전)
                var statsMatch = Regex.Match(section, @"RX:.*?(\d+).*?TX:.*?(\d+)", RegexOptions.Singleline);
                if (statsMatch.Success)
                {
                    long bytesReceived;
                    long bytesSent;
                    long.TryParse(statsMatch.Groups[1].Value, out bytesReceived);
                    long.TryParse(statsMatch.Groups[2].Value, out bytesSent);
                    networkInfo.BytesReceived = bytesReceived;
                    networkInfo.BytesSent = bytesSent;
                }

                interfaces.Add(networkInfo);
            }

            return interfaces;
        }

        private async Task<string> ExecuteCommandAsync(string command)
        {
            using var process = new Process();
            process.StartInfo.FileName = "/bin/bash";
            process.StartInfo.Arguments = $"-c \"{command}\"";
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;

            process.Start();
            var output = await process.StandardOutput.ReadToEndAsync();
            await process.WaitForExitAsync();

            return output.Trim();
        }
    }
}
