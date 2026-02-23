using Microsoft.AspNetCore.Mvc;
using PlaylistWebApplication3.Models;


namespace PlaylistWebApplication3.Controllers
{
    public class PlaylistController : Controller
    {
        public AppDb _db;
        public PlaylistController()
        {
            _db = new AppDb();

        }
        public IActionResult Welcome()
        {
            return View();
        }


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(Login obj)
        {
            if (ModelState.IsValid)
            {
                HttpContext.Session.SetString("UserEmail",obj.Email);

                // when session is null
                if (obj.Email == "admin@yahoo.com" && obj.Password == "admin")
                {
                    return RedirectToAction("AdminHomepage");
                }
                else
                {
                    var res = _db.Users.Any(x => x.Email == obj.Email && x.Password == obj.Password);
                    if (res)
                    {
                        return RedirectToAction("UserHomePage");
                    }
                }


            }
            return View();
        }


        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(UsersModel obj)
        {
            if (ModelState.IsValid)
            {
                _db.Users.Add(obj);
                _db.SaveChanges();

            }
            return View();
        }

        public IActionResult AdminHomepage()
        {
            if (HttpContext.Session.GetString("UserEmail")==null)
            {
                return RedirectToAction("login","playlist");
            }
            return View();
        }

        [SetSessionsGlobally]
        public IActionResult UserHomePage()
        {
           
            return View();
        }


        [SetSessionsGlobally]
        [HttpGet]
        public IActionResult SearchSongs()
        {

          
            return View();
        }

        [HttpPost]
        public IActionResult SearchSongs(string searchTerm)
        {
            var songs = _db.AddSong.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                songs = songs.Where(s =>
                    s.Title.Contains(searchTerm) ||
                    s.Artist.Contains(searchTerm));
            }

            return View(songs.ToList());
        }
    }
}
