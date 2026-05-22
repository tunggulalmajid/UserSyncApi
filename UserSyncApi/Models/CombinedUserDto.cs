namespace UserSyncApi.Models
{
    public class CombinedUserDto
    {
        public string Id { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public int Age { get; set; }

        public string Email { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public decimal Saldo { get; set; }

        public decimal Hutang { get; set; }

        public decimal NetWorth { get; set; }
    }
}
