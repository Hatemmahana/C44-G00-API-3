using Shared;
using Shared.Dtos;
using Shared.Enums;

namespace Services.Abstraction.Contracts
{
    public interface IProductService
    {
        // Get All Product
        Task<PaginatedResult<ProductResultDto>> GetAllProductAsync(ProductSpecificationParmeters parmeters);

        // Get All Product By ID
        Task<ProductResultDto> GetProductByIdAsync(int id);
        // Get All Brands
        Task<IEnumerable<BrandResultDto>> GetAllBrandsAsync();

        // Get All Types
        Task<IEnumerable<TypeResultDto>> GetAllTypeAsync();
    }
}
