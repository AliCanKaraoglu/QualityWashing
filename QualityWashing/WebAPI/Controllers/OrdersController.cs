using System;
using System.Linq;
using System.Security.Claims;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly ProjectDbContext _context;

        public OrdersController(ProjectDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out int userId) ? userId : 0;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var list = _context.Orders
                .Where(x => !x.IsDeleted)
                .OrderByDescending(x => x.Id)
                .ToList();
            return Ok(list);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var order = _context.Orders.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
            if (order == null) return NotFound("Order not found.");
            return Ok(order);
        }

        [HttpPost]
        public IActionResult Add([FromBody] Order order)
        {
            if (string.IsNullOrWhiteSpace(order.OrderNumber))
                return BadRequest("OrderNumber is required.");

            bool exists = _context.Orders.Any(x => x.OrderNumber == order.OrderNumber && !x.IsDeleted);
            if (exists)
                return BadRequest("This OrderNumber already exists.");

            int userId = GetCurrentUserId();
            order.CreatedUserId = userId;
            order.CreatedDate = DateTime.Now;
            order.LastUpdatedUserId = userId;
            order.LastUpdatedDate = DateTime.Now;
            order.Status = true;
            order.IsDeleted = false;

            _context.Orders.Add(order);
            _context.SaveChanges();
            return Ok(order);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Order updatedOrder)
        {
            var existing = _context.Orders.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
            if (existing == null) return NotFound("Order not found.");

            // Kural: OrderNumber degistirilemez, sadece ModelName ve FabricType guncellenir
            existing.ModelName = updatedOrder.ModelName;
            existing.FabricType = updatedOrder.FabricType;
            existing.LastUpdatedUserId = GetCurrentUserId();
            existing.LastUpdatedDate = DateTime.Now;

            _context.SaveChanges();
            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = _context.Orders.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
            if (existing == null) return NotFound("Order not found.");

            // Soft Delete: Veritabanindan silmiyoruz, IsDeleted = true yapiyoruz
            existing.IsDeleted = true;
            existing.Status = false;
            existing.LastUpdatedUserId = GetCurrentUserId();
            existing.LastUpdatedDate = DateTime.Now;

            _context.SaveChanges();
            return Ok(new { message = "Deleted successfully." });
        }
    }
}