using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WebApi.DTOs;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class OrdersController(IOrderService OrderService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<Response<string>> AddOrderAsync(OrderInsertDto Order)
    {
        return await OrderService.AddOrderAsync(Order);
    }
    [HttpPut("{OrderId}")]
    [Authorize(Roles = "Admin")]
    public async Task<Response<string>> UpdateAsync(int OrderId,OrderUpdateDto Order)
    {
        return await OrderService.UpdateAsync(OrderId,Order);
    }
    [HttpDelete("{OrderId}")]
    [Authorize(Roles = "Admin")]
    public async Task<Response<string>> DeleteAsync(int OrderId)
    {
        return await OrderService.DeleteAsync(OrderId);
    }
    [HttpGet]
    [Authorize(Roles = "Admin,Manager,User")]
    public async Task<PagedResult<OrderGetDto>> GetAllOrders([FromQuery] OrderFilter filter, [FromQuery] PagedQuery pagedQuery,CancellationToken token)
    {
        return await OrderService.GetAllOrdersAsync(filter, pagedQuery,token);   
    }
    
    [HttpGet("{OrderId}")]
    [Authorize(Roles = "Admin,Manager,User")]
    public async Task<Response<OrderGetDto>> GetOrderByIdAsync(int OrderId)
    {
        return await OrderService.GetOrderByIdAsync(OrderId);
    }
}

