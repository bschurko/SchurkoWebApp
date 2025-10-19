using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchurkoWebApp.Models
{
    public class TaskDto
    {
        public TaskDto(int id, string text, string desc, bool completed, string imagePath)
        {
            this.Id = id;
            this.Text = text;
            this.Description = desc;
            this.Completed = completed;
            this.ImagePath = imagePath;
        }

        public TaskDto(TaskDto entity)
        {
            this.Id = entity.Id;
            this.Text = entity.Text;
            this.Description = entity.Description;
            this.Completed = entity.Completed;
            this.ImagePath = entity.ImagePath;
        }

        public TaskDto()
        {

        }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string? Text { get; set; }
        [Required]
        [MaxLength(150)]
        public string? Description { get; set; }
        [Required]
        [MaxLength(150)]
        public string? ImagePath { get; set; }
        public bool Completed { get; set; }
    }
}