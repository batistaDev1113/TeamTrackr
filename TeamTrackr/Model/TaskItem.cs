using TeamTrackr.Model.Enum;
using System.ComponentModel.DataAnnotations;

namespace TeamTrackr.Model
{
    public class TaskItem
    {
        public TaskItem()
        {
            DateCreated = DateTime.Today;
        }
        public int Id { get; set; } // Unique identifier for the task
        [Required(ErrorMessage = "Title is required.")]
        public string? Title { get; set; }
        [Required(ErrorMessage = "Description is required.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Date Created is required.")]
        public DateTime DateCreated { get; set; }
        [Required(ErrorMessage = "Status is required.")]
        public TaskItemStatus Status { get; set; } // e.g., "Not Started", "In Progress", "Completed"

        [Required(ErrorMessage = "Assigned To is required.")]
        public string? AssignedTo { get; set; } // User ID or name of the person assigned to the task
    }
}
