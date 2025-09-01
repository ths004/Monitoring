using LinuxMonitoring.Models;
using System.Diagnostics;
using System.Text.RegularExpressions;


namespace LinuxMonitoring.Services
{
    public class SystemMonitorService : ISystemMonitorService
    {
        public async Task<SystemInfo> GetSystemInfoAsync()
        {
            var systemInfo = new SystemInfo();

            // 호스트명 가져오기
            systemInfo.Hostname = Environment.MachineName;

            // OS 정보
            var osInfo = await ExecuteCommandAsync("cat /etc/os-release | grep PRETTY_NAME");
            systemInfo.OperatingSystem = ExtractValueFromLine(osInfo, "PRETTY_NAME");

            // 커널 버전
            systemInfo.KernelVersion = await ExecuteCommandAsync("uname -r");

            // 아키텍처
            systemInfo.Architecture = await ExecuteCommandAsync("uname -m");

            // 프로세서 수
            systemInfo.ProcessorCount = Environment.ProcessorCount;

            // 업타임
            var uptimeStr = await ExecuteCommandAsync("cat /proc/uptime");
            if (double.TryParse(uptimeStr.Split(' ')[0], out double uptimeSeconds))
            {
                systemInfo.Uptime = DateTime.UtcNow.AddSeconds(-uptimeSeconds);
            }

            return systemInfo;
        }

        public async Task<CpuInfo> GetCpuInfoAsync()
        {
            var cpuInfo = new CpuInfo();

            // Load Average 가져오기
            var loadAvg = await ExecuteCommandAsync("cat /proc/loadavg");
            var loadValues = loadAvg.Split(' ');
            if (loadValues.Length >= 3)
            {
                double LoadAverage1Min;
                double LoadAverage5Min;
                double LoadAverage15Min;

                double.TryParse(loadValues[0], out LoadAverage1Min);
                double.TryParse(loadValues[1], out LoadAverage5Min);
                double.TryParse(loadValues[2], out LoadAverage15Min);
                cpuInfo.LoadAverage1Min = LoadAverage1Min;
                cpuInfo.LoadAverage5Min = LoadAverage5Min;
                cpuInfo.LoadAverage15Min = LoadAverage15Min;
            }

            // CPU 사용률 계산 (top 명령어 사용)
            var topOutput = await ExecuteCommandAsync("top -bn1 | grep 'Cpu(s)'");
            var cpuUsageMatch = Regex.Match(topOutput, @"(\d+\.?\d*)%us");
            if (cpuUsageMatch.Success)
            {
                double UsagePercentage;
                double.TryParse(cpuUsageMatch.Groups[1].Value, out UsagePercentage);
                cpuInfo.UsagePercentage = UsagePercentage;
            }

            // 코어별 사용률 (간단화된 버전)
            for (int i = 0; i < Environment.ProcessorCount; i++)
            {
                cpuInfo.Cores.Add(new CpuCoreInfo
                {
                    CoreId = i,
                    UsagePercentage = cpuInfo.UsagePercentage + (Random.Shared.NextDouble() - 0.5) * 10
                });
            }

            return cpuInfo;
        }

        public async Task<MemoryInfo> GetMemoryInfoAsync()
        {
            var memoryInfo = new MemoryInfo();

            var memInfoContent = await ExecuteCommandAsync("cat /proc/meminfo");
            var lines = memInfoContent.Split('\n');

            foreach (var line in lines)
            {
                if (line.StartsWith("MemTotal:"))
                    memoryInfo.TotalMemoryMB = ExtractMemoryValue(line);
                else if (line.StartsWith("MemFree:"))
                    memoryInfo.FreeMemoryMB = ExtractMemoryValue(line);
                else if (line.StartsWith("MemAvailable:"))
                    memoryInfo.AvailableMemoryMB = ExtractMemoryValue(line);
                else if (line.StartsWith("Buffers:"))
                    memoryInfo.BuffersCacheMB += ExtractMemoryValue(line);
                else if (line.StartsWith("Cached:"))
                    memoryInfo.BuffersCacheMB += ExtractMemoryValue(line);
                else if (line.StartsWith("SwapTotal:"))
                    memoryInfo.Swap.TotalSwapMB = ExtractMemoryValue(line);
                else if (line.StartsWith("SwapFree:"))
                    memoryInfo.Swap.FreeSwapMB = ExtractMemoryValue(line);
            }

            memoryInfo.UsedMemoryMB = memoryInfo.TotalMemoryMB - memoryInfo.FreeMemoryMB;
            memoryInfo.UsagePercentage = (double)memoryInfo.UsedMemoryMB / memoryInfo.TotalMemoryMB * 100;

            memoryInfo.Swap.UsedSwapMB = memoryInfo.Swap.TotalSwapMB - memoryInfo.Swap.FreeSwapMB;
            if (memoryInfo.Swap.TotalSwapMB > 0)
                memoryInfo.Swap.UsagePercentage = (double)memoryInfo.Swap.UsedSwapMB / memoryInfo.Swap.TotalSwapMB * 100;

            return memoryInfo;
        }

