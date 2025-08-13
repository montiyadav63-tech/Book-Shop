using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechnologyKeeda.BookShop.API.Services
{
    public interface IDbInitial
    {
        Task Seed();
    }
}
