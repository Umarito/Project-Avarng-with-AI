using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WebApi.DTOs;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProductAttributesController(IProductAttributeService ProductAttributeService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<Response<string>> AddProductAttributeAsync(ProductAttributeInsertDto ProductAttribute)
    {
        return await ProductAttributeService.AddProductAttributeAsync(ProductAttribute);
    }
    [HttpPut("{ProductAttributeId}")]
    [Authorize(Roles = "Admin")]
    public async Task<Response<string>> UpdateAsync(int ProductAttributeId,ProductAttributeUpdateDto ProductAttribute)
    {
        return await ProductAttributeService.UpdateAsync(ProductAttributeId,ProductAttribute);
    }
    [HttpDelete("{ProductAttributeId}")]
    [Authorize(Roles = "Admin")]
    public async Task<Response<string>> DeleteAsync(int ProductAttributeId)
    {
        return await ProductAttributeService.DeleteAsync(ProductAttributeId);
    }
    [HttpGet]
    [Authorize(Roles = "Admin,Manager,User")]
    public async Task<PagedResult<ProductAttributeGetDto>> GetAllProductAttributes([FromQuery] ProductAttributeFilter filter, [FromQuery] PagedQuery pagedQuery,CancellationToken token)
    {
        return await ProductAttributeService.GetAllProductAttributesAsync(filter, pagedQuery,token);   
    }
    
    [HttpGet("{ProductAttributeId}")]
    [Authorize(Roles = "Admin,Manager,User")]
    public async Task<Response<ProductAttributeGetDto>> GetProductAttributeByIdAsync(int ProductAttributeId)
    {
        return await ProductAttributeService.GetProductAttributeByIdAsync(ProductAttributeId);
    }
}

