using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnologyKeeda.BookShop.API.Helpers;

namespace TechnologyKeeda.BookShop.API.DTOs
{
    public class BookCreationDTO
    {
       
        public required string Title { get; set; }
        public string? Summary { get; set; }
        public IFormFile? Cover { get; set; }
        public bool? IsAvailable { get; set; }
        public DateTime? PublishedDate { get; set; }
        [ModelBinder(BinderType = typeof(TypeBinder<List<int>>))]
        public List<int>? CategoryIds { get; set; } = new();//1,2,3
        [ModelBinder(BinderType = typeof(TypeBinder<List<int>>))]
        public List<int>? AuthorIds { get; set; } = new();
        [ModelBinder(BinderType = typeof(TypeBinder<List<int>>))]
        public List<int>? ShopIds { get; set; } = new();

    }
}
