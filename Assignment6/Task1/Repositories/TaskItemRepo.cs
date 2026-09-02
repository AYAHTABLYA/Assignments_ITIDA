//using Task1.Data;
//using Task1.Models;
//using Microsoft.EntityFrameworkCore;
//using static Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions;

//namespace Task1.Repositories
//{
//    public class TaskItemRepo : ITaskItemRepo
//    {
//        private readonly ApplicationDbContext _dbcontext;
//        public TaskItemRepo(ApplicationDbContext dbcontext)
//        {
//            _dbcontext = dbcontext;
//        }

//        public async Task<TaskItem> CreateTask(TaskItem task)
//        {
//            _dbcontext.TaskItems.Add(task);
//            await _dbcontext.SaveChangesAsync();
//            return task;
//        }

//        public async Task<List<TaskItem>> GetAll()
//        {
//            return await _dbcontext.TaskItems.ToListAsync<TaskItem>();
//        }
//    }
//}