
using LinuxMonitoring.Models;
using LinuxMonitoring.Services;
using Microsoft.AspNetCore.Mvc;

namespace LinuxMonitoring.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NetworkController : ControllerBase
    {
        private readonly INetworkMonitorService _networkMonitorService;

        public NetworkController(INetworkMonitorService networkMonitorService)
        {
            _networkMonitorService = networkMonitorService;
        }

        /// <summary>
        /// 네트워크 인터페이스 정보 조회
        /// </summary>
        [HttpGet("interfaces")]
        public async Task<ActionResult<List<NetworkInfo>>> GetNetworkInterfaces()
        {
            try
            {
                var interfaces = await _networkMonitorService.GetNetworkInterfacesAsync();
                return Ok(interfaces);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "네트워크 인터페이스 조회 실패", error = ex.Message });
            }
        }

        /// <summary>
        /// 활성 네트워크 연결 조회
        /// </summary>
        [HttpGet("connections")]
        public async Task<ActionResult<List<NetworkConnection>>> GetActiveConnections()
        {
            try
            {
                var connections = await _networkMonitorService.GetActiveConnectionsAsync();
                return Ok(connections);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "네트워크 연결 조회 실패", error = ex.Message });
            }
        }
    }
}
