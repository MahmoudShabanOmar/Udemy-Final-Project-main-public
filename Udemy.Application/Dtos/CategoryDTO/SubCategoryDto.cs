using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Udemy.Application.Dtos.CategoryDTO
{
    public class SubCategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsDeleted { get; set; }

        public string CategoryName { get; set; }
        public string? Description { get; set; }

    }

    public class CreateSubCategoryDto
    {

        public string Name { get; set; }
        public string? Description { get; set; }
        public string CategoryId { get; set; }
    }
}
