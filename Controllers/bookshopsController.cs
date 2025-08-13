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
    public class bookshopsController : ControllerBase
    {
        private readonly ApplicationDbContext context;
        private readonly IMapper mapper;

        public bookshopsController(ApplicationDbContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<BookShopDTO>>> Get()
        {
            var entities = await context.Shop.OrderBy(x => x.Name).ToListAsync();
            return mapper.Map<List<BookShopDTO>>(entities);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<BookShopDTO>> Get(int id)
        {
            var bookShop = await context.Shop.FirstOrDefaultAsync(x => x.Id == id);

            if (bookShop == null)
            {
                return NotFound();
            }

            return mapper.Map<BookShopDTO>(bookShop);
        }

        [HttpPost]
        public async Task<ActionResult> Post(BookShopCreationDTO bookShopCreationDTO)
        {
            var bookShop = mapper.Map<Shop>(bookShopCreationDTO);
            context.Shop.Add(bookShop);
            await context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Put(int id, BookShopCreationDTO bookShopCreationDTO)
        {
            var bookShop = await context.Shop.FirstOrDefaultAsync(x => x.Id == id);

            if (bookShop == null)
            {
                return NotFound();
            }

            bookShop = mapper.Map(bookShopCreationDTO, bookShop);
            await context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var bookShop = await context.Shop.FirstOrDefaultAsync(x => x.Id == id);

            if (bookShop == null)
            {
                return NotFound();
            }

            context.Remove(bookShop);
            await context.SaveChangesAsync();
            return NoContent();
        }
    }
}
