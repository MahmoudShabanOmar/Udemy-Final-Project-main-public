using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Udemy.Application.Dtos.CategoryDTO;
using Udemy.Domain.Entities;

namespace Udemy.Application.Contracts
{
    public interface ISubCategoryRepo :IGenaricRepository<SubCategory>
    {
        Task<bool> GetSubCategoryByTitle(string title);
       IQueryable<SubCategory> GetSubCategoriesWithCategory();
    }
}
