using Microsoft.AspNetCore.Mvc;
using TaskApp.Api.Services;

namespace TaskApp.Api.Controllers
{
    public class MvcTasksController : Controller
    {
        private readonly ITaskService _taskService;

        public MvcTasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        public async Task<IActionResult> Index()
        {
            var tasks = await _taskService.GetAllTasksAsync();
            return View(tasks);
        }
    }
}
