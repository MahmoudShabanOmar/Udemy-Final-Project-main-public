using Mapster;
using Microsoft.EntityFrameworkCore;
using Udemy.Application.Contracts;
using Udemy.Application.Dtos.CategoryDTO;
using Udemy.Application.Dtos.CatogeryDTO;
using Udemy.Application.Interfaces;
using Udemy.Domain.Entities;

namespace Udemy.Application.Services
{
    public class CategoryService : ICategoryService
    {

       
        private readonly IUnitOfWork _unitOfWork;


        public CategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public async Task Create(CreateCategoryDTO dto)
        {
            var entity = dto.Adapt<Category>();
            await _unitOfWork.Repository<Category>().Create(entity);
            await _unitOfWork.SaveAsync();
        }

        public async Task Delete(int id)
        {
            var entity = await _unitOfWork.Repository<Category>().GetById(id);
            if (entity == null) return;
            _unitOfWork.Repository<Category>().Delete(id);
            await _unitOfWork.SaveAsync();
        }


        public async Task<CategoryDTO> GetById(int id)
        {
            var entity = await _unitOfWork.Repository<Category>().GetById(id);
            if (entity == null) return null;

            return entity.Adapt<CategoryDTO>();
        }


        public async Task Update(UpdateCategoryDTO dto)
        {
            var entity = await _unitOfWork.Repository<Category>().GetById(dto.Id);
            if (entity == null) return;

            dto.Adapt(entity); 
            _unitOfWork.Repository<Category>().Update(entity);
            await _unitOfWork.SaveAsync();
        }




        public async Task<IEnumerable<CategoryDTO>> GetAll()
        {
            var query = await _unitOfWork.Repository<Category>().GetAll().ToListAsync();

            
            var dtoList = query.Adapt<List<CategoryDTO>>();

            return dtoList;
        }


        
    }
}
