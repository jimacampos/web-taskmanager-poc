using System.ComponentModel.DataAnnotations;

namespace MyTasks.MVC.Models
{
    public enum TaskState
    {
        New,
        InProgress,
        Blocked,
        Completed
    }

    public class TaskItem
    {
        public int Id { get; set; }
        
        [Required]
        [Display(Name = "Task Name")]
        public string Name { get; set; } = string.Empty;
        
        [Display(Name = "Description")]
        public string? Description { get; set; }
        
        [Display(Name = "Due Date")]
        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }
        
        [Display(Name = "State")]
        public TaskState State { get; set; } = TaskState.New;
        
        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}