using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using OnionHomeLibrary.Application.DTOClasses;
using OnionHomeLibrary.Application.ManagerInterfaces;
using OnionHomeLibrary.ValidatorStructure.ViewModels.Authors.RequsetModels;
using OnionHomeLibrary.ValidatorStructure.ViewModels.Authors.ResponseModels;

namespace OnionHomeLibrary.WebUI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        IAuthorManager _authorManager;
        IMapper _mapper;

        public AuthorController(IAuthorManager authorManager, IMapper mapper)
        {
            _authorManager = authorManager;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> AuthorList()
        {
            List<AuthorDto> values = await _authorManager.GetAllAsync();
            List<AuthorResponseModel> authors = _mapper.Map<List<AuthorResponseModel>>(values);
            return Ok(authors);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetAuthor(int id)
        {
            AuthorDto value = await _authorManager.GetByIdAsync(id);
            AuthorResponseModel author = _mapper.Map<AuthorResponseModel>(value);
            return Ok(author);
        }

        [HttpPost]
    public async Task<IActionResult> CreateAuthor(CreateAuthorRequsetModel author)
        {
            AuthorDto value = _mapper.Map<AuthorDto>(author);
            await _authorManager.CreateAsync(value);
            return Ok("Ekleme işlemi basarılıdır");

        }

        [HttpPut]

        public async Task<IActionResult> UpdateAuthor(UpdateAuthorRequestModel author)
        {
            AuthorDto value = _mapper.Map<AuthorDto>(author);
            await _authorManager.UpdateAsync(value);
            return Ok("Güncelleme işlemi basarılıdır");
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            string mesaj = await _authorManager.HardDeleteAsync(id);
            return Ok(mesaj);
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> SoftDeleteAuthor(int id)
        {
            await _authorManager.SoftDeleteAsync(id);
            return Ok("Pasife Çekilmiştir");
        }
    }
}
