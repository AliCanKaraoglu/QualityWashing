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
    public class MachinesController : ControllerBase
    {
        private readonly ProjectDbContext _context;

        public MachinesController(ProjectDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out int userId) ? userId : 0;
        }

        // Tum makineleri veya sadece belirli tiptekileri (Washing, Drying, Squeezing) getirir
        [HttpGet]
        public IActionResult GetAll([FromQuery] string machineType = null)
        {
            var query = _context.Machines.Where(x => !x.IsDeleted);

            if (!string.IsNullOrWhiteSpace(machineType))
            {
                query = query.Where(x => x.MachineType == machineType);
            }

            var list = query.OrderBy(x => x.MachineName).ToList();
            return Ok(list);
        }

        [HttpPost]
        public IActionResult Add([FromBody] Machine machine)
        {
            int userId = GetCurrentUserId();
            machine.CreatedUserId = userId;
            machine.CreatedDate = DateTime.Now;
            machine.LastUpdatedUserId = userId;
            machine.LastUpdatedDate = DateTime.Now;
            machine.Status = true;
            machine.IsDeleted = false;

            _context.Machines.Add(machine);
            _context.SaveChanges();
            return Ok(machine);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Machine updatedMachine)
        {
            var existing = _context.Machines.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
            if (existing == null) return NotFound("Machine not found.");

            existing.MachineName = updatedMachine.MachineName;
            existing.MachineType = updatedMachine.MachineType;
            existing.LastUpdatedUserId = GetCurrentUserId();
            existing.LastUpdatedDate = DateTime.Now;

            _context.SaveChanges();
            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = _context.Machines.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
            if (existing == null) return NotFound("Machine not found.");

            existing.IsDeleted = true;
            existing.Status = false;
            existing.LastUpdatedUserId = GetCurrentUserId();
            existing.LastUpdatedDate = DateTime.Now;

            _context.SaveChanges();
            return Ok(new { message = "Deleted successfully." });
        }
    }
}