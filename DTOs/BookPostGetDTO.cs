using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechnologyKeeda.BookShop.API.DTOs
{
    public class BookPostGetDTO
    {
        public List<CategoryDTO> Categories { get; set; }
        public List<BookShopDTO> BookShops { get; set; }
        public List<AuthorDto> Authors { get; set; }

    }
}
