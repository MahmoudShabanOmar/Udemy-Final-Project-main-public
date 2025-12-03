using Mapster;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Udemy.Application.Contracts;
using Udemy.Application.Dtos.CategoryDTO;
using Udemy.Application.Interfaces;
using Udemy.Application.Shared;
using Udemy.Domain.Entities;

namespace Udemy.Application.Services
{
    public class SubCategoryService : ISubCategoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SubCategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> CreateSubCategory(CreateSubCategoryDto subCategoryDto)
        {
           var resutl = await _unitOfWork.SubCategoryRepo.GetSubCategoryByTitle(subCategoryDto.Name);
            if (resutl)
                return Result.Failure("SubCategory Title Already exist ");
           var subcategory=subCategoryDto.Adapt<SubCategory>();
           await _unitOfWork.SubCategoryRepo.Create(subcategory);
            if (await _unitOfWork.SaveAsync() > 0)
                return Result.Success();
            return Result.Failure();
        }

        public Task DeleteSubCategory(int subCategoryId)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<SubCategoryDto>> GetAllSubCategories()
        {
            var subCategories = await _unitOfWork.SubCategoryRepo.GetSubCategoriesWithCategory().ToListAsync();
            return subCategories.Adapt<IEnumerable<SubCategoryDto>>();
        }

        public Task UpdateSubCate(SubCategoryDto subCategoryDto)
        {
            throw new NotImplementedException();
        }
    }
}
