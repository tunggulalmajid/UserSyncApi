using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using UserSyncApi.Data;
using UserSyncApi.Models;

namespace UserSyncApi.Services
{
    public class SyncService
    {
        private readonly HttpClient _httpClient;
        private readonly AppDbContext _context;
        private readonly DummyProfileService _dummyProfileService;
        public SyncService(HttpClient httpClient, AppDbContext context, DummyProfileService dummyProfileService)
        {
            _httpClient = httpClient;
            _context = context;
            _dummyProfileService = dummyProfileService;
        }

        public async Task SyncUsersAsync()
        {
            await SyncFinancialData();
            await SyncProfileData();
        }

        private async Task SyncFinancialData()
        {
            var response = await _httpClient.GetAsync(
                "https://dummy-user-api-omega.vercel.app/api/users"
            );

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }
            );

            if (apiResponse == null)
                return;

            foreach (var user in apiResponse.Data)
            {
                var existing = await _context.Users
                    .FirstOrDefaultAsync(x => x.Id == user.Id);

                if (existing == null)
                {
                    _context.Users.Add(user);
                }
                else
                {
                    existing.Name = user.Name;
                    existing.Saldo = user.Saldo;
                    existing.Hutang = user.Hutang;
                    existing.NetWorth = user.NetWorth;
                    existing.CreatedAt = user.CreatedAt;
                    existing.UpdatedAt = user.UpdatedAt;
                }
            }

            await _context.SaveChangesAsync();
        }

        private async Task SyncProfileData()
        {
            var profiles = _dummyProfileService.GetProfiles();

            foreach (var profile in profiles)
            {
                var existing = await _context.UserProfiles
                    .FirstOrDefaultAsync(x => x.Id == profile.Id);

                if (existing == null)
                {
                    _context.UserProfiles.Add(profile);
                }
                else
                {
                    existing.Name = profile.Name;
                    existing.Age = profile.Age;
                    existing.Email = profile.Email;
                    existing.Address = profile.Address;
                    existing.PhoneNumber = profile.PhoneNumber;
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}