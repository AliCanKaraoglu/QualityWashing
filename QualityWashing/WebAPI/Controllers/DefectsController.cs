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
    public class DefectsController : ControllerBase
    {
        private readonly ProjectDbContext _context;

        public DefectsController(ProjectDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out int userId) ? userId : 0;
        }

        // Tum hatalari veya sadece belirli bolume (Zemin, Random, E-flow, Notr) ait olanlari sira numarasina gore getirir
        [HttpGet]
        public IActionResult GetAll([FromQuery] string section = null)
        {
            var query = _context.Defects.Where(x => !x.IsDeleted);

            if (!string.IsNullOrWhiteSpace(section))
            {
                query = query.Where(x => x.Section == section);
            }

            var list = query.OrderBy(x => x.SortOrder).ToList();
            return Ok(list);
        }

        [HttpPost]
        public IActionResult Add([FromBody] Defect defect)
        {
            int userId = GetCurrentUserId();
            defect.CreatedUserId = userId;
            defect.CreatedDate = DateTime.Now;
            defect.LastUpdatedUserId = userId;
            defect.LastUpdatedDate = DateTime.Now;
            defect.Status = true;
            defect.IsDeleted = false;

            _context.Defects.Add(defect);
            _context.SaveChanges();
            return Ok(defect);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Defect updatedDefect)
        {
            var existing = _context.Defects.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
            if (existing == null) return NotFound("Defect not found.");

            existing.DefectName = updatedDefect.DefectName;
            existing.IsDefect = updatedDefect.IsDefect;
            existing.SortOrder = updatedDefect.SortOrder;
            existing.Section = updatedDefect.Section;
            existing.ColorCode = updatedDefect.ColorCode;
            existing.LastUpdatedUserId = GetCurrentUserId();
            existing.LastUpdatedDate = DateTime.Now;

            _context.SaveChanges();
            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = _context.Defects.FirstOrDefault(x => x.Id == id && !x.IsDeleted);
            if (existing == null) return NotFound("Defect not found.");

            existing.IsDeleted = true;
            existing.Status = false;
            existing.LastUpdatedUserId = GetCurrentUserId();
            existing.LastUpdatedDate = DateTime.Now;

            _context.SaveChanges();
            return Ok(new { message = "Deleted successfully." });
        }
    }
}