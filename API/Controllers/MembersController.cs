using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")] //localhost:5001/api/members
    [ApiController]
    public class MembersController(AppDbContext dbContext) : ControllerBase
    {
        [HttpGet]
        [Route("health")]
        public ActionResult<string> GetHealth()
        {
            return Ok("Healthy upstream");
        }


        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<AppUser>>> GetAll()
        {
            var members = await dbContext.Users.ToListAsync();
            return members;
        }

        [HttpGet("id")]
        public async Task<ActionResult<AppUser>> GetMemberById(string id)
        {
            var member = await dbContext.Users.FirstOrDefaultAsync(item => item.Id == id);
            if (member == null) return NotFound();
            return member;
        }
    }
}
