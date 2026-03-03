using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WebApi.DTOs;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CartsController(ICartService CartService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Admin,Manager,User")]
    public async Task<Response<string>> AddCartAsync(CartInsertDto Cart)
    {
        return await CartService.AddCartAsync(Cart);
    }
    [HttpPut("{CartId}")]
    [Authorize(Roles = "Admin")]
    public async Task<Response<string>> UpdateAsync(int CartId,CartUpdateDto Cart)
    {
        return await CartService.UpdateAsync(CartId,Cart);
    }
    [HttpDelete("{CartId}")]
    [Authorize(Roles = "Admin")]
    public async Task<Response<string>> DeleteAsync(int CartId)
    {
        return await CartService.DeleteAsync(CartId);
    }
    [HttpGet]
    [Authorize(Roles = "Admin,Manager,User")]
    public async Task<Response<List<CartGetDto>>> GetAllCarts()
    {
        return await CartService.GetAllCartsAsync();   
    }
    
    [HttpGet("{CartId}")]
    [Authorize(Roles = "Admin,Manager,User")]
    public async Task<Response<CartGetDto>> GetCartByIdAsync(int CartId)
    {
        return await CartService.GetCartByIdAsync(CartId);
    }
}


