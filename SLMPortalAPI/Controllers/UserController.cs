using Microsoft.AspNetCore.Mvc;
using SLMPortalAPI.Models;

namespace SLMPortalAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly DataContext _context;
        public UserController(DataContext context)
        {
            _context = context;
        }
        [HttpGet("{user}")]
        public async Task<ActionResult<IEnumerable<User>>> GetUser(string user)
        {
            var result = await _context.Users.FromSqlRaw($"HRDB_GetUserByName_Limited '{user}'").ToListAsync();
            return Ok(result);
        }

        [HttpGet("{Role}")]
        public async Task<ActionResult<IEnumerable<FunctionUser>>> GetUsersByFunctionRole(string Role)
        {
            var result = await _context.FunctionUsers.FromSqlRaw($"HRDB_GetUsersByFunctionRole '{Role}'").ToListAsync();
            return Ok(result);
        }
    }
}
