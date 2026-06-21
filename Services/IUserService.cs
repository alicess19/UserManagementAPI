using UserManagementAPI.DTOs;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public interface IUserService
{
    IReadOnlyCollection<User> GetAll();

    User GetById(int id);

    User Create(CreateUserDto dto);

    User Update(int id, UpdateUserDto dto);

    void Delete(int id);
}