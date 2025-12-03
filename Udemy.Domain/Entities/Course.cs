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
    public class Course : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? ShortDescription { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        public LevelType Level { get; set; } = LevelType.Beginner;

        [Required]
        [MaxLength(50)]
        public string Language { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? ThumbnailUrl { get; set; }

        [MaxLength(500)]
        public string? PreviewVideoUrl { get; set; }

        [Required]
        public string InstructorId { get; set; } = string.Empty;

        [Required]
        public int TopicId { get; set; }

        public DateTime LastUpdatedDate { get; set; } = DateTime.UtcNow;

        public bool IsPublished { get; set; } = false;

        // Navigation Properties
        [ForeignKey(nameof(TopicId))]
        public virtual Topic Topic { get; set; } = null!;




        //[Required]
        //public string InstructorId { get; set; } = string.Empty;

        // Navigation
        [ForeignKey("InstructorId")]
        public virtual UserApp Instructor { get; set; } = null!;








        public virtual ICollection<Section> Sections { get; set; } = new List<Section>();
        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
        public virtual ICollection<CourseComment> CourseComments { get; set; } = new List<CourseComment>();
        public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();
        public virtual ICollection<Wishlist> Wishlists { get; set; } = new List<Wishlist>();
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public virtual ICollection<CourseCoupon> CourseCoupons { get; set; } = new List<CourseCoupon>();
        public virtual ICollection<Certificate> Certificates { get; set; } = new List<Certificate>();
    }
}
