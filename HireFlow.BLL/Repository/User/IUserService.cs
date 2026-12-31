using HireFlow.DAL.EF.Models;

namespace HireFlow.BLL.Repository.User
{
    public interface IUserService
    {
        ApplicationUser? GetUserById(string userId);
    }
}
