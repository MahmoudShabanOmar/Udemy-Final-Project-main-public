using Microsoft.AspNetCore.Mvc;
using Udemy.Application.Interfaces;

namespace Udemy.Dashboard.Controllers
{
    public class TestController : Controller
    {
        private readonly ISubCategoryService _subCategoryService;

        public TestController(ISubCategoryService subCategoryService)
        {
            this._subCategoryService = subCategoryService;
        }
        public async Task<IActionResult> Index()
        {
            return Content("test");
            //var subCategories = await _subCategoryService.GetAllSubCategories();
            //return View(subCategories);
        }
    }
}
