using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechnologyKeeda.BookShop.API.DTOs
{
    public class AuthorDto
    {
        public int Id { get; set; }        
        public required string Name { get; set; }
        public DateTime? DateofBirth { get; set; }
        public string? Biography { get; set; }
        public string? Picture { get; set; }

    }
}
