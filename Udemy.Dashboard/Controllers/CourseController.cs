using Mapster;
using Microsoft.AspNetCore.Mvc;
using Udemy.Application.Dtos.CourseDTO;
using Udemy.Application.Interfaces;

namespace Udemy.Dashboard.Controllers
{
    public class CourseController : Controller
    {
        private readonly ICourseService courseService;

        public CourseController(ICourseService courseService)
        {
            this.courseService = courseService;
        }

        public async Task<IActionResult> GetAll()
        {
            var allCourse = await courseService.GetAllCoursesAsync();
            return View(allCourse);

        }
        //public async Task<IActionResult> Create()
        //{
        //    var course = new CreateCourseDto();
        //    return View(course);

        //}

        //[HttpPost]
        //public async Task<IActionResult> Create(CreateCourseDto cours)
        //{
        //    await courseService.CreateCourseAsync(cours);
        //    return RedirectToAction("GetAll");

        //}
        [HttpGet("EditCourse/{id}")]
        public async Task<IActionResult>Edit(int id)
        {

            var course = await courseService.GetCourseByIdAsync(id);
            var updateCourse = course.Adapt<UpdateCourseDto>();
            return View("Edit",updateCourse);

        }

        [HttpPost]
        public async Task<IActionResult>Edit(UpdateCourseDto cours)
        {
            //if (ModelState.IsValid)
            //{
            //    await courseService.UpdateCourseAsync(cours);
            //    return RedirectToAction("GetAll");
            //}
            //return RedirectToAction("Edit", cours.Id);

            await courseService.UpdateCourseAsync(cours);
            return RedirectToAction("GetAll");

        }

        public async Task<IActionResult> Delete(int id)
        {
            await courseService.DeleteCourseAsync(id);
            return RedirectToAction("GetAll");
        }

        public async Task<IActionResult> Details(int id)
        { 
          var course = await courseService.GetCourseDelailsByIdAsync(id);
           return View();
        }



    }
}
