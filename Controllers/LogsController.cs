using Microsoft.AspNetCore.Mvc;
using WebServicesBanca.Models;
using WebServicesBanca.Services;

namespace WebServicesBanca.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LogsController : ControllerBase
    {
        private readonly MongoService _mongoService;

        public LogsController(MongoService mongoService)
        {
            _mongoService = mongoService;
        }

        [HttpGet]
        public async Task<ActionResult<List<LogEntry>>> GetLogs()
        {
            return await _mongoService.GetLogsAsync();
        }

        [HttpPost]
        public async Task<IActionResult> CreateLog(LogEntry log)
        {
            await _mongoService.CreateLogAsync(log);

            return Ok(new
            {
                mensaje = "Log guardado"
            });
        }
    }
}