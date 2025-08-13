using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechnologyKeeda.BookShop.API.Data;
using TechnologyKeeda.BookShop.API.DTOs;
using TechnologyKeeda.BookShop.API.Entities;
using TechnologyKeeda.BookShop.API.Services;

namespace TechnologyKeeda.BookShop.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private ApplicationDbContext _context;
        private readonly IUtilityService _utilityService;
        private string containerName = "BookCover";
        private IMapper _mapper;

        public BooksController(ApplicationDbContext context,
            IUtilityService utilityService,
             IMapper mapper)
        {
            _context = context;
            _utilityService = utilityService;
          
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<List<BookDTO>>> Get()
        {
            var books = await _context.Books.Include(x => x.BookAuthors).ThenInclude(a => a.Author)
                .Include(y => y.BookCategories).ThenInclude(b => b.Category)
                .Include(z => z.BooksShops).ThenInclude(c => c.Shop)
                .Where(x => x.IsAvailable == true).ToListAsync();

            var bookDto =  _mapper.Map<List<BookDTO>>(books);
            return bookDto;
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<BookDTO>> GetById(int id)
        {
            var book = await _context.Books.Include(x => x.BookAuthors).ThenInclude(a => a.Author)
                .Include(y => y.BookCategories).ThenInclude(b => b.Category)
                .Include(z => z.BooksShops).ThenInclude(c => c.Shop)
                .Where(x => x.IsAvailable == true && x.Id==id).FirstOrDefaultAsync();

            var bookDto = _mapper.Map<BookDTO>(book);
            return bookDto;
        }

        [HttpGet("PostGet")]
        public async Task<ActionResult<BookPostGetDTO>> PostGet()
        {
            var shops = await _context.Shop.ToListAsync();
            var categories = await _context.Categories.ToListAsync();
            var authors =  await _context.Authors.ToListAsync();

            var shopDto = _mapper.Map<List<BookShopDTO>>(shops);
            var categoryDto = _mapper.Map<List<CategoryDTO>>(categories);
            var authorDTO = _mapper.Map<List<AuthorDto>>(authors);

            return new BookPostGetDTO() { Categories = categoryDto, BookShops = shopDto,Authors=authorDTO };
        }





        [HttpPost]
        public async Task<ActionResult<int>> Post([FromForm] BookCreationDTO bookCreationDTO)
        {
            var book = _mapper.Map<Book>(bookCreationDTO);
            if(book.Cover!=null)
            {
                book.Cover = await _utilityService.SaveImage(containerName, bookCreationDTO.Cover);
            }
            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();
            return book.Id;

        }

    }
}
