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
    public class Quiz : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        [Range(0, 100)]
        public int PassingScore { get; set; }

        public int? SectionId { get; set; }

        public int? LectureId { get; set; }

        [Required]
        public int OrderIndex { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(SectionId))]
        public virtual Section? Section { get; set; }

        [ForeignKey(nameof(LectureId))]
        public virtual Lecture? Lecture { get; set; }

        public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
        public virtual ICollection<StudentQuizAttempt> StudentQuizAttempts { get; set; } = new List<StudentQuizAttempt>();
    }
}
