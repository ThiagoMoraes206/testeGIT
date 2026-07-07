using MoviesFullstackTerca.api.Models;
using MoviesFullstackTerca.api.Request.Movies;

namespace MoviesFullstackTerca.api.Interfaces.Repository;

public interface IRepositoryMovie
{
    bool Create(MovieCreateRequest movie);
    Movie? GetById(int id);
    bool Update(int id, MovieUpdateRequest movie);
    bool Delete(int id);
    List<Movie> GetAll();
}
