using LinuxMonitoring.Models;
using LinuxMonitoring.Services;
using Microsoft.AspNetCore.Mvc;

namespace LinuxMonitoring.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProcessController : ControllerBase
    {
        private readonly IProcessMonitorService _processMonitorService;

        public ProcessController(IProcessMonitorService processMonitorService)
        {
            _processMonitorService = processMonitorService;
        }

        /// <summary>
        /// CPU 사용률 높은 상위 프로세스 조회
        /// </summary>
        [HttpGet("top")]
        public async Task<ActionResult<List<ProcessInfo>>> GetTopProcesses([FromQuery] int count = 10)
        {
            try
            {
                var processes = await _processMonitorService.GetTopProcessesAsync(count);
                return Ok(processes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "프로세스 조회 실패", error = ex.Message });
            }
        }

        /// <summary>
        /// 특정 프로세스 정보 조회
        /// </summary>
        [HttpGet("{processId}")]
        public async Task<ActionResult<ProcessInfo>> GetProcessById(int processId)
        {
            try
            {
                var process = await _processMonitorService.GetProcessByIdAsync(processId);
                if (process == null)
                    return NotFound(new { message = $"프로세스 ID {processId}를 찾을 수 없습니다." });

                return Ok(process);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "프로세스 조회 실패", error = ex.Message });
            }
        }

        /// <summary>
        /// 프로세스 종료 (SIGTERM)
        /// </summary>
        [HttpDelete("{processId}")]
        public async Task<ActionResult> KillProcess(int processId)
        {
            try
            {
                var success = await _processMonitorService.KillProcessAsync(processId);
                if (success)
                    return Ok(new { message = $"프로세스 {processId} 종료 신호를 전송했습니다." });
                else
                    return BadRequest(new { message = $"프로세스 {processId} 종료에 실패했습니다." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "프로세스 종료 실패", error = ex.Message });
            }
        }
    }
}
