    using Microsoft.EntityFrameworkCore;
    using UserSyncApi.Models;

    namespace UserSyncApi.Data
    {
        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options)
                : base(options)
            {
            }

            public DbSet<UserEntity> Users => Set<UserEntity>();

            public DbSet<UserProfileEntity> UserProfiles => Set<UserProfileEntity>();
        }
    }