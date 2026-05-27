using Repositories.Entity;
using Repositories.Repository;
using Services.DTOs;
using Services.Mappings;
using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Services
{

    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;
        private readonly ILogger<TaskService> _logger;

        public TaskService(ITaskRepository repository, ILogger<TaskService> logger)
        { _repository = repository; _logger = logger; }
       
        public async Task<TaskResponseDto> GetOpenTasksAsync()
        {
            try { 
            var stopwatch = Stopwatch.StartNew();

            var allTasks = await _repository.GetAllTasksAsync();

            var tasks = allTasks
                .Where(t => t.Status != "Completed")
                .Select(TaskMapper.ToDto)
                .ToList();

            stopwatch.Stop();

            return new TaskResponseDto
            {
                Tasks = tasks,
                ServerTimeMs = stopwatch.ElapsedMilliseconds
            };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error get TaskResponse data");
                throw;
            }
        }

    }
}

