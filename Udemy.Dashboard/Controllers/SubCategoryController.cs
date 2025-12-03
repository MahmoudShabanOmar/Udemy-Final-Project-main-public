using Microsoft.AspNetCore.Mvc;
using Udemy.Application.Contracts;
using Udemy.Application.Interfaces;

namespace Udemy.Dashboard.Controllers
{
    public class SubCategoryController : Controller
    {
        private readonly ISubCategoryService _subCategoryService;

        public SubCategoryController(ISubCategoryService subCategoryService)
        {
            this._subCategoryService = subCategoryService;
        }
        public async Task<IActionResult> GetAll()
        {
            var subCategories= await _subCategoryService.GetAllSubCategories();
            return View(subCategories);
        }
    }
}
