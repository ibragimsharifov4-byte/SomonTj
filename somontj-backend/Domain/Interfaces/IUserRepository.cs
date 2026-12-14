using Domain.Common;
using Domain.Entities;
using Domain.Filters;

namespace Domain.Interfaces;

public interface IUserRepository
{
    Task<PagedResult<User>> GetUsers(UserFilter filter);
    Task<User?> GetUserById(int id);
    Task<bool> AddUser(User user);
    Task<bool> UpdateUser(User user);
    Task<bool> DeleteUser(int id);
}
