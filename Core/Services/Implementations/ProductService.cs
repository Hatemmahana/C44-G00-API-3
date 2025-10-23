using AutoMapper;
using Domain.Contracts;
using Domain.Entities.ProductModule;
using Services.Abstraction.Contracts;
using Services.Specification;
using Shared;
using Shared.Dtos;
using Shared.Enums;

namespace Services.Implementations
{
    public class ProductService(IUnitOfWork _unitOfWork,IMapper _mapper) : IProductService
    {
        // IUnitOfWork ==> GenericRepo ==> GetAllBrands() ==> IEnumerable <ProductBrand>
        // Mapping [ IEnumerable <ProductBrand> ==> IEnumerable <BrandResultDto> ] [ AutoMapper ] 
        public async Task<IEnumerable<BrandResultDto>> GetAllBrandsAsync()
        {
            
            var brands = await _unitOfWork.GetRepository<ProductBrand,int>().GetAllAsync();
            var brandsResult = _mapper.Map<IEnumerable<BrandResultDto>>(brands);
            return brandsResult;
        }

        public async Task<PaginatedResult<ProductResultDto>> GetAllProductAsync(ProductSpecificationParmeters parmeters)

        {
            var productRepo = _unitOfWork.GetRepository<Product, int>();

            var Specification = new ProductwithBrandandTypeSpecification(parmeters );
            var products =  await productRepo.GetAllAsync(Specification);
            var productsResult = _mapper.Map<IEnumerable<ProductResultDto>>(products);

            var PageSize = productsResult.Count();
            var countSpecifications = new ProductCountSpecification(parmeters);
            var totalCount = await productRepo.CountAsync(countSpecifications);
            return new PaginatedResult<ProductResultDto>(parmeters.PageIndex,PageSize,totalCount,productsResult);


        }
        public async Task<IEnumerable<TypeResultDto>> GetAllTypeAsync()
        {
            var types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
            var typesResult = _mapper.Map<IEnumerable<TypeResultDto>>(types);
            return typesResult;
        }


        public async Task<ProductResultDto> GetProductByIdAsync(int id)

        {
            var Specification = new ProductwithBrandandTypeSpecification(id);
            var product =  await _unitOfWork.GetRepository<Product,int>().GetByIdAsync(Specification);
            var productResult = _mapper.Map<ProductResultDto>(product);
            return productResult;
        }

       
    }
}
