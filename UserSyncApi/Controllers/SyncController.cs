using Microsoft.AspNetCore.Mvc;
using UserSyncApi.Services;

namespace UserSyncApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SyncController : ControllerBase
    {
        private readonly SyncService _syncService;

        public SyncController(SyncService syncService)
        {
            _syncService = syncService;
        }

        [HttpPost]
        public async Task<IActionResult> Sync()
        {
            await _syncService.SyncUsersAsync();

            return Ok(new
            {
                success = true,
                message = "Sinkronisasi berhasil"
            });
        }
    }
}