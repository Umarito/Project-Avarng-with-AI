using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WebApi.DTOs;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PagesController(IPageService PageService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<Response<string>> AddPageAsync(PageInsertDto Page)
    {
        return await PageService.AddPageAsync(Page);
    }
    [HttpPut("{PageId}")]
    [Authorize(Roles = "Admin")]
    public async Task<Response<string>> UpdateAsync(int PageId,PageUpdateDto Page)
    {
        return await PageService.UpdateAsync(PageId,Page);
    }
    [HttpDelete("{PageId}")]
    [Authorize(Roles = "Admin")]
    public async Task<Response<string>> DeleteAsync(int PageId)
    {
        return await PageService.DeleteAsync(PageId);
    }
    [HttpGet]
    [Authorize(Roles = "Admin,Manager,User")]
    public async Task<PagedResult<PageGetDto>> GetAllPages([FromQuery] PageSMSFilter filter, [FromQuery] PagedQuery pagedQuery,CancellationToken token)
    {
        return await PageService.GetAllPagesAsync(filter, pagedQuery,token);   
    }
    
    [HttpGet("{PageId}")]
    [Authorize(Roles = "Admin,Manager,User")]
    public async Task<Response<PageGetDto>> GetPageByIdAsync(int PageId)
    {
        return await PageService.GetPageByIdAsync(PageId);
    }
}

