using Domain;
using Domain.Entities.ProductModule;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specification
{
    public class ProductCountSpecification : BaseSpecification<Product, int>
    {
        public ProductCountSpecification(ProductSpecificationParmeters parmeters) : base(p => (!parmeters.TypeId.HasValue || p.TypeId == parmeters.TypeId) &&
          (!parmeters.BrandId.HasValue || p.BrandId == parmeters.BrandId) &&
         string.IsNullOrEmpty(parmeters.Search) || p.Name.ToLower().Contains(parmeters.Search.ToLower()))
        {

        }
      
    }
}
