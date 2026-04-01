using MoviesApp.Data;
using MoviesApp.Models;
namespace MoviesApp.Repository
{
    public class MovieRepository : IMovieRepository
    {
        public MovieDbContext Context { get; }

        public MovieRepository(MovieDbContext context)
        {
            Context = context;
        }
        public void Add(Movie obj)
        {
            Context.Movies.Add(obj);
        }
        public void Delete(int id)
        {
            var movie = Context.Movies.Find(id);
            if (movie != null)
            {
                Context.Movies.Remove(movie);
            }
        }
        public void Update(Movie obj)
        {
            Context.Movies.Update(obj);
        }
        public Movie GetById(int id)
        {
            return Context.Movies.Find(id);
        }
        public List<Movie> GetAll()
        {
            return Context.Movies.ToList();
        }
        public void Save()
        {
            Context.SaveChanges();
        }

        public List<Movie> GetAll(int skip, int take)
        {
            return Context.Movies.Skip(skip).Take(take).ToList();
        }
        public int Count()
        {
            return Context.Movies.Count();
        }

    }


}
