using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Udemy.Application.Contracts;
using Udemy.Application.Dtos.CourseDTO;
using Udemy.Application.Interfaces;
using Udemy.Domain.Entities;

namespace Udemy.Application.Services
{
    public class CourseService : ICourseService
    {

        private readonly IUnitOfWork _unitOfWork;

        public CourseService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<int> CreateCourseAsync(CreateCourseDto createCourseDto)
        {
            var cours = createCourseDto.Adapt<Course>();
               await _unitOfWork.Repository<Course>().Create(cours);
            return await _unitOfWork.SaveAsync();

        }

        public async Task<int> DeleteCourseAsync(int courseId)
        {
            await _unitOfWork.Repository<Course>().Delete(courseId);
            return await _unitOfWork.SaveAsync();
        }

        public async Task<IEnumerable<GetCourseDto>> GetAllCoursesAsync()
        {
            var allCourses = _unitOfWork.Repository<Course>().GetAll().ToList();
            List<GetCourseDto> allCoursesDto = allCourses.Adapt<List<GetCourseDto>>();
            return allCoursesDto;

        }

        public async Task<GetCourseDto> GetCourseByIdAsync(int courseId)
        {
            var course = await _unitOfWork.Repository<Course>().GetById(courseId);
            return  course.Adapt<GetCourseDto>();
        }

        public async Task<CourseDetailsDto> GetCourseDelailsByIdAsync(int courseId)
        {
            var course = await _unitOfWork.Repository<Course>().GetById(courseId);
            return course.Adapt<CourseDetailsDto>();
        }

        public async Task<int> UpdateCourseAsync(UpdateCourseDto updateCourseDto)
        {
            var course = updateCourseDto.Adapt<Course>();
            _unitOfWork.Repository<Course>().Update(course);
            return await _unitOfWork.SaveAsync();
        }

        
    }
}
