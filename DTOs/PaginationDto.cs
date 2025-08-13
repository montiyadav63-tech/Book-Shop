using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechnologyKeeda.BookShop.API.DTOs
{
    public class PaginationDto
    {
        public int Page { get; set; } = 1;
        private int recordPerPage = 10;
        private readonly int maxAmount = 50;
        public int RecordPerPage
        {
            get { return recordPerPage; }
            set
            {
                recordPerPage=(value>maxAmount)?maxAmount:value;
            }
        }

    }
}
