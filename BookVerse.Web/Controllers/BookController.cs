using BookVerse.Services.Core.Contracts;
using BookVerse.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BookVerse.Web.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookService _books;
        private readonly UserManager<IdentityUser> _userManager;

        public BookController(IBookService books, UserManager<IdentityUser> userManager)
        {
            _books = books;
            _userManager = userManager;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var userId = User?.Identity?.IsAuthenticated == true ? _userManager.GetUserId(User) : null;
            var vm = await _books.GetAllAsync(userId);
            return View(vm);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var userId = User?.Identity?.IsAuthenticated == true ? _userManager.GetUserId(User) : null;
            var vm = await _books.GetDetailsAsync(id, userId);
            if (vm == null) return NotFound();
            return View(vm);
        }

        [Authorize, HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = await _books.GetCreateModelAsync();
            return View(vm);
        }

        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var withGenres = await _books.GetCreateModelAsync();
                model.Genres = withGenres.Genres;
                return View(model);
            }
            var id = await _books.CreateAsync(model, _userManager.GetUserId(User)!);
            return RedirectToAction(nameof(Index));
        }

        [Authorize, HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var vm = await _books.GetEditModelAsync(id, _userManager.GetUserId(User)!);
            if (vm == null) return Forbid();  
            return View(vm);
        }

        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(BookFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
               
                var withGenres = await _books.GetCreateModelAsync();
                model.Genres = withGenres.Genres;
                return View(model);
            }

            var ok = await _books.EditAsync(model, _userManager.GetUserId(User)!);
            if (!ok) return Forbid();

            
            return RedirectToAction(nameof(Details), new { id = model.Id });
        }

        [Authorize, HttpGet]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    var vm = await _books.GetDeleteModelAsync(id, _userManager.GetUserId(User)!);
        //    if (vm == null) return Forbid();
        //    return View(vm);
        //}

        //[Authorize, HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        //public async Task<IActionResult> DeleteConfirmed(int id)
        //{
        //    var ok = await _books.DeleteAsync(id, _userManager.GetUserId(User)!);
        //    if (!ok) return Forbid();
        //    return RedirectToAction(nameof(Index));
        //}
        [Authorize, HttpGet]
        [Authorize, HttpGet]
        public async Task<IActionResult> ConfirmDelete(int id)
        {
            var vm = await _books.GetDeleteModelAsync(id, _userManager.GetUserId(User)!);
            if (vm == null) return Forbid(); 
            return View("Delete", vm);       
        }

        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmDelete(int id, DeleteBookViewModel model)
        {
            var ok = await _books.DeleteAsync(id, _userManager.GetUserId(User)!);
            if (!ok) return Forbid();
            return RedirectToAction(nameof(Index));
        }

        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToMyBooks(int id)
        {
            var ok = await _books.AddToMyBooksAsync(id, _userManager.GetUserId(User)!);
            if (!ok) return NotFound();
            return RedirectToAction(nameof(Details), new { id });
        }

        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int id)
        {
            await _books.RemoveFromMyBooksAsync(id, _userManager.GetUserId(User)!);
            return RedirectToAction(nameof(MyBooks));
        }

        [Authorize]
        public async Task<IActionResult> MyBooks()
        {
            var vm = await _books.GetMyBooksAsync(_userManager.GetUserId(User)!);
            return View(vm);
        }
    }
}
