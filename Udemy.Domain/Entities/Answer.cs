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
    public class Answer : BaseEntity
    {
        [Required]
        public int QuestionId { get; set; }

        [Required]
        [MaxLength(500)]
        public string AnswerText { get; set; } = string.Empty;

        public bool IsCorrect { get; set; } = false;

        [Required]
        public int OrderIndex { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(QuestionId))]
        public virtual Question Question { get; set; } = null!;

        public virtual ICollection<StudentAnswer> StudentAnswers { get; set; } = new List<StudentAnswer>();
    }
}
