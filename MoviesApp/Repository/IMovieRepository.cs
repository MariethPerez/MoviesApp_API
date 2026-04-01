using MoviesApp.Models;

namespace MoviesApp.Repository
{
    public interface IMovieRepository
    {
        public void Add(Movie obj);
        public void Delete(int id);
        public void Update(Movie obj);
        public Movie GetById(int id);
        public List<Movie> GetAll();
        public void Save();

        public List<Movie> GetAll(int skip, int take);  // AGREGAR
        public int Count();  
    }
}
