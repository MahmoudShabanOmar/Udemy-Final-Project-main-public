using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Udemy.Domain.Entities
{
    public class CourseComment : BaseEntity
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public int CourseId { get; set; }

        public int? LectureId { get; set; }

        [Required]
        [MaxLength(2000)]
        public string Comment { get; set; } = string.Empty;

        [Required]
        public DateTime CommentDate { get; set; } = DateTime.UtcNow;

        public int? ParentCommentId { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(CourseId))]
        public virtual Course Course { get; set; } = null!;

        [ForeignKey(nameof(LectureId))]
        public virtual Lecture? Lecture { get; set; }

        [ForeignKey(nameof(ParentCommentId))]
        public virtual CourseComment? ParentComment { get; set; }

        public virtual ICollection<CourseComment> Replies { get; set; } = new List<CourseComment>();


        [ForeignKey("UserId")]
        public virtual UserApp User { get; set; } = null!;
    }
}
