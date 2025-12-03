using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Udemy.Domain.Entities
{
    public class StudentAnswer : BaseEntity
    {
        [Required]
        public int AttemptId { get; set; }

        [Required]
        public int QuestionId { get; set; }

        [Required]
        public int SelectedAnswerId { get; set; }

        public bool IsCorrect { get; set; } = false;

        // Navigation Properties
        [ForeignKey(nameof(AttemptId))]
        public virtual StudentQuizAttempt Attempt { get; set; } = null!;

        [ForeignKey(nameof(QuestionId))]
        public virtual Question Question { get; set; } = null!;

        [ForeignKey(nameof(SelectedAnswerId))]
        public virtual Answer SelectedAnswer { get; set; } = null!;
    }
}
