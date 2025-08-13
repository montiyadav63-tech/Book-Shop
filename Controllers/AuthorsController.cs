using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechnologyKeeda.BookShop.API.Data;
using TechnologyKeeda.BookShop.API.DTOs;
using TechnologyKeeda.BookShop.API.Entities;
using TechnologyKeeda.BookShop.API.Extensions;
using TechnologyKeeda.BookShop.API.Services;

namespace TechnologyKeeda.BookShop.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IUtilityService _utilityService;
        private readonly string containerName = "AuthorImage";

        public AuthorsController(ApplicationDbContext context, IMapper mapper,
            IUtilityService utilityService)
        {
            _context = context;
            _mapper = mapper;
            _utilityService = utilityService;
        }

        [HttpGet]
        public async Task<ActionResult<List<AuthorDto>>> Get([FromQuery] PaginationDto paginationDto)
        {
            var querable = _context.Authors.AsQueryable();
            await HttpContext.SetResponseHeader(querable);
            var author = await querable.OrderBy(x => x.Name).ToPaging(paginationDto).ToListAsync();
            return _mapper.Map<List<AuthorDto>>(author);


        }
        [HttpPost("searchByName")]
        public async Task<ActionResult<List<AuthorBookDto>>> SearchbyName([FromBody] string name)
        {
            if (string.IsNullOrWhiteSpace(name)) { return new List<AuthorBookDto>(); }
            return await _context.Authors.Where(x => x.Name.Contains(name))
                .OrderBy(x => x.Name).Select(x => new AuthorBookDto { Id = x.Id, Name = x.Name, Picture = x.Picture })
                .Take(10).ToListAsync();
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<AuthorDto>> Get(int id)
        {
            var author = await _context.Authors.FirstOrDefaultAsync(x => x.Id == id);
            if (author == null)
            {
                return NotFound();
            }
            return _mapper.Map<AuthorDto>(author);
        }
        [HttpPost]
        public async Task<ActionResult> Post([FromForm] AuthorCreationDto authorCreationDto)
        {
            var author = _mapper.Map<Author>(authorCreationDto);
            if (authorCreationDto.Picture != null)
            {
                author.Picture = await _utilityService.SaveImage(containerName, authorCreationDto.Picture);
            }
            _context.Authors.Add(author);
            _context.SaveChanges();
            return NoContent();
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Put(int id, [FromForm] AuthorCreationDto authorCreationDto)
        {
            var author = await _context.Authors.FirstOrDefaultAsync(x => x.Id == id);
            if (author == null)
            {
                return NotFound();
            }
            author = _mapper.Map(authorCreationDto, author);
            if (authorCreationDto.Picture != null)
            {
                author.Picture = await _utilityService.EditImage(containerName, authorCreationDto.Picture, author.Picture);
            }
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var author = await _context.Authors.FirstOrDefaultAsync(x => x.Id == id);
            if (author == null)
            {
                return NotFound();
            }
            await _utilityService.DeleteImage(containerName, author.Picture);
            _context.Remove(author);
            await _context.SaveChangesAsync();
            return NoContent();

        }

    }
}
