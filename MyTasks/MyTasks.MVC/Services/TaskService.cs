using MyTasks.MVC.Models;

namespace MyTasks.MVC.Services
{
    public interface ITaskService
    {
        List<TaskItem> GetAllTasks();
        TaskItem? GetTaskById(int id);
        void AddTask(TaskItem task);
        void UpdateTask(TaskItem task);
        void DeleteTask(int id);
    }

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

        public List<TaskItem> GetAllTasks()
        {
            return _tasks.ToList();
        }

        public TaskItem? GetTaskById(int id)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }

        public void AddTask(TaskItem task)
        {
            task.Id = _nextId++;
            task.CreatedDate = DateTime.Now;
            _tasks.Add(task);
        }

        public void UpdateTask(TaskItem task)
        {
            var existingTask = GetTaskById(task.Id);
            if (existingTask != null)
            {
                existingTask.Name = task.Name;
                existingTask.Description = task.Description;
                existingTask.DueDate = task.DueDate;
                existingTask.State = task.State;
            }
        }

        public void DeleteTask(int id)
        {
            var task = GetTaskById(id);
            if (task != null)
            {
                _tasks.Remove(task);
            }
        }
    }
}