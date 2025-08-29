using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyTasks.MVC.Models
{
    public enum TaskState
    {
        New,
        InProgress,
        Blocked,
        Completed
    }

    [Table("Tasks")]
    public class TaskItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        
        [Required]
        [Display(Name = "Task Name")]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
        
        [Display(Name = "Description")]
        [StringLength(100)]
        public string? Description { get; set; }
        
        [Display(Name = "Due Date")]
        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }
        
        [Display(Name = "State")]
        [Required]
        public TaskState State { get; set; } = TaskState.New;
        
        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}