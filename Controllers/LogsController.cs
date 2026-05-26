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
            var logs = await _mongoService.GetLogsAsync();

            return Ok(logs);
        }

        [HttpPost]
        public async Task<ActionResult> CreateLog(LogEntry log)
        {
            await _mongoService.CreateLogAsync(log);

            return Ok(new
            {
                mensaje = "Log guardado correctamente"
            });
        }
    }
}