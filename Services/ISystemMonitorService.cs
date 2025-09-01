using LinuxMonitoring.Models;

namespace LinuxMonitoring.Services
{
    public interface ISystemMonitorService
    {
        Task<SystemInfo> GetSystemInfoAsync();
        Task<CpuInfo> GetCpuInfoAsync();
        Task<MemoryInfo> GetMemoryInfoAsync();
        Task<List<DiskInfo>> GetDiskInfoAsync();
        Task<List<MonitoringAlert>> CheckSystemAlertsAsync();
    }

    public interface IProcessMonitorService
    {
        Task<List<ProcessInfo>> GetTopProcessesAsync(int count = 10);
        Task<ProcessInfo?> GetProcessByIdAsync(int processId);
        Task<bool> KillProcessAsync(int processId);
    }

    public interface INetworkMonitorService
    {
        Task<List<NetworkInfo>> GetNetworkInterfacesAsync();
        Task<List<NetworkConnection>> GetActiveConnectionsAsync();
    }

    public class NetworkConnection
    {
        public string Protocol { get; set; } = string.Empty;
        public string LocalAddress { get; set; } = string.Empty;
        public string RemoteAddress { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public int ProcessId { get; set; }
        public string ProcessName { get; set; } = string.Empty;
    }
}
