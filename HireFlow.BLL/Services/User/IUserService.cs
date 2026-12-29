using HireFlow.DAL.EF.Models;

namespace HireFlow.BLL.Services.User
{
    public interface IUserService
    {
        ApplicationUser? GetUserById(string userId);
    }
}
