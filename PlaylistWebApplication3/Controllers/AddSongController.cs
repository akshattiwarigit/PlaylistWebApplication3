using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlaylistWebApplication3.Migrations;
using PlaylistWebApplication3.Models;

namespace PlaylistWebApplication3.Controllers
{
    [SetSessionsGlobally]
    public class AddSongController : Controller
    {
        public AppDb _db;
        public AddSongController()
        {
            _db = new AppDb();

        }
        [HttpGet]
        public IActionResult AddSong()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddSong(AddSongModel model)
        {
            if (ModelState.IsValid)
            {
                // Save song into database
                _db.AddSong.Add(model);
                _db.SaveChanges();

                TempData["Success"] = "Song Added Successfully!";
                return RedirectToAction("AddSong");
            }

            return View(model);
        }

        public IActionResult Library()
        {
            var songs = _db.AddSong.ToList();
            return View(songs);
        }

        [HttpGet]
        public IActionResult FavoriteSong()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult FavoriteSong(FavoriteModel song)
        {

            song.AddedBy = "User";  // later you can use Session
            if (ModelState.IsValid)
            {
                _db.FavoriteSongs.Add(song);
                _db.SaveChanges();

                TempData["success"] = "Song Added Successfully!";
                return RedirectToAction("FavoriteSong");
            }

            return View(song);
        }

        // ================= ADMIN VIEW ALL FAVORITE SONGS =================

        public IActionResult ViewFavoriteSongs()
        {
            var songs = _db.FavoriteSongs.ToList();
            return View(songs);
        }


        [HttpGet]
        public IActionResult EditFavoriteSongs(int id)
        {
            var res = _db.FavoriteSongs.Find(id);
            return View(res);

        }

        [HttpPost]
        public IActionResult EditFavoriteSongs(int id, FavoriteModel data)
        {
            _db.FavoriteSongs.Update(data);
            _db.SaveChanges();
            return RedirectToAction("FavoriteSong");
        }

        [HttpGet]
        public IActionResult DeleteFavouriteSongs(int id)
        {
            var res = _db.FavoriteSongs.Find(id);
            return View(res);
        }

        [HttpPost]
        public IActionResult DeleteFavouriteSongs(int id, FavoriteModel data)
        {
            var res = _db.FavoriteSongs.Find(id);
            if (res != null)
            {
                _db.FavoriteSongs.Remove(res);
                _db.SaveChanges();
                return RedirectToAction("FavoriteSong");
            }

            return View();
        }
        public IActionResult Profile()
        {
            var email = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("Login", "Account");
            }
            var user = _db.Users
              .FirstOrDefault(u => u.Email == email);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }
    }
}
