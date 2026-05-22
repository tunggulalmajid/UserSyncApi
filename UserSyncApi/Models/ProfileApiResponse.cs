namespace UserSyncApi.Models
{
    public class ProfileApiResponse
    {
        public bool Success { get; set; }

        public int Count { get; set; }

        public List<UserProfileEntity> Data { get; set; } = new();
    }
}
