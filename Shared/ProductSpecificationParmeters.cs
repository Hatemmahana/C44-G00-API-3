using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class ProductSpecificationParmeters
    {
        private const int defaulPageSize = 5;
        private const int maxpageSize=10 ;
        public int? TypeId {  get; set; }
        public int?BrandId { get; set; }
        public ProductSortingOptions Sort {  get; set; }
        public string? Search {  get; set; }
        public int PageIndex { get; set; } = 1;
        private int _pageSize=defaulPageSize;

        public int PageSize
        {
            get { return _pageSize; }
            set { _pageSize = value>maxpageSize?maxpageSize:value; }
        }


    }
}
