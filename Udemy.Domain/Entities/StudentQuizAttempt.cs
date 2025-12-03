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
    public class StudentQuizAttempt : BaseEntity
    {
        [Required]
        public string StudentId { get; set; } = string.Empty;

        [Required]
        public int QuizId { get; set; }

        [Required]
        [Range(0, 100)]
        [Column(TypeName = "decimal(5,2)")]
        public decimal Score { get; set; }

        public bool IsPassed { get; set; } = false;

        [Required]
        public DateTime AttemptDate { get; set; } = DateTime.UtcNow;

        [Required]
        public int TimeTaken { get; set; } // بالدقائق

        // Navigation Properties
        [ForeignKey(nameof(QuizId))]
        public virtual Quiz Quiz { get; set; } = null!;

        public virtual ICollection<StudentAnswer> StudentAnswers { get; set; } = new List<StudentAnswer>();


        [ForeignKey("StudentId")]
        public virtual UserApp Student { get; set; } = null!;

    }
}
