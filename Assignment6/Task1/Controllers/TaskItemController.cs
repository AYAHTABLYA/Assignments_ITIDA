//using Microsoft.AspNetCore.Mvc;
//using Task1.Models;
//using Task1.Services;
//using static Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions;

//namespace Task1.Controllers
//{
//    [ApiController]
//    [Route("api/TaskItems")]
//    public class TaskItemController : ControllerBase
//    {
//        private readonly ITaskItemService _taskService;

//        public TaskItemController(ITaskItemService taskService)
//        {
//            _taskService = taskService;
//        }

//        [HttpPost]
//        public async Task<IActionResult> CreateTask([FromBody] TaskItem task)
//        {
//            var createdTask = await _taskService.CreateTask(task);
//            return Ok(createdTask);
//        }

//        [HttpGet]
//        public async Task<IActionResult> GetAll()
//        {
//            var tasks = await _taskService.GetAll();
//            return Ok(tasks);
//        }


//    }
//}
