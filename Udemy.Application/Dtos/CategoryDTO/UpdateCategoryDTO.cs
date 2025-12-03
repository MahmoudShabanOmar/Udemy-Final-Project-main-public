using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Udemy.Application.Dtos.CategoryDTO
{
    public  class UpdateCategoryDTO

        {
            public int Id { get; set; }

            [Required]
            [MaxLength(100)]
            [Remote(action: "CheckCategoryName", controller: "Category", AdditionalFields = "Id")]
            public string Name { get; set; } = string.Empty;

            [Required]
            [MaxLength(500)]
            public string? Description { get; set; }

            [Required]
            [MaxLength(500)]
            public string? IconUrl { get; set; }
        }
    }


