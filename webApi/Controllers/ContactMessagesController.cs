using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WebApi.DTOs;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ContactMessagesController(IContactMessageService ContactMessageService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<Response<string>> AddContactMessageAsync(ContactMessageInsertDto ContactMessage)
    {
        return await ContactMessageService.AddContactMessageAsync(ContactMessage);
    }
    [HttpPut("{ContactMessageId}")]
    [Authorize(Roles = "Admin")]
    public async Task<Response<string>> UpdateAsync(int ContactMessageId,ContactMessageUpdateDto ContactMessage)
    {
        return await ContactMessageService.UpdateAsync(ContactMessageId,ContactMessage);
    }
    [HttpDelete("{ContactMessageId}")]
    [Authorize(Roles = "Admin")]
    public async Task<Response<string>> DeleteAsync(int ContactMessageId)
    {
        return await ContactMessageService.DeleteAsync(ContactMessageId);
    }
    [HttpGet]
    [Authorize(Roles = "Admin,Manager,User")]
    public async Task<Response<List<ContactMessageGetDto>>> GetAllContactMessages()
    {
        return await ContactMessageService.GetAllContactMessagesAsync();   
    }
    
    [HttpGet("{ContactMessageId}")]
    [Authorize(Roles = "Admin,Manager,User")]
    public async Task<Response<ContactMessageGetDto>> GetContactMessageByIdAsync(int ContactMessageId)
    {
        return await ContactMessageService.GetContactMessageByIdAsync(ContactMessageId);
    }
}

