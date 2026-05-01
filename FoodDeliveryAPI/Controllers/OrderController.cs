using FoodDeliveryAPI.DTOs;
using FoodDeliveryAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliveryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _service;
        public OrderController(IOrderService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder(OrderDto dto)
        {
            var result = await _service.PlaceOrder(dto);
            return Ok(result);
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetOrders(int userId)
        {
            var result = await _service.GetOrders(userId);
            return Ok(result);
        }
    }
}
