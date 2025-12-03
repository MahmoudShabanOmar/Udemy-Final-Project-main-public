using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Udemy.Domain.Entities
{
    public class LectureProgress : BaseEntity
    {
        [Required]
        public string StudentId { get; set; } = string.Empty;

        [Required]
        public int LectureId { get; set; }

        public bool IsCompleted { get; set; } = false;

        public int LastWatchedPosition { get; set; } = 0; // بالثواني

        [Required]
        public DateTime LastAccessDate { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        [ForeignKey(nameof(LectureId))]
        public virtual Lecture Lecture { get; set; } = null!;


        [ForeignKey("StudentId")]
        public virtual UserApp Student { get; set; } = null!;
    }
}
