using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserService.Application.Models
{
    public class UserQueryParams
    {
        private const int MaxPageSize = 50;

        public int PageNumber { get; set; }=1;
        private int _pageSize = 10;
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = (value > MaxPageSize) ? MaxPageSize : value;
        }   
        public string? Search { get; set; }
        public string? SortBy { get; set; } = "Name";
        public string? SortDirection { get; set; } = "asc";

    }
}
