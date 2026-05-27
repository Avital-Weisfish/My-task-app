using Microsoft.AspNetCore.Mvc;
using Services;
using Microsoft.Extensions.Logging;

namespace TaskProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;
        private readonly ILogger<TaskService> _logger;
        public TaskController(ITaskService taskService, ILogger<TaskService> logger)
        {
            _taskService = taskService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetOpenTasks()
        {
            try
            {
                var result = await _taskService.GetOpenTasksAsync();
                return Ok(result);
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "Error get TaskResponse data");
                throw;
            }

        }
    }
}