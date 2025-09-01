using LinuxMonitoring.Models;
using LinuxMonitoring.Services;
using Microsoft.AspNetCore.Mvc;

namespace LinuxMonitoring.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MonitoringController : ControllerBase
    {
        private readonly ISystemMonitorService _systemMonitorService;
        private readonly IProcessMonitorService _processMonitorService;
        private readonly INetworkMonitorService _networkMonitorService;

        public MonitoringController(
            ISystemMonitorService systemMonitorService,
            IProcessMonitorService processMonitorService,
            INetworkMonitorService networkMonitorService)
        {
            _systemMonitorService = systemMonitorService;
            _processMonitorService = processMonitorService;
            _networkMonitorService = networkMonitorService;
        }

        /// <summary>
        /// 실시간 대시보드용 전체 시스템 정보
        /// </summary>
        [HttpGet("dashboard")]
        public async Task<ActionResult> GetDashboardData()
        {
            try
            {
                var tasks = new List<Task>
                {
                    _systemMonitorService.GetSystemInfoAsync(),
                    _systemMonitorService.GetCpuInfoAsync(),
                    _systemMonitorService.GetMemoryInfoAsync(),
                    _systemMonitorService.GetDiskInfoAsync(),
                    _processMonitorService.GetTopProcessesAsync(5),
                    _networkMonitorService.GetNetworkInterfacesAsync(),
                    _systemMonitorService.CheckSystemAlertsAsync()
                };

                await Task.WhenAll(tasks);

                var dashboardData = new
                {
                    SystemInfo = ((Task<SystemInfo>)tasks[0]).Result,
                    CpuInfo = ((Task<CpuInfo>)tasks[1]).Result,
                    MemoryInfo = ((Task<MemoryInfo>)tasks[2]).Result,
                    DiskInfo = ((Task<List<DiskInfo>>)tasks[3]).Result,
                    TopProcesses = ((Task<List<ProcessInfo>>)tasks[4]).Result,
                    NetworkInterfaces = ((Task<List<NetworkInfo>>)tasks[5]).Result,
                    Alerts = ((Task<List<MonitoringAlert>>)tasks[6]).Result,
                    LastUpdated = DateTime.UtcNow
                };

                return Ok(dashboardData);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "대시보드 데이터 조회 실패", error = ex.Message });
            }
        }

        /// <summary>
        /// 시스템 성능 메트릭 (차트용)
        /// </summary>
        [HttpGet("metrics")]
        public async Task<ActionResult> GetSystemMetrics()
        {
            try
            {
                var cpuInfo = await _systemMonitorService.GetCpuInfoAsync();
                var memoryInfo = await _systemMonitorService.GetMemoryInfoAsync();
                var diskInfo = await _systemMonitorService.GetDiskInfoAsync();

                var metrics = new
                {
                    Cpu = new
                    {
                        Usage = cpuInfo.UsagePercentage,
                        LoadAverage = new
                        {
                            OneMinute = cpuInfo.LoadAverage1Min,
                            FiveMinute = cpuInfo.LoadAverage5Min,
                            FifteenMinute = cpuInfo.LoadAverage15Min
                        }
                    },
                    Memory = new
                    {
                        Usage = memoryInfo.UsagePercentage,
                        Total = memoryInfo.TotalMemoryMB,
                        Used = memoryInfo.UsedMemoryMB,
                        Available = memoryInfo.AvailableMemoryMB
                    },
                    Disk = diskInfo.Select(d => new
                    {
                        MountPoint = d.MountPoint,
                        Usage = d.UsagePercentage,
                        Total = d.TotalSizeGB,
                        Used = d.UsedSizeGB,
                        Available = d.AvailableSizeGB
                    }),
                    Timestamp = DateTime.UtcNow
                };

                return Ok(metrics);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "메트릭 조회 실패", error = ex.Message });
            }
        }

        /// <summary>
        /// 시스템 건강 상태 체크
        /// </summary>
        [HttpGet("health")]
        public async Task<ActionResult> GetHealthCheck()
        {
            try
            {
                var alerts = await _systemMonitorService.CheckSystemAlertsAsync();
                var criticalAlerts = alerts.Where(a => a.Severity == "Critical").ToList();
                var warningAlerts = alerts.Where(a => a.Severity == "Warning").ToList();

                var healthStatus = new
                {
                    Status = criticalAlerts.Any() ? "Critical" :
                            warningAlerts.Any() ? "Warning" : "Healthy",
                    CriticalIssues = criticalAlerts.Count,
                    Warnings = warningAlerts.Count,
                    TotalAlerts = alerts.Count,
                    Details = alerts.GroupBy(a => a.AlertType).ToDictionary(
                        g => g.Key,
                        g => g.Select(a => new { a.Message, a.Severity, a.Value, a.Threshold })
                    ),
                    LastChecked = DateTime.UtcNow
                };

                return Ok(healthStatus);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "건강 상태 체크 실패", error = ex.Message });
            }
        }
    }
}
