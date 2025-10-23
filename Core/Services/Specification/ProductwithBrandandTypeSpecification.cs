using Domain.Entities.ProductModule;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Shared;
using Shared.Enums;


namespace Services.Specification
{
    internal class ProductwithBrandandTypeSpecification:BaseSpecification<Product,int>
    {
        public ProductwithBrandandTypeSpecification(ProductSpecificationParmeters parmeters)
        :base(p=>(!parmeters.TypeId.HasValue || p.TypeId == parmeters.TypeId)&&
          (!parmeters.BrandId.HasValue || p.BrandId == parmeters.BrandId)&&
         string.IsNullOrEmpty(parmeters.Search)||p.Name.ToLower().Contains(parmeters.Search.ToLower()  ))
        

        {
            AddIncludes(p => p.ProductBrand);
            AddIncludes(p => p.ProductType);

            switch (parmeters.Sort)
            {
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
              
               case ProductSortingOptions.PriceDesc:
                    AddOrderByDescending(p => p.Price);
                    break;
               case ProductSortingOptions.NameDesc:
                        AddOrderByDescending(p => p.Name);
               break;
               case ProductSortingOptions.NameAsc:
                        AddOrderBy(p => p.Name);
                  break;

                default:

                    break;
            }
            ApplyPagination(parmeters.PageSize, parmeters.PageIndex);
            

            
        }
        public ProductwithBrandandTypeSpecification(int id) : base(p => p.Id == id)
        {
            AddIncludes(p => p.ProductBrand);
            AddIncludes(p => p.ProductType);
        }

  
}
}
