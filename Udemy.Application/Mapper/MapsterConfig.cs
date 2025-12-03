using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Udemy.Application.Dtos.CategoryDTO;
using Udemy.Application.Dtos.CatogeryDTO;
using Udemy.Application.Dtos.CourseDTO;
using Udemy.Domain.Entities;

namespace Udemy.Application.Mapper
{
    public static class MapsterConfig
    {
        public static void Configure()
        {
            TypeAdapterConfig<Category, CategoryDTO>.NewConfig().TwoWays().Map(dest => dest.Name, src => src.Name);
            TypeAdapterConfig<Category, CreateCategoryDTO>.NewConfig().TwoWays().Map(dest => dest.Name, src => src.Name);
            TypeAdapterConfig<Course, GetCourseDto>.NewConfig().TwoWays();
            TypeAdapterConfig<Course, CreateCourseDto>.NewConfig().TwoWays();
            TypeAdapterConfig<Course, UpdateCourseDto>.NewConfig().TwoWays();
            TypeAdapterConfig<Course, CourseDetailsDto>.NewConfig().TwoWays();
            TypeAdapterConfig<UpdateCourseDto, GetCourseDto>.NewConfig().TwoWays();



            //subcategory
            TypeAdapterConfig<SubCategory, SubCategoryDto>.NewConfig()
               .Map(dest=>dest.CategoryName,Src=>Src.Category.Name);

        }
    }
}
