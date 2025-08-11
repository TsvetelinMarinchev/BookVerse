using BookVerse.Data;
using BookVerse.DataModels;
using BookVerse.Services.Core.Contracts;
using BookVerse.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BookVerse.Services.Core
{
    public class BookService : IBookService
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public BookService(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<List<BookIndexItemViewModel>> GetAllAsync(string? currentUserId)
        {
            var userBooks = currentUserId == null
                ? new HashSet<int>()
                : (await _db.UsersBooks
                    .Where(ub => ub.UserId == currentUserId)
                    .Select(ub => ub.BookId)
                    .ToListAsync())
                    .ToHashSet();

            return await _db.Books
                .AsNoTracking()
                .Where(b => !b.IsDeleted)
                .Include(b => b.Genre)
                .Select(b => new BookIndexItemViewModel
                {
                    Id = b.Id,
                    Title = b.Title,
                    CoverImageUrl = b.CoverImageUrl,
                    Genre = b.Genre.Name,
                    SavedCount = _db.UsersBooks.Count(ub => ub.BookId == b.Id),
                    IsAuthor = currentUserId != null && b.PublisherId == currentUserId,
                    IsSaved = userBooks.Contains(b.Id)
                })
                .OrderBy(b => b.Title)
                .ToListAsync();
        }

        public async Task<BookDetailsViewModel?> GetDetailsAsync(int id, string? currentUserId)
        {
            var book = await _db.Books
                .AsNoTracking()
                .Include(b => b.Genre)
                .Include(b => b.Publisher)
                .FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted);
            if (book == null) return null;

            var isSaved = currentUserId != null &&
                          await _db.UsersBooks.AnyAsync(ub => ub.BookId == id && ub.UserId == currentUserId);
            var isAuthor = currentUserId != null && book.PublisherId == currentUserId;

            return new BookDetailsViewModel
            {
                Id = book.Id,
                Title = book.Title,
                Description = book.Description,
                CoverImageUrl = book.CoverImageUrl,
                Publisher = book.Publisher.UserName ?? book.Publisher.Email ?? "Unknown",
                Genre = book.Genre.Name,
                PublishedOn = book.PublishedOn.ToString("dd-MM-yyyy"),
                IsAuthor = isAuthor,
                IsSaved = isSaved
            };
        }

        public async Task<BookFormViewModel> GetCreateModelAsync()
        {
            var genres = await _db.Genres
              .AsNoTracking()
              .OrderBy(g => g.Name)
              .ToListAsync();

            return new BookFormViewModel
            {
                PublishedOn = DateTime.Today,
                Genres = genres.Select(g => new SelectListItem
                {
                    Value = g.Id.ToString(),
                    Text = g.Name
                })
            };
        }

        public async Task<int> CreateAsync(BookFormViewModel model, string publisherId)
        {
            var book = new Book
            {
                Title = model.Title,
                Description = model.Description,
                CoverImageUrl = model.CoverImageUrl,
                GenreId = model.GenreId,
                PublishedOn = model.PublishedOn,
                PublisherId = publisherId
            };
            _db.Books.Add(book);
            await _db.SaveChangesAsync();
            return book.Id;
        }

        public async Task<BookFormViewModel?> GetEditModelAsync(int id, string currentUserId)
        {
            var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted);
            if (book == null || book.PublisherId != currentUserId) return null;

            var genres = await _db.Genres.AsNoTracking().OrderBy(g => g.Name).ToListAsync();
            return new BookFormViewModel
            {
                Id = book.Id,
                Title = book.Title,
                Description = book.Description,
                CoverImageUrl = book.CoverImageUrl,
                GenreId = book.GenreId,
                PublishedOn = book.PublishedOn,
                Genres = genres.Select(g => new SelectListItem(g.Name, g.Id.ToString()))
            };
        }

        public async Task<bool> EditAsync(BookFormViewModel model, string currentUserId)
        {
            var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == model.Id && !b.IsDeleted);
            if (book == null || book.PublisherId != currentUserId) return false;

            book.Title = model.Title;
            book.Description = model.Description;
            book.CoverImageUrl = model.CoverImageUrl;
            book.GenreId = model.GenreId;
            book.PublishedOn = model.PublishedOn;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<DeleteBookViewModel?> GetDeleteModelAsync(int id, string currentUserId)
        {
            var book = await _db.Books.Include(b => b.Publisher)
                .FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted);
            if (book == null || book.PublisherId != currentUserId) return null;

            return new DeleteBookViewModel
            {
                Id = book.Id,
                Title = book.Title,
                Publisher = book.Publisher.UserName ?? book.Publisher.Email ?? "Unknown"
            };
        }

        public async Task<bool> DeleteAsync(int id, string currentUserId)
        {
            var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted);
            if (book == null || book.PublisherId != currentUserId) return false;

            book.IsDeleted = true;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AddToMyBooksAsync(int id, string userId)
        {
            var exists = await _db.UsersBooks.FindAsync(userId, id);
            if (exists != null) return true;
            if (!await _db.Books.AnyAsync(b => b.Id == id && !b.IsDeleted)) return false;

            _db.UsersBooks.Add(new UserBook { UserId = userId, BookId = id });
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveFromMyBooksAsync(int id, string userId)
        {
            var ub = await _db.UsersBooks.FindAsync(userId, id);
            if (ub == null) return false;

            _db.UsersBooks.Remove(ub);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<List<MyBooksItemViewModel>> GetMyBooksAsync(string userId)
        {
            return await _db.UsersBooks
                .Where(ub => ub.UserId == userId)
                .Select(ub => new MyBooksItemViewModel
                {
                    Id = ub.BookId,
                    Title = ub.Book.Title,
                    CoverImageUrl = ub.Book.CoverImageUrl,
                    Genre = ub.Book.Genre.Name
                })
                .OrderBy(m => m.Title)
                .ToListAsync();
        }
    }
}
