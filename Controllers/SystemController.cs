using Microsoft.AspNetCore.Mvc;
using LinuxMonitoring.Services;
using LinuxMonitoring.Models;


namespace LinuxMonitoring.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SystemController : ControllerBase
    {
        private readonly ISystemMonitorService _systemMonitorService;

        public SystemController(ISystemMonitorService systemMonitorService)
        {
            _systemMonitorService = systemMonitorService;
        }

        /// <summary>
        /// 시스템 기본 정보 조회
        /// </summary>
        [HttpGet("info")]
        public async Task<ActionResult<SystemInfo>> GetSystemInfo()
        {
            try
            {
                var systemInfo = await _systemMonitorService.GetSystemInfoAsync();
                return Ok(systemInfo);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "시스템 정보 조회 실패", error = ex.Message });
            }
        }

        /// <summary>
        /// CPU 사용률 및 로드 정보 조회
        /// </summary>
        [HttpGet("cpu")]
        public async Task<ActionResult<CpuInfo>> GetCpuInfo()
        {
            try
            {
                var cpuInfo = await _systemMonitorService.GetCpuInfoAsync();
                return Ok(cpuInfo);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "CPU 정보 조회 실패", error = ex.Message });
            }
        }

        /// <summary>
        /// 메모리 사용률 정보 조회
        /// </summary>
        [HttpGet("memory")]
        public async Task<ActionResult<MemoryInfo>> GetMemoryInfo()
        {
            try
            {
                var memoryInfo = await _systemMonitorService.GetMemoryInfoAsync();
                return Ok(memoryInfo);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "메모리 정보 조회 실패", error = ex.Message });
            }
        }

        /// <summary>
        /// 디스크 사용률 정보 조회
        /// </summary>
        [HttpGet("disk")]
        public async Task<ActionResult<List<DiskInfo>>> GetDiskInfo()
        {
            try
            {
                var diskInfo = await _systemMonitorService.GetDiskInfoAsync();
                return Ok(diskInfo);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "디스크 정보 조회 실패", error = ex.Message });
            }
        }

        /// <summary>
        /// 시스템 전체 상태 요약 조회
        /// </summary>
        [HttpGet("status")]
        public async Task<ActionResult<object>> GetSystemStatus()
        {
            try
            {
                var systemInfo = await _systemMonitorService.GetSystemInfoAsync();
                var cpuInfo = await _systemMonitorService.GetCpuInfoAsync();
                var memoryInfo = await _systemMonitorService.GetMemoryInfoAsync();
                var diskInfo = await _systemMonitorService.GetDiskInfoAsync();
                var alerts = await _systemMonitorService.CheckSystemAlertsAsync();

                var status = new
                {
                    System = systemInfo,
                    Cpu = cpuInfo,
                    Memory = memoryInfo,
                    Disks = diskInfo,
                    Alerts = alerts,
                    HealthStatus = alerts.Any(a => a.Severity == "Critical") ? "Critical" :
                                  alerts.Any(a => a.Severity == "Warning") ? "Warning" : "Healthy"
                };

                return Ok(status);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "시스템 상태 조회 실패", error = ex.Message });
            }
        }

        /// <summary>
        /// 시스템 알림 조회
        /// </summary>
        [HttpGet("alerts")]
        public async Task<ActionResult<List<MonitoringAlert>>> GetSystemAlerts()
        {
            try
            {
                var alerts = await _systemMonitorService.CheckSystemAlertsAsync();
                return Ok(alerts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "알림 조회 실패", error = ex.Message });
            }
        }
    }
}
