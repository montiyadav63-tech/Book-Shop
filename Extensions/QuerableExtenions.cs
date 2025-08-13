using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnologyKeeda.BookShop.API.DTOs;

namespace TechnologyKeeda.BookShop.API.Extensions
{
    public static class QuerableExtenions
    {
        public static IQueryable<T> ToPaging<T>(this IQueryable<T> querable,PaginationDto paginationDto)
        {
            return querable.Skip((paginationDto.Page - 1) * paginationDto.RecordPerPage)
                .Take(paginationDto.RecordPerPage);
        }

    }
}
