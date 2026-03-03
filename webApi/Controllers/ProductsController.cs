using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WebApi.DTOs;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductService ProductService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<Response<string>> AddProductAsync(ProductInsertDto Product)
    {
        return await ProductService.AddProductAsync(Product);
    }
    [HttpPut("{ProductId}")]
    [Authorize(Roles = "Admin")]
    public async Task<Response<string>> UpdateAsync(int ProductId,ProductUpdateDto Product)
    {
        return await ProductService.UpdateAsync(ProductId,Product);
    }
    [HttpDelete("{ProductId}")]
    [Authorize(Roles = "Admin")]
    public async Task<Response<string>> DeleteAsync(int ProductId)
    {
        return await ProductService.DeleteAsync(ProductId);
    }
    [HttpGet]
    [Authorize(Roles = "Admin,Manager,User")]
    public async Task<PagedResult<ProductGetDto>> GetAllProducts([FromQuery] ProductFilter filter, [FromQuery] PagedQuery pagedQuery,CancellationToken token)
    {
        return await ProductService.GetAllProductsAsync(filter, pagedQuery,token);   
    }
    
    [HttpGet("{ProductId}")]
    [Authorize(Roles = "Admin,Manager,User")]
    public async Task<Response<ProductGetDto>> GetProductByIdAsync(int ProductId)
    {
        return await ProductService.GetProductByIdAsync(ProductId);
    }
}

