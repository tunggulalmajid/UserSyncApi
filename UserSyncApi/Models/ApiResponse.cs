namespace UserSyncApi.Models
{
    public class ApiResponse
    {
        public bool Success { get; set; }

        public int Count { get; set; }

        public List<UserEntity> Data { get; set; } = new();
    }
}                       