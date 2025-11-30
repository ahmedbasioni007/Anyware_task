using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Anyware_Task.Models;
using Anyware_Task.Services.Redius;
using Anyware_Task.DTOs;

namespace Anyware_Task.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly BasioContext _context;
        private readonly ICacheService _cache;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(BasioContext context, ICacheService cache, ILogger<OrdersController> logger)
        {
            _context = context;
            _cache = cache;
            _logger = logger;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<Orders>>> GetOrders()
        {
            return await _context.Orders.ToListAsync();
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<Orders>> GetOrders(Guid id)
        {
            _logger.LogInformation("Fetching order with id {OrderId}", id);

            string cacheKey = $"order:{id}";


            var cachedOrder = await _cache.GetAsync<Orders>(cacheKey);
            if (cachedOrder != null)
            {
                _logger.LogInformation("Order {OrderId} retrieved from cache", id);
                return cachedOrder;
            }


            var orders = await _context.Orders.FindAsync(id);
            if (orders == null)
            {
                _logger.LogWarning("Order with id {OrderId} not found", id);
                return NotFound();
            }


            await _cache.SetAsync(cacheKey, orders, TimeSpan.FromMinutes(5));
            _logger.LogInformation("Order {OrderId} cached for 5 minutes", id);

            _logger.LogInformation("Order with id {OrderId} retrieved successfully", id);
            return orders;
        }




        [HttpPost]
        public async Task<ActionResult<Orders>> PostOrders(CreateOrderDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var order = new Orders
            {
                OrderId = Guid.NewGuid(),
                CustomerName = dto.CustomerName,
                Product = dto.Product,
                Amount = dto.Amount,
                CreatedAt = DateTime.UtcNow
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOrders), new { id = order.OrderId }, order);
        }




        [HttpPut("{id}")]
        public async Task<IActionResult> PutOrders(Guid id, UpdateOrderDto dto)
        {
            if (id != dto.OrderId)
                return BadRequest("Mismatched Order ID");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound();

            order.CustomerName = dto.CustomerName;
            order.Product = dto.Product;
            order.Amount = dto.Amount;

            await _context.SaveChangesAsync();

            return NoContent();
        }



        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrders(Guid id)
        {
            _logger.LogInformation("Deleting order with id {OrderId}", id);

            var orders = await _context.Orders.FindAsync(id);
            if (orders == null)
            {
                _logger.LogWarning("Order with id {OrderId} not found", id);
                return NotFound();
            }


            _context.Orders.Remove(orders);
            await _context.SaveChangesAsync();


            await _cache.RemoveAsync($"order:{id}");
            _logger.LogInformation("Order {OrderId} removed from cache", id);

            _logger.LogInformation("Order {OrderId} deleted successfully", id);
            return NoContent();
        }

    }
}
