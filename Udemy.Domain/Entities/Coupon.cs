using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using Udemy.Domain.Entities.LearningPlatform.Domain.Entities;

namespace Udemy.Domain.Entities
{
    public class Coupon : BaseEntity
    {
        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [Range(0, 100)]
        public int DiscountPercentage { get; set; }

        [Required]
        public DateTime ExpiryDate { get; set; }

        public bool IsActive { get; set; } = true;

        [Required]
        public int MaxUsageCount { get; set; }

        public int CurrentUsageCount { get; set; } = 0;

        // Navigation Properties
        public virtual ICollection<CourseCoupon> CourseCoupons { get; set; } = new List<CourseCoupon>();
    }
}
