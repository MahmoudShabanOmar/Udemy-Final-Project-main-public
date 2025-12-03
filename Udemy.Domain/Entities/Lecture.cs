using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using Udemy.Domain.Entities.LearningPlatform.Domain.Entities;

namespace Udemy.Domain.Entities
{
    public class Lecture : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [MaxLength(500)]
        public string? VideoUrl { get; set; }

        [Required]
        public int Duration { get; set; } // بالثواني

        [Required]
        public int OrderIndex { get; set; }

        [Required]
        [MaxLength(50)]
        public string ContentType { get; set; } = string.Empty; // Video/Article/Resource

        [Required]
        public int SectionId { get; set; }

        public bool IsFree { get; set; } = false; // للـ Preview

        // Navigation Properties
        [ForeignKey(nameof(SectionId))]
        public virtual Section Section { get; set; } = null!;

        public virtual ICollection<CourseComment> LectureComments { get; set; } = new List<CourseComment>();
        public virtual ICollection<LectureProgress> LectureProgresses { get; set; } = new List<LectureProgress>();
        public virtual ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
    }
}
