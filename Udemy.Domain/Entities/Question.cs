using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Udemy.Domain.Enums;
//using Udemy.Domain.Entities.LearningPlatform.Domain.Entities;

namespace Udemy.Domain.Entities
{
    public class Question : BaseEntity
    {
        [Required]
        public int QuizId { get; set; }

        [Required]
        [MaxLength(1000)]
        public string QuestionText { get; set; } = string.Empty;

        [Required]
        public QuestionType Type { get; set; } = QuestionType.MultipleChoice;

        [Required]
        public int Points { get; set; }

        [Required]
        public int OrderIndex { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(QuizId))]
        public virtual Quiz Quiz { get; set; } = null!;

        public virtual ICollection<Answer> Answers { get; set; } = new List<Answer>();
        public virtual ICollection<StudentAnswer> StudentAnswers { get; set; } = new List<StudentAnswer>();
    }
}
