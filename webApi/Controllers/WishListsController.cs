using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WebApi.DTOs;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class WishlistsController(IWishlistService WishlistService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<Response<string>> AddWishlistAsync(WishlistInsertDto Wishlist)
    {
        return await WishlistService.AddWishlistAsync(Wishlist);
    }
    [HttpPut("{WishlistId}")]
    [Authorize(Roles = "Admin")]
    public async Task<Response<string>> UpdateAsync(int WishlistId,WishlistUpdateDto Wishlist)
    {
        return await WishlistService.UpdateAsync(WishlistId,Wishlist);
    }
    [HttpDelete("{WishlistId}")]
    [Authorize(Roles = "Admin,User")]
    public async Task<Response<string>> DeleteAsync(int WishlistId)
    {
        return await WishlistService.DeleteAsync(WishlistId);
    }
    [HttpGet]
    [Authorize(Roles = "Admin,Manager,User")]
    public async Task<Response<List<WishlistGetDto>>> GetAllWishlists()
    {
        return await WishlistService.GetAllWishlistsAsync();   
    }
    
    [HttpGet("{WishlistId}")]
    [Authorize(Roles = "Admin,Manager,User")]
    public async Task<Response<WishlistGetDto>> GetWishlistByIdAsync(int WishlistId)
    {
        return await WishlistService.GetWishlistByIdAsync(WishlistId);
    }
}



