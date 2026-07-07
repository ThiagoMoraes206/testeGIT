using MoviesFullstackTerca.api.Models;
using MoviesFullstackTerca.api.Request.Users;

namespace MoviesFullstackTerca.api.Interfaces.Repository;

public interface IRepositoryUser
{
    bool Create(UserCreateRequest user);
    User? GetById(int id);
    bool Update(int id, UserUpdateRequest user);
    bool Delete(int id);
    IEnumerable<User> GetAll();
}
