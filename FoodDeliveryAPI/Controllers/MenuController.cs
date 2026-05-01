using FoodDeliveryAPI.Data;
using FoodDeliveryAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliveryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MenuController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult AddItem(MenuItem item)
        {
            _context.MenuItems.Add(item);
            _context.SaveChanges();
            return Ok(item);
        }

        [HttpGet("{restaurantId}")]
        public IActionResult GetMenu(int restaurantId)
        {
            var items = _context.MenuItems
                .Where(x => x.RestaurantId == restaurantId)
                .ToList();

            return Ok(items);
        }

    }
}
