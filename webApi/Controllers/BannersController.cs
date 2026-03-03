using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WebApi.DTOs;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BannersController(IBannerService BannerService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<Response<string>> AddBannerAsync(BannerInsertDto Banner)
    {
        return await BannerService.AddBannerAsync(Banner);
    }
    [HttpPut("{BannerId}")]
    [Authorize(Roles = "Admin")]
    public async Task<Response<string>> UpdateAsync(int BannerId,BannerUpdateDto Banner)
    {
        return await BannerService.UpdateAsync(BannerId,Banner);
    }
    [HttpDelete("{BannerId}")]
    [Authorize(Roles = "Admin")]
    public async Task<Response<string>> DeleteAsync(int BannerId)
    {
        return await BannerService.DeleteAsync(BannerId);
    }
    [HttpGet]
    [Authorize(Roles = "Admin,Manager,User")]
    public async Task<PagedResult<BannerGetDto>> GetAllBanners([FromQuery] BannerFilter filter, [FromQuery] PagedQuery pagedQuery,CancellationToken token)
    {
        return await BannerService.GetAllBannersAsync(filter, pagedQuery,token);   
    }
    
    [HttpGet("{BannerId}")]
    [Authorize(Roles = "Admin,Manager,User")]
    public async Task<Response<BannerGetDto>> GetBannerByIdAsync(int BannerId)
    {
        return await BannerService.GetBannerByIdAsync(BannerId);
    }
}

