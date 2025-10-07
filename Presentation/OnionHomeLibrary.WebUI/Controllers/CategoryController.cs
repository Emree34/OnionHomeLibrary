using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnionHomeLibrary.Application.DTOClasses;
using OnionHomeLibrary.Application.ManagerInterfaces;
using OnionHomeLibrary.ValidatorStructure.ViewModels.Categories.RequsetModels;
using OnionHomeLibrary.ValidatorStructure.ViewModels.Categories.ResponseModels;

namespace OnionHomeLibrary.WebUI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        ICategoryManager _categoryManager;
        IMapper _mapper;

        public CategoryController(ICategoryManager categoryManager, IMapper mapper)
        {
            _categoryManager = categoryManager;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> CategoryList()
        {
            List<CategoryDto> values = await _categoryManager.GetAllAsync();
            List<CategoryResponseModel> categories = _mapper.Map<List<CategoryResponseModel>>(values);
            return Ok(categories);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetCategory(int id)
        {
            CategoryDto value = await _categoryManager.GetByIdAsync(id);
            CategoryResponseModel category = _mapper.Map<CategoryResponseModel>(value);
            return Ok(category);
        }

        [HttpPost]

        public async Task<IActionResult> CreateCategory(CreateCategoryRequestModel category)
        {
            //Validation Controls
            CategoryDto c = _mapper.Map<CategoryDto>(category);
            await _categoryManager.CreateAsync(c);
            return Ok("Ekleme işlemi basarılıdır");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryRequestModel category)
        {
            CategoryDto c = _mapper.Map<CategoryDto>(category);
            await _categoryManager.UpdateAsync(c);
            return Ok("Güncelleme işlemi basarılıdır");
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            string mesaj = await _categoryManager.HardDeleteAsync(id);
            return Ok(mesaj);
        }

        [HttpPut("{id}")]
       public async Task<IActionResult> SoftDeleteCategory(int id)
        {
            await _categoryManager.SoftDeleteAsync(id);
            return Ok("pasife çekilmiştir");
        }
    }
}
