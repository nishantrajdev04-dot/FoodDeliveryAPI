using FoodDeliveryAPI.Data;
using FoodDeliveryAPI.DTOs;
using FoodDeliveryAPI.Models;
using FoodDeliveryAPI.Repositories.Interfaces;
using FoodDeliveryAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FoodDeliveryAPI.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly AppDbContext _context;

        public OrderService(IOrderRepository orderRepository,AppDbContext context)
        {
            _orderRepository = orderRepository;
            _context = context;
        }
        public async Task<List<Order>> GetOrders(int userId)
        {
            return await _orderRepository.GetOrdersByUser(userId);
        }

        public async Task<Order> PlaceOrder(OrderDto dto)
        {
            var item =await _context.MenuItems.FindAsync(dto.MenuItemId);

            if (item == null)
                throw new Exception("Item not found");

            var order = new Order
            {
                UserId = dto.UserId,
                MenuItemId = dto.MenuItemId,
                Quantity = dto.Quantity,
                TotalPrice = item.Price * dto.Quantity
            };

            return await _orderRepository.AddOrder(order);
        }
    }
}
