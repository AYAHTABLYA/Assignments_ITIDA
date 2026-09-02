//using Task1.Models;
//using Task1.Repositories;

//namespace Task1.Services
//{
//    public class TaskItemServices : ITaskItemService
//    {
//        private readonly ITaskItemRepo _TaskItemRepo;
//        public TaskItemServices(ITaskItemRepo taskItemRepo)
//        {
//            _TaskItemRepo = taskItemRepo;
//        }

//        public async Task<TaskItem> CreateTask(TaskItem task)
//        {
//            return await _TaskItemRepo.CreateTask(task);
//        }

//        public async Task<List<TaskItem>> GetAll()
//        {
//            return await _TaskItemRepo.GetAll();
//        }
//    }
//}
