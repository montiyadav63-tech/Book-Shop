using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechnologyKeeda.BookShop.API.Data;
using TechnologyKeeda.BookShop.API.DTOs;
using TechnologyKeeda.BookShop.API.Entities;

namespace TechnologyKeeda.BookShop.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ApplicationDbContext _cotnext;
        private readonly IMapper _mapper;

        public CategoriesController(ApplicationDbContext cotnext, IMapper mapper)
        {
            _cotnext = cotnext;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<List<CategoryDTO>>> Get()
        {
            var categories = await _cotnext.Categories.OrderBy(x => x.Name).ToListAsync();
            return _mapper.Map<List<CategoryDTO>>(categories);
        }
        [HttpGet("{Id:int}")]
        public async Task<ActionResult<CategoryDTO>> Get(int Id)
        {
            var category = await _cotnext.Categories.FirstOrDefaultAsync(x => x.Id == Id);
            if (category == null)
            {
                return NotFound();
            }
            return _mapper.Map<CategoryDTO>(category);
        }
        [HttpPost]
        public async Task<ActionResult> Post([FromBody] CategoryCreationDTO categoryCreationDTO)
        {
            var category = _mapper.Map<Category>(categoryCreationDTO);
            _cotnext.Categories.Add(category);
            _cotnext.SaveChanges();
            return NoContent();
        }
        [HttpPut("{Id:int}")]
        public async Task<ActionResult> Put(int Id, [FromBody] CategoryCreationDTO categoryCreationDTO)
        {
            var category = _mapper.Map<Category>(categoryCreationDTO);
            category.Id = Id;
            _cotnext.Entry(category).State = EntityState.Modified;
            await _cotnext.SaveChangesAsync();
            return NoContent();

        }
        [HttpDelete("{Id:int}")]
        public async Task<ActionResult> Delete(int Id)
        {
            var category = await _cotnext.Categories.FirstOrDefaultAsync(x => x.Id == Id);
            if (category == null)
            {
                return NotFound();
            }
            _cotnext.Categories.Remove(category);
            await _cotnext.SaveChangesAsync();
            return NoContent();

        }

    }
}
