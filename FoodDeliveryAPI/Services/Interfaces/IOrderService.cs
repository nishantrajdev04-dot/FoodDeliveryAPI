using FoodDeliveryAPI.DTOs;
using FoodDeliveryAPI.Models;

namespace FoodDeliveryAPI.Services.Interfaces
{
    public interface IOrderService
    {
        Task<Order> PlaceOrder(OrderDto dto);
        Task<List<Order>> GetOrders(int userId);
    }
}
