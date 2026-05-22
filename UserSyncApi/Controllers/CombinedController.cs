using Microsoft.AspNetCore.Mvc;
using UserSyncApi.Models;
using UserSyncApi.Data;
using Microsoft.EntityFrameworkCore;

namespace UserSyncApi.Controllers
{
    [ApiController]
    [Route("api/combined-users")]
    public class CombinedUsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CombinedUsersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await (
                from user in _context.Users
                join profile in _context.UserProfiles
                    on user.Id equals profile.Id
                select new CombinedUserDto
                {
                    Id = user.Id,
                    Name = profile.Name,
                    Age = profile.Age,
                    Email = profile.Email,
                    Address = profile.Address,
                    PhoneNumber = profile.PhoneNumber,
                    Saldo = user.Saldo,
                    Hutang = user.Hutang,
                    NetWorth = user.NetWorth
                }
            ).ToListAsync();

            return Ok(new
            {
                success = true,
                count = result.Count,
                data = result
            });
        }
    }

}
