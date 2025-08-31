using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BranchesAPI.Data;
using BranchesAPI.Models;

namespace BranchesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BranchesController(AppDbContext context)
        {
            _context = context;
        }

        // إنشاء فرع
        [HttpPost]
        public async Task<IActionResult> CreateBranch([FromBody] Branch branch)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Branches.Add(branch);
            await _context.SaveChangesAsync();

            return Ok(branch);
        }

        // تحديث فرع
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBranch(int id, [FromBody] Branch updatedBranch)
        {
            var existingBranch = await _context.Branches.FindAsync(id);
            if (existingBranch == null)
                return NotFound();

            existingBranch.BranchName = updatedBranch.BranchName;
            existingBranch.Address = updatedBranch.Address;
            existingBranch.BookingUnits = updatedBranch.BookingUnits;
            existingBranch.Status = updatedBranch.Status;

            await _context.SaveChangesAsync();
            return Ok(existingBranch);
        }

        // حذف فرع
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBranch(int id)
        {
            var branch = await _context.Branches.FindAsync(id);
            if (branch == null)
                return NotFound();

            _context.Branches.Remove(branch);
            await _context.SaveChangesAsync();
            return Ok();
        }

        // جلب الفروع مع الفلترة والتقسيم
        [HttpGet]
        public async Task<IActionResult> GetBranches(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] string? branchName = null,
            [FromQuery] string? status = null)
        {
            // حماية من القيم الخاطئة
            if (pageNumber <= 0 || pageSize <= 0)
                return BadRequest("Invalid page number or page size.");

            var query = _context.Branches.AsQueryable();

            // فلترة بالاسم المحدد
            if (!string.IsNullOrEmpty(branchName))
            {
                query = query.Where(b =>
                    b.BranchName != null &&
                    b.BranchName.Contains(branchName));
            }

            // فلترة بالحالة
            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(b =>
                    b.Status != null &&
                    b.Status.Contains(status));
            }

            // فلترة عامة بالبحث
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(b =>
                    (b.BranchName != null && b.BranchName.Contains(search)) ||
                    (b.Address != null && b.Address.Contains(search))
                );
            }

            // العد الإجمالي
            var totalCount = await query.CountAsync();

            // التقسيم مع ترتيب بالـ Id لتفادي العشوائية
            var branches = await query
                .OrderBy(b => b.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // الإرجاع بشكل منظم
            return Ok(new
            {
                totalCount,
                pageNumber,
                pageSize,
                data = branches
            });
        }
    }
}
