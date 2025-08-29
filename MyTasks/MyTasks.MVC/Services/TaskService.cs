using MyTasks.MVC.Models;
using MyTasks.MVC.Data;
using Microsoft.EntityFrameworkCore;

namespace MyTasks.MVC.Services
{
    public interface ITaskService
    {
        Task<List<TaskItem>> GetAllTasksAsync();
        Task<TaskItem?> GetTaskByIdAsync(int id);
        Task AddTaskAsync(TaskItem task);
        Task UpdateTaskAsync(TaskItem task);
        Task DeleteTaskAsync(int id);
    }

    public class DatabaseTaskService : ITaskService
    {
        private readonly TaskDbContext _context;

        public DatabaseTaskService(TaskDbContext context)
        {
            _context = context;
        }

        public async Task<List<TaskItem>> GetAllTasksAsync()
        {
            return await _context.Tasks.ToListAsync();
        }

        public async Task<TaskItem?> GetTaskByIdAsync(int id)
        {
            return await _context.Tasks.FindAsync(id);
        }

        public async Task AddTaskAsync(TaskItem task)
        {
            task.CreatedDate = DateTime.Now;
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateTaskAsync(TaskItem task)
        {
            _context.Update(task);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteTaskAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
            }
        }
    }

    // Keep the old in-memory service for reference/fallback
    public class InMemoryTaskService : ITaskService
    {
        private readonly List<TaskItem> _tasks = new();
        private int _nextId = 1;

        public InMemoryTaskService()
        {
            // Add some sample data
            _tasks.Add(new TaskItem 
            { 
                Id = _nextId++,
                Name = "Sample Task",
                Description = "This is a sample task",
                DueDate = DateTime.Today.AddDays(7),
                State = TaskState.New
            });
            
            _tasks.Add(new TaskItem 
            { 
                Id = _nextId++,
                Name = "Another Task",
                Description = "This task is in progress",
                DueDate = DateTime.Today.AddDays(3),
                State = TaskState.InProgress
            });
        }

        public async Task<List<TaskItem>> GetAllTasksAsync()
        {
            return await Task.FromResult(_tasks.ToList());
        }

        public async Task<TaskItem?> GetTaskByIdAsync(int id)
        {
            return await Task.FromResult(_tasks.FirstOrDefault(t => t.Id == id));
        }

        public async Task AddTaskAsync(TaskItem task)
        {
            task.Id = _nextId++;
            task.CreatedDate = DateTime.Now;
            _tasks.Add(task);
            await Task.CompletedTask;
        }

        public async Task UpdateTaskAsync(TaskItem task)
        {
            var existingTask = await GetTaskByIdAsync(task.Id);
            if (existingTask != null)
            {
                existingTask.Name = task.Name;
                existingTask.Description = task.Description;
                existingTask.DueDate = task.DueDate;
                existingTask.State = task.State;
            }
        }

        public async Task DeleteTaskAsync(int id)
        {
            var task = await GetTaskByIdAsync(id);
            if (task != null)
            {
                _tasks.Remove(task);
            }
        }
    }
}