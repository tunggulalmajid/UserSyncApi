using UserSyncApi.Models;

namespace UserSyncApi.Services
{
    public class DummyProfileService
    {
        public List<UserProfileEntity> GetProfiles()
        {
            return new List<UserProfileEntity>
                {
                    new UserProfileEntity
                    {
                        Id = "69eb8939aab6b77de820f8ab",
                        Name = "aggans",
                        Age = 25,
                        Email = "aggans@gmail.com",
                        Address = "Jakarta",
                        PhoneNumber = "0811111111"
                    },

                    new UserProfileEntity
                    {
                        Id = "69eb8febaab6b77de820f8fa",
                        Name = "Darmawan",
                        Age = 30,
                        Email = "darmawan@gmail.com",
                        Address = "Bandung",
                        PhoneNumber = "0822222222"
                    },

                    new UserProfileEntity
                    {
                        Id = "69eb8a9caab6b77de820f8c5",
                        Name = "kung nanthe",
                        Age = 27,
                        Email = "kungnanthe@gmail.com",
                        Address = "Surabaya",
                        PhoneNumber = "0833333333"
                    }
                };
        }
    }
}