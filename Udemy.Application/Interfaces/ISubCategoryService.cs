using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Udemy.Application.Dtos.CategoryDTO;
using Udemy.Application.Shared;

namespace Udemy.Application.Interfaces
{
    public interface ISubCategoryService
    {
        Task<Result> CreateSubCategory(CreateSubCategoryDto subCategoryDto);
        Task<IEnumerable<SubCategoryDto>> GetAllSubCategories();
        Task DeleteSubCategory(int subCategoryId);
        Task UpdateSubCate(SubCategoryDto subCategoryDto);

    }
}
