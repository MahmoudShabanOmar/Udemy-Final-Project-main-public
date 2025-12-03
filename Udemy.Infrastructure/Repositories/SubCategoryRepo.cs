using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Udemy.Application.Contracts;
using Udemy.Application.Dtos.CategoryDTO;
using Udemy.Domain.Entities;
using Udemy.Infrastructure.DbContext;

namespace Udemy.Infrastructure.Repositories
{
    public class SubCategoryRepo:GenaricRepository<SubCategory>,ISubCategoryRepo
    {
        private readonly MyDbContext _dbContext;

        public SubCategoryRepo(MyDbContext dbContext):base(dbContext)
        {
            this._dbContext = dbContext;
        }

        public  IQueryable<SubCategory> GetSubCategoriesWithCategory()
        {
           return _dbContext.SubCategories.Include(sc => sc.Category);
        }

        public Task<bool> GetSubCategoryByTitle(string title)
        {
            return _dbContext.SubCategories.AnyAsync(sc=>string.Equals(sc.Name,title,StringComparison.OrdinalIgnoreCase));
        }
    }
}
