using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using DataAccess.Concrete.EntityFramework.Contexts;
using Entities.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QualityControlsController : ControllerBase
    {
        private readonly ProjectDbContext _context;

        public QualityControlsController(ProjectDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out int userId) ? userId : 0;
        }

        
        [HttpGet("users-by-group/{groupName}")]
        public IActionResult GetUsersByGroup(string groupName)
        {
            var group = _context.Groups
                .FirstOrDefault(g => g.GroupName.ToLower() == groupName.ToLower());

            if (group == null)
                return Ok(new List<object>());

            var userIds = _context.UserGroups
                .Where(ug => ug.GroupId == group.Id)
                .Select(ug => ug.UserId)
                .ToList();

            var users = _context.Users
                .Where(u => userIds.Contains(u.UserId) && u.Status)
                .Select(u => new
                {
                    id = u.UserId,
                    fullName = u.FullName
                })
                .ToList();

            return Ok(users);
        }

        
        [HttpPost("start")]
        public IActionResult StartControl([FromBody] QualityControl control)
        {
            if (string.IsNullOrWhiteSpace(control.Section) ||
                control.OrderId <= 0 ||
                control.WashingMachineId <= 0 ||
                control.DryingMachineId <= 0 ||
                control.SqueezingMachineId <= 0 ||
                control.MachineOperatorId <= 0 ||
                control.SectionManagerId <= 0 ||
                control.TotalProductCount <= 0 ||
                string.IsNullOrWhiteSpace(control.TarpaulinNumber))
            {
                return BadRequest("All fields are required.");
            }

            int userId = GetCurrentUserId();
            control.CreatedUserId = userId;
            control.CreatedDate = DateTime.Now;
            control.LastUpdatedUserId = userId;
            control.LastUpdatedDate = DateTime.Now;
            control.Status = true;
            control.IsDeleted = false;
            control.IsFinished = false;
            control.DurationSeconds = 0;

            _context.QualityControls.Add(control);
            _context.SaveChanges();

            return Ok(control);
        }

        
        [HttpGet("{controlId}/summary")]
        public IActionResult GetSummary(int controlId)
        {
            var summary = BuildControlSummary(controlId);
            if (summary == null) return NotFound("Quality control not found.");
            return Ok(summary);
        }

        
        [HttpPost("{controlId}/add-defect/{defectId}")]
        public IActionResult AddDefect(int controlId, int defectId)
        {
            var control = _context.QualityControls
                .FirstOrDefault(x => x.Id == controlId && !x.IsDeleted);
            if (control == null) return NotFound("Quality control not found.");

            int checkedCount = _context.QualityControlDetails
                .Count(x => x.QualityControlId == controlId && !x.IsDeleted);

            
            if (checkedCount >= control.TotalProductCount)
                return BadRequest("Checked product count cannot exceed total product count.");

            int userId = GetCurrentUserId();
            var detail = new QualityControlDetail
            {
                QualityControlId = controlId,
                DefectId = defectId,
                CreatedUserId = userId,
                CreatedDate = DateTime.Now,
                LastUpdatedUserId = userId,
                LastUpdatedDate = DateTime.Now,
                Status = true,
                IsDeleted = false
            };

            _context.QualityControlDetails.Add(detail);
            _context.SaveChanges();

            return Ok(BuildControlSummary(controlId));
        }

        
        [HttpDelete("{controlId}/remove-defect/{defectId}")]
        public IActionResult RemoveDefect(int controlId, int defectId)
        {
            var detail = _context.QualityControlDetails
                .Where(x => x.QualityControlId == controlId && x.DefectId == defectId && !x.IsDeleted)
                .OrderByDescending(x => x.Id)
                .FirstOrDefault();

            if (detail == null) return NotFound("Defect record not found.");

            detail.IsDeleted = true;
            detail.Status = false;
            detail.LastUpdatedUserId = GetCurrentUserId();
            detail.LastUpdatedDate = DateTime.Now;

            _context.SaveChanges();

            return Ok(BuildControlSummary(controlId));
        }

        
        [HttpPost("{controlId}/finish")]
        public IActionResult FinishControl(int controlId, [FromBody] FinishControlRequest request)
        {
            var control = _context.QualityControls
                .FirstOrDefault(x => x.Id == controlId && !x.IsDeleted);
            if (control == null) return NotFound("Quality control not found.");

            if (!string.IsNullOrEmpty(request.ManagerEvaluation) && request.ManagerEvaluation.Length > 250)
                return BadRequest("Manager evaluation cannot exceed 250 characters.");

            var details = _context.QualityControlDetails
                .Where(x => x.QualityControlId == controlId && !x.IsDeleted)
                .ToList();

            int checkedCount = details.Count;
            double minRequired = control.TotalProductCount * 0.10;

            
            if (checkedCount < minRequired)
                return BadRequest("Checked product count cannot be less than 10% of total product count.");

            var defectIds = details.Select(d => d.DefectId).Distinct().ToList();
            var defectMap = _context.Defects
                .Where(d => defectIds.Contains(d.Id))
                .ToDictionary(d => d.Id, d => d.IsDefect);

            int defectiveCount = details.Count(d => defectMap.ContainsKey(d.DefectId) && defectMap[d.DefectId]);
            double totalDefectPercentage = checkedCount == 0 ? 0 : ((double)defectiveCount / checkedCount) * 100;

            
            control.ResultStatus = totalDefectPercentage < 15 ? "Passed" : "Failed";
            control.DurationSeconds = request.DurationSeconds;
            control.ManagerEvaluation = request.ManagerEvaluation;
            control.Decision = request.Decision;
            control.IsFinished = true;
            control.LastUpdatedUserId = GetCurrentUserId();
            control.LastUpdatedDate = DateTime.Now;

            _context.SaveChanges();

            return Ok(new
            {
                message = "Saved successfully.",
                resultStatus = control.ResultStatus,
                totalDefectPercentage = Math.Round(totalDefectPercentage, 2),
                control
            });
        }

        
        private object BuildControlSummary(int controlId)
        {
            var control = _context.QualityControls
                .FirstOrDefault(x => x.Id == controlId && !x.IsDeleted);
            if (control == null) return null;

            var order = _context.Orders.FirstOrDefault(o => o.Id == control.OrderId);
            var details = _context.QualityControlDetails
                .Where(x => x.QualityControlId == controlId && !x.IsDeleted)
                .ToList();

            int checkedCount = details.Count;
            var allDefects = _context.Defects.Where(d => !d.IsDeleted).ToDictionary(d => d.Id, d => d);

            int defectiveCount = 0;
            var items = new List<object>();

            var grouped = details.GroupBy(d => d.DefectId);
            foreach (var group in grouped)
            {
                if (!allDefects.ContainsKey(group.Key)) continue;

                var defect = allDefects[group.Key];
                int count = group.Count();
                if (defect.IsDefect) defectiveCount += count;

                
                double percentage = (!defect.IsDefect || checkedCount == 0)
                    ? 0
                    : Math.Round(((double)count / checkedCount) * 100, 1);

                items.Add(new
                {
                    defectId = defect.Id,
                    defectName = defect.DefectName,
                    isDefect = defect.IsDefect,
                    count,
                    percentage
                });
            }

            double totalDefectPercentage = checkedCount == 0
                ? 0
                : Math.Round(((double)defectiveCount / checkedCount) * 100, 1);

            return new
            {
                controlId = control.Id,
                section = control.Section,
                orderNumber = order != null ? order.OrderNumber : "",
                totalProductCount = control.TotalProductCount,
                checkedCount,
                defectiveCount,
                totalDefectPercentage,
                items
            };
        }
    }

    public class FinishControlRequest
    {
        public int DurationSeconds { get; set; }
        public string ManagerEvaluation { get; set; }
        public string Decision { get; set; } 
    }
}