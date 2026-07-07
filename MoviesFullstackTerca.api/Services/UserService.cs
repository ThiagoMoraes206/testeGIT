using Microsoft.EntityFrameworkCore;
using MoviesFullstackTerca.api.DatabaseContext;
using MoviesFullstackTerca.api.Interfaces.Repository;
using MoviesFullstackTerca.api.Models;
using MoviesFullstackTerca.api.Request.Users;

namespace MoviesFullstackTerca.api.Services;

public class UserService : IRepositoryUser
{
        public UserService() {
    
        }
        public bool Create(UserCreateRequest request)
        {
            using var connection = new DataContext();

            var user = new User(request.Username, request.Password);

            try
            {
                connection.Users.Add(user);
                connection.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public bool Delete(int id)
        {
            using var connection = new DataContext();

            try
            {
                var user = connection.Users.FirstOrDefault(x => x.Id == id);

                if (user is null)
                    return false;

                connection.Users.Remove(user);
                connection.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public List<User> GetAll()
        {
            using var connection = new DataContext();

            try
            {
                return connection.Users.AsNoTracking().ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new List<User>();
            }
        }

        public User? GetById(int id)
        {
            using var connection = new DataContext();

            try
            {
                var user = connection.Users
                    .AsNoTracking()
                    .FirstOrDefault(x => x.Id == id);

                if (user is null)
                    return null;

                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public bool Update(int id, UserUpdateRequest request)
        {
            using var connection = new DataContext();

            try
            {
                var user = connection.Users.FirstOrDefault(x => x.Id == id);

                if (user is null)
                    return false;

                user.Username = request.Username;
                user.Password = request.Password;

                connection.Users.Update(user);
                connection.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

    IEnumerable<User> IRepositoryUser.GetAll()
    {
        return GetAll();
    }
}
