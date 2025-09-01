namespace LinuxMonitoring.Models
{
    public class SystemInfo
    {
        public string Hostname { get; set; } = string.Empty;
        public string OperatingSystem { get; set; } = string.Empty;
        public string KernelVersion { get; set; } = string.Empty;
        public DateTime Uptime { get; set; }
        public string Architecture { get; set; } = string.Empty;
        public int ProcessorCount { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class CpuInfo
    {
        public double UsagePercentage { get; set; }
        public double LoadAverage1Min { get; set; }
        public double LoadAverage5Min { get; set; }
        public double LoadAverage15Min { get; set; }
        public List<CpuCoreInfo> Cores { get; set; } = new();
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class CpuCoreInfo
    {
        public int CoreId { get; set; }
        public double UsagePercentage { get; set; }
    }

    public class MemoryInfo
    {
        public long TotalMemoryMB { get; set; }
        public long UsedMemoryMB { get; set; }
        public long FreeMemoryMB { get; set; }
        public long AvailableMemoryMB { get; set; }
        public long BuffersCacheMB { get; set; }
        public double UsagePercentage { get; set; }
        public SwapInfo Swap { get; set; } = new();
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class SwapInfo
    {
        public long TotalSwapMB { get; set; }
        public long UsedSwapMB { get; set; }
        public long FreeSwapMB { get; set; }
        public double UsagePercentage { get; set; }
    }

    public class DiskInfo
    {
        public string DeviceName { get; set; } = string.Empty;
        public string MountPoint { get; set; } = string.Empty;
        public string FileSystem { get; set; } = string.Empty;
        public long TotalSizeGB { get; set; }
        public long UsedSizeGB { get; set; }
        public long AvailableSizeGB { get; set; }
        public double UsagePercentage { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class ProcessInfo
    {
        public int ProcessId { get; set; }
        public string ProcessName { get; set; } = string.Empty;
        public string User { get; set; } = string.Empty;
        public double CpuPercentage { get; set; }
        public long MemoryUsageMB { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public string Command { get; set; } = string.Empty;
    }

    public class NetworkInfo
    {
        public string InterfaceName { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public long BytesReceived { get; set; }
        public long BytesSent { get; set; }
        public long PacketsReceived { get; set; }
        public long PacketsSent { get; set; }
        public double RxRateMbps { get; set; }
        public double TxRateMbps { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class MonitoringAlert
    {
        public string AlertType { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty; // Info, Warning, Critical
        public double? Value { get; set; }
        public double? Threshold { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
