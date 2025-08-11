using BookVerse.ViewModels;

namespace BookVerse.Services.Core.Contracts
{
    public interface IBookService
    {
        Task<List<BookIndexItemViewModel>> GetAllAsync(string? currentUserId);
        Task<BookDetailsViewModel?> GetDetailsAsync(int id, string? currentUserId);
        Task<BookFormViewModel> GetCreateModelAsync();
        Task<int> CreateAsync(BookFormViewModel model, string publisherId);
        Task<BookFormViewModel?> GetEditModelAsync(int id, string currentUserId);
        Task<bool> EditAsync(BookFormViewModel model, string currentUserId);
        Task<DeleteBookViewModel?> GetDeleteModelAsync(int id, string currentUserId);
        Task<bool> DeleteAsync(int id, string currentUserId);
        Task<bool> AddToMyBooksAsync(int id, string userId);
        Task<bool> RemoveFromMyBooksAsync(int id, string userId);
        Task<List<MyBooksItemViewModel>> GetMyBooksAsync(string userId);
    }
}
