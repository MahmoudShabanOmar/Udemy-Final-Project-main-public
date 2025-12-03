using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Udemy.Application.Dtos.CategoryDTO;
using Udemy.Application.Dtos.CatogeryDTO;
using Udemy.Domain.Entities;

namespace Udemy.Application.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDTO>> GetAll();
        public Task<CategoryDTO> GetById(int id);
        public Task Create(CreateCategoryDTO entity);
        public Task Update(UpdateCategoryDTO entity);
        public Task Delete(int id);
    }
}
