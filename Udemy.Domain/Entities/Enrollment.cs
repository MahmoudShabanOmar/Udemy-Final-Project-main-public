    using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Udemy.Domain.Entities
{
    public class Enrollment : BaseEntity
    {
        [Required]
        public string StudentId { get; set; } = string.Empty;

        [Required]
        public int CourseId { get; set; }

        [Required]
        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;

        [Range(0, 100)]
        [Column(TypeName = "decimal(5,2)")]
        public decimal Progress { get; set; } = 0;

        public bool IsCompleted { get; set; } = false;

        public DateTime? CompletionDate { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(CourseId))]
        public virtual Course Course { get; set; } = null!;




        //// Navigation
        //[ForeignKey("CourseId")]
        //public virtual Course Course { get; set; } = null!;

        [ForeignKey("StudentId")]
        public virtual UserApp Student { get; set; } = null!;




    }
}
