using AutoMapper;
using AutoMapper.QueryableExtensions;
using Task1.DTOs;
using Task1.Models;
using Task1.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Task1.Services
{
    // Zero references to ApplicationDbContext - every DB access goes through ITaskRepository.
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IMapper _mapper;

        public TaskService(ITaskRepository taskRepository, IMapper mapper)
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
                tasks = tasks.Where(t =>
                    t.Title.ToLower().Contains(param.Search.ToLower()));

            if (param.IsCompleted.HasValue)
                tasks = tasks.Where(t =>
                    t.IsCompleted == param.IsCompleted.Value);

            if (param.CreatedAfter.HasValue)
                tasks = tasks.Where(t =>
                    t.CreatedAt >= param.CreatedAfter.Value);

            if (param.CreatedBefore.HasValue)
                tasks = tasks.Where(t =>
                    t.CreatedAt <= param.CreatedBefore.Value);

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

        public async Task<TaskItemDTO?> GetByIdAsync(
            int id,
            int userId)
        {
            var task = await _taskRepository
                .GetAllQueryable()
                .FirstOrDefaultAsync(t =>
                    t.Id == id &&
                    t.UserId == userId);

            return task is null
                ? null
                : _mapper.Map<TaskItemDTO>(task);
        }

        public async Task<TaskItemDTO> CreateAsync(
            CreateTaskRequestDTO request,
            int userId)
        {
            var task = _mapper.Map<TaskApi>(request);

            // UserId comes from the authenticated user's JWT
            task.UserId = userId;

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
                .FirstOrDefaultAsync(t =>
                    t.Id == id &&
                    t.UserId == userId);

            if (task is null)
                return null;

            _mapper.Map(request, task);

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
                .FirstOrDefaultAsync(t =>
                    t.Id == id &&
                    t.UserId == userId);

            if (task is null)
                return false;

            _taskRepository.Delete(task);
            await _taskRepository.SaveChangesAsync();

            return true;
        }
    }
}