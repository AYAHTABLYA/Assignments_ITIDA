using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Task1.DTOs;
using Task1.Models;
using Task1.Repositories;

namespace Task1.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IMapper _mapper;

        public TaskService(
            ITaskRepository taskRepository,
            IMapper mapper)
        {
            _taskRepository = taskRepository;
            _mapper = mapper;
        }

        public async Task<PagedResult<TaskSummaryDTO>> GetAllAsync(
            TaskFilterParam param,
            int userId)
        {
            IQueryable<TaskApi> tasks = _taskRepository
                .GetAllQueryable()
                .Where(t => t.UserId == userId);

            if (!string.IsNullOrWhiteSpace(param.Search))
            {
                tasks = tasks.Where(t =>
                    t.Title.ToLower()
                        .Contains(param.Search.ToLower()));
            }

            if (param.IsCompleted.HasValue)
            {
                tasks = tasks.Where(t =>
                    t.IsCompleted == param.IsCompleted.Value);
            }

            if (param.CreatedAfter.HasValue)
            {
                tasks = tasks.Where(t =>
                    t.CreatedAt >= param.CreatedAfter.Value);
            }

            if (param.CreatedBefore.HasValue)
            {
                tasks = tasks.Where(t =>
                    t.CreatedAt <= param.CreatedBefore.Value);
            }

            var totalCount = await tasks.CountAsync();

            tasks = (param.SortBy?.ToLower()) switch
            {
                "title" => tasks.OrderBy(t => t.Title),
                "duedate" => tasks.OrderBy(t => t.DueDate),
                "status" => tasks.OrderBy(t => t.Status),
                _ => tasks.OrderBy(t => t.CreatedAt)
            };

            var items = await tasks
                .Skip((param.page - 1) * param.PageSize)
                .Take(param.PageSize)
                .ProjectTo<TaskSummaryDTO>(
                    _mapper.ConfigurationProvider)
                .ToListAsync();

            return new PagedResult<TaskSummaryDTO>
            {
                Items = items,
                Page = param.page,
                PageSize = param.PageSize,
                TotalCount = totalCount
            };
        }

        // Get task for authorization
        public async Task<TaskItemDTO?> GetByIdForAuthorizationAsync(int id)
        {
            var task = await _taskRepository
     .GetAllQueryable()
     .Include(t => t.User)
     .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
                return null;

            return _mapper.Map<TaskItemDTO>(task);
        }

        public async Task<TaskItemDTO?> GetByIdAsync(
            int id,
            int userId)
        {
            var task = await _taskRepository
                .GetAllQueryable()
                .FirstOrDefaultAsync(t =>
                    t.Id == id &&
                    t.UserId == userId);

            if (task == null)
                return null;

            return _mapper.Map<TaskItemDTO>(task);
        }

        public async Task<TaskItemDTO> CreateAsync(
            CreateTaskRequestDTO request,
            int userId)
        {
            var task = _mapper.Map<TaskApi>(request);

         
            task.UserId = userId;

            task.CreatedAt = DateTime.UtcNow;

            await _taskRepository.AddAsync(task);
            await _taskRepository.SaveChangesAsync();

            return _mapper.Map<TaskItemDTO>(task);
        }

        public async Task<TaskItemDTO?> UpdateAsync(
            int id,
            UpdateTaskRequestDTO request,
            int userId)
        {
          
            var task = await _taskRepository
                .GetAllQueryable()
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
                return null;

            _mapper.Map(request, task);

            task.UpdatedAt = DateTime.UtcNow;

            _taskRepository.Update(task);

            await _taskRepository.SaveChangesAsync();

            return _mapper.Map<TaskItemDTO>(task);
        }

        public async Task<bool> DeleteAsync(
            int id,
            int userId)
        {
          
            var task = await _taskRepository
                .GetAllQueryable()
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
                return false;

            _taskRepository.Delete(task);

            await _taskRepository.SaveChangesAsync();

            return true;
        }
    }
}