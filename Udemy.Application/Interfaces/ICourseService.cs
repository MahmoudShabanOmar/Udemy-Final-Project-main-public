using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Udemy.Application.Dtos.CourseDTO;

namespace Udemy.Application.Interfaces
{
    public interface ICourseService
    {
       public Task<IEnumerable<GetCourseDto>> GetAllCoursesAsync();
       public Task<GetCourseDto> GetCourseByIdAsync(int courseId);
       public Task<CourseDetailsDto> GetCourseDelailsByIdAsync(int courseId);
       public Task<int> CreateCourseAsync(CreateCourseDto createCourseDto);
       public Task<int> UpdateCourseAsync(UpdateCourseDto updateCourseDto);
       public Task<int> DeleteCourseAsync(int courseId);




    }
}