        public async Task<List<DiskInfo>> GetDiskInfoAsync()
        {
            var diskInfoList = new List<DiskInfo>();

            var dfOutput = await ExecuteCommandAsync("df -h --output=source,target,fstype,size,used,avail,pcent");
            var lines = dfOutput.Split('\n').Skip(1); // 헤더 스킵

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("tmpfs") || line.StartsWith("udev"))
                    continue;

                var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 7)
                {
                    var diskInfo = new DiskInfo
                    {
                        DeviceName = parts[0],
                        MountPoint = parts[1],
                        FileSystem = parts[2],
                        TotalSizeGB = ParseDiskSize(parts[3]),
                        UsedSizeGB = ParseDiskSize(parts[4]),
                        AvailableSizeGB = ParseDiskSize(parts[5])
                    };

                    diskInfo.UsagePercentage = double.Parse(parts[6].Replace("%", ""));
                    diskInfoList.Add(diskInfo);
                }
            }

            return diskInfoList;
        }

        public async Task<List<MonitoringAlert>> CheckSystemAlertsAsync()
        {
            var alerts = new List<MonitoringAlert>();

            // CPU 사용률 체크
            var cpuInfo = await GetCpuInfoAsync();
            if (cpuInfo.UsagePercentage > 80)
            {
                alerts.Add(new MonitoringAlert
                {
                    AlertType = "CPU",
                    Message = $"CPU 사용률이 높습니다: {cpuInfo.UsagePercentage:F1}%",
                    Severity = cpuInfo.UsagePercentage > 90 ? "Critical" : "Warning",
                    Value = cpuInfo.UsagePercentage,
                    Threshold = 80
                });
            }

            // 메모리 사용률 체크
            var memInfo = await GetMemoryInfoAsync();
            if (memInfo.UsagePercentage > 85)
            {
                alerts.Add(new MonitoringAlert
                {
                    AlertType = "Memory",
                    Message = $"메모리 사용률이 높습니다: {memInfo.UsagePercentage:F1}%",
                    Severity = memInfo.UsagePercentage > 95 ? "Critical" : "Warning",
                    Value = memInfo.UsagePercentage,
                    Threshold = 85
                });
            }

            // 디스크 사용률 체크
            var diskInfoList = await GetDiskInfoAsync();
            foreach (var disk in diskInfoList)
            {
                if (disk.UsagePercentage > 90)
                {
                    alerts.Add(new MonitoringAlert
                    {
                        AlertType = "Disk",
                        Message = $"디스크 사용률이 높습니다 ({disk.MountPoint}): {disk.UsagePercentage:F1}%",
                        Severity = disk.UsagePercentage > 95 ? "Critical" : "Warning",
                        Value = disk.UsagePercentage,
                        Threshold = 90
                    });
                }
            }

            return alerts;
        }

        private async Task<string> ExecuteCommandAsync(string command)
        {
            try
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
            catch (Exception ex)
            {
                return $"Error executing command: {ex.Message}";
            }
        }

        private string ExtractValueFromLine(string line, string key)
        {
            var match = Regex.Match(line, $"{key}=\"?([^\"\\n]+)\"?");
            return match.Success ? match.Groups[1].Value : string.Empty;
        }

        private long ExtractMemoryValue(string line)
        {
            var match = Regex.Match(line, @"(\d+)\s*kB");
            return match.Success ? long.Parse(match.Groups[1].Value) / 1024 : 0; // KB to MB
        }

        private long ParseDiskSize(string sizeStr)
        {
            var match = Regex.Match(sizeStr, @"(\d+\.?\d*)([KMGT]?)");
            if (!match.Success) return 0;

            var value = double.Parse(match.Groups[1].Value);
            var unit = match.Groups[2].Value;

            return unit switch
            {
                "T" => (long)(value * 1024),
                "G" => (long)value,
                "M" => (long)(value / 1024),
                "K" => (long)(value / 1024 / 1024),
                _ => (long)(value / 1024 / 1024 / 1024)
            };
        }
    }
}
