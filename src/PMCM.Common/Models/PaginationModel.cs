using System;
using System.Collections.Generic;
using System.Text;

namespace PMCM.Common.Models
{
    public class PaginationModel
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int? TotalRecords { get; set; }
        public int? TotalPages => TotalRecords.HasValue ? (int)Math.Ceiling(TotalRecords.Value / (double)PageSize) : (int?)null;
    }


    public class PaginationUrlQuery
    {
        private const int maxPageSize = 100;
        public bool IncludeCount { get; set; } = false;
        public int? PageNumber { get; set; }
        private int _pageSize = 10;
        public int PageSize
        {
            get
            {
                return _pageSize;
            }
            set
            {
                _pageSize = (value < maxPageSize) ? value : maxPageSize;
            }
        }
    }

    public class PagedResult<T>
    {
        public PagedResult(IEnumerable<T> items, int pageNumber, int pageSize, int? totalRecords)
        {
            Results = new List<T>(items);
            PagingInfo = new PaginationModel
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords,             
            };
        }
        public List<T> Results { get; private set; }
        public PaginationModel PagingInfo { get; private set; }
    }
}
