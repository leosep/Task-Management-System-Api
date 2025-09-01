using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.Api.DTOs
{
    public class CreateTaskDto
    {
        [Required]
        public string Title { get; set; }
        public string Description { get; set; }
        [Required]
        public DateTime DueDate { get; set; }
    }
}