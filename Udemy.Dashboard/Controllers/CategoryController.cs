using Mapster;
using Microsoft.AspNetCore.Mvc;
using Udemy.Application.Dtos.CategoryDTO;
using Udemy.Application.Interfaces;

namespace Udemy.Dashboard.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IActionResult> GetAllCategories()
        {
            var cats = await _categoryService.GetAll();
            if (cats == null || !cats.Any())
                return NotFound();

            return View("ShowAllCategories", cats);
        }

        public async Task<IActionResult> GetCategorybyId(int id)
        {
            if (id <= 0)
                return NotFound();

            var cat = await _categoryService.GetById(id);

            if (cat == null)
                return NotFound();

            return View(cat);
        }

     
        [HttpGet("{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryService.GetById(id);
            if (category == null)
                return NotFound();

            var dto = category.Adapt<UpdateCategoryDTO>();
            return View(dto);
        }

        // POST: Edit Category
        [HttpPost]
        public async Task<IActionResult> Edit(UpdateCategoryDTO dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            await _categoryService.Update(dto);

            return RedirectToAction("GetAllCategories");
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            await _categoryService.Create(dto);

            return RedirectToAction("GetAllCategories");
        }
    


    [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            await _categoryService.Delete(id);
            return RedirectToAction("GetAllCategories");
        }



      
        [AcceptVerbs("GET", "POST")]
        public async Task<IActionResult> CheckCategoryName(string name, int id)
        {
            var categories = await _categoryService.GetAll();

            if (categories.Any(c => c.Name.Trim().ToLower() == name.Trim().ToLower() && c.Id != id))
            {
                return Json($"Category name '{name}' already exists.");
            }

            return Json(true);
        }










    }
}