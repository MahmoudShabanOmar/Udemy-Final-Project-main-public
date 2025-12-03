using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Udemy.Domain.Enums;

namespace Udemy.Application.Dtos.CourseDTO
{
    public class UpdateCourseDto
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        [Required]
        [MaxLength(2000)]
        public string Description { get; set; }

        [MaxLength(500)]
        public string? ShortDescription { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        public LevelType Level { get; set; } = LevelType.Beginner;

        [Required]
        [MaxLength(50)]
        public string Language { get; set; }

        [MaxLength(500)]
        public string? ThumbnailUrl { get; set; }

        [MaxLength(500)]
        public string? PreviewVideoUrl { get; set; }

        [Required]
        public string InstructorId { get; set; }

        [Required]
        public int TopicId { get; set; }

        public DateTime LastUpdatedDate { get; set; } = DateTime.UtcNow;

        public bool IsPublished { get; set; } = false;
    }
}
