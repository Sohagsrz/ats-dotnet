using HireFlow.DAL.EF;
using HireFlow.DAL.EF.Models;

namespace HireFlow.BLL.Repository.User
{
    public class UserService : IUserService
    {
        private readonly AppDbContext dbContext;

        public UserService(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public ApplicationUser? GetUserById(string userId)
        {
            var data = this.dbContext.Users.FirstOrDefault(x => x.Id == userId);
            if (data == null)
                return null;

            return data;
        }
    }
}
