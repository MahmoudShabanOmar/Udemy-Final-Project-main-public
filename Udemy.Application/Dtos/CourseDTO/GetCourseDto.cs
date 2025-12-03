using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Udemy.Domain.Entities;
using Udemy.Domain.Enums;

namespace Udemy.Application.Dtos.CourseDTO
{
    public class GetCourseDto
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        [MaxLength(500)]
        public string? ShortDescription { get; set; }

        public string Description { get; set; }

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
        public DateTime LastUpdatedDate { get; set; } = DateTime.UtcNow;
        public bool IsPublished { get; set; } = false;
        public string TopicName  { get; set; }
        public bool IsDeleted { get; set; }
        public string InstructorName { get; set; }

    }
}
