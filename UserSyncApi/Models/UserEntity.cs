using System.ComponentModel.DataAnnotations;

namespace UserSyncApi.Models
{
    public class UserEntity
    {
        [Key]
        public string Id { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public decimal Saldo { get; set; }

        public decimal Hutang { get; set; }

        public decimal NetWorth { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}