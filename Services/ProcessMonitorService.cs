using LinuxMonitoring.Models;
using System.Diagnostics;

namespace LinuxMonitoring.Services
{
    public class ProcessMonitorService : IProcessMonitorService
    {
        public async Task<List<ProcessInfo>> GetTopProcessesAsync(int count = 10)
        {
            var processes = new List<ProcessInfo>();

            // ps 명령어로 프로세스 정보 가져오기
            var psOutput = await ExecuteCommandAsync($"ps aux --sort=-%cpu | head -{count + 1}");
            var lines = psOutput.Split('\n').Skip(1); // 헤더 스킵

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 11)
                {
                    var processInfo = new ProcessInfo
                    {
                        User = parts[0],
                        ProcessId = int.Parse(parts[1]),
                        CpuPercentage = double.Parse(parts[2]),
                        MemoryUsageMB = CalculateMemoryFromPercent(double.Parse(parts[3])),
                        Status = parts[7],
                        Command = string.Join(" ", parts.Skip(10))
                    };

                    // 프로세스 이름 추출
                    processInfo.ProcessName = parts[10].Split('/').Last();

                    processes.Add(processInfo);
                }
            }

            return processes;
        }

        public async Task<ProcessInfo?> GetProcessByIdAsync(int processId)
        {
            try
            {
                var psOutput = await ExecuteCommandAsync($"ps -p {processId} -o user,pid,%cpu,%mem,stat,etime,comm");
                var lines = psOutput.Split('\n');
                if (lines.Length < 2) return null;

                var parts = lines[1].Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 7)
                {
                    return new ProcessInfo
                    {
                        User = parts[0],
                        ProcessId = int.Parse(parts[1]),
                        CpuPercentage = double.Parse(parts[2]),
                        MemoryUsageMB = CalculateMemoryFromPercent(double.Parse(parts[3])),
                        Status = parts[4],
                        ProcessName = parts[6]
                    };
                }
            }
            catch
            {
                return null;
            }

            return null;
        }

        public async Task<bool> KillProcessAsync(int processId)
        {
            try
            {
                var result = await ExecuteCommandAsync($"kill -TERM {processId}");
                return string.IsNullOrEmpty(result); // 성공시 빈 출력
            }
            catch
            {
                return false;
            }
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

        private long CalculateMemoryFromPercent(double percent)
        {
            // 시스템 전체 메모리에서 퍼센트로 계산 (간단화)
            var totalMemoryMB = GC.GetTotalMemory(false) / 1024 / 1024;
            return (long)(totalMemoryMB * percent / 100);
        }
    }
}
