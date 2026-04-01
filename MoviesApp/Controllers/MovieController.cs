// TODO: Marieth Perez Zevallos
// TODO: 9016702

using Microsoft.AspNetCore.Mvc;
using MoviesApp.Models;
using MoviesApp.Repository;

namespace MoviesApp.Controllers
{
    public class MovieController : Controller
    {
        // TODO: REMOVE this in-memory list completely.
        // TODO: Replace it with a Repository injected through the constructor.
        //public List<Movie> Movies = new List<Movie>();

        // TODO: After implementing Repository, delete this constructor.


        IMovieRepository MovieRepository;
        public MovieController(IMovieRepository customerRepository)
        {
            MovieRepository = customerRepository;
        }

        // TODO: After Repository implementation, this method must call repository.GetById(id)
        // TODO: Validate the id before searching.
        public IActionResult GetById(int id)
        {
            //Movie Result = Movies.Find(m => m.Id == id);
            //return View("GetById", Result);

            Movie Mov = MovieRepository.GetById(id);
            return View("GetById", Mov);
        }

        // TODO: After Repository implementation, this must call repository.GetAll()
        public IActionResult Index()
        {
            //return View("Index", Movies);

            return View(MovieRepository.GetAll());

        }


        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult SaveAdd(Movie obj)
        {
            MovieRepository.Add(obj);
            MovieRepository.Save();
            return RedirectToAction("Index");

        }


        public IActionResult Edit(int id)
        {
            Movie Mov = MovieRepository.GetById(id);
            return View("Edit", Mov);
        }


        [HttpPost]
        public IActionResult EditSave(Movie MovieForm)
        {
            if (MovieForm.Id == null)
            {
                return RedirectToAction("Index");
            }
            Movie DbMovie = MovieRepository.GetById(MovieForm.Id); //_db.Departments.FirstOrDefault(d=>d.Id== DeptForm.Id);
            DbMovie.Title = MovieForm.Title;
            DbMovie.ReleaseYear = MovieForm.ReleaseYear;
            DbMovie.Genre = MovieForm.Genre;
            DbMovie.ImgUrl = MovieForm.ImgUrl;
            MovieRepository.Update(DbMovie);
            MovieRepository.Save();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            //Department DbDept = departmentrepository.GetById(id); //_db.Departments.FirstOrDefault(d => d.Id == id);
            //_db.Departments.Remove(DbDept);
            MovieRepository.Delete(id);
            MovieRepository.Save();
            TempData["msg"] = "Deleted Successfuly";
            return RedirectToAction("Index");
        }

        // TODO: Students must implement Add, Edit, Delete actions (GET + POST)
        // TODO: All CRUD actions must use the repository.
    }
}
