using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")] // localhost:5001/api/Members
    [ApiController]
    public class MembersController(AppDBContext context) : ControllerBase
    {
        // Get All the Members
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<AppUser>>> GetMembers()
        {
            var Members = await context.Users.ToListAsync();
            return Members;
        }

        // Get Member by ID
        [HttpGet("{id}")] // localhost:5001/api/Members/bob-id
        public async Task<ActionResult<AppUser>> GetMember(string id)
        {
            var member = await context.Users.FindAsync(id);
            if (member == null) return NotFound();
            return member;
        }

    }
}
