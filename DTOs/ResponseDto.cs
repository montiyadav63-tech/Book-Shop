using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechnologyKeeda.BookShop.API.DTOs
{
    public class ResponseDto
    {
        public string Token { get; set; }
        public DateTime ExpiryToken { get; set; }

    }
}
