using Server.DTOs;

namespace Server.Interfaces;

public interface IBookService
{
    Task<IEnumerable<BookmarkDto>> GetAllBookmarksAsync();
    Task<BookmarkDto> GetBookByIdAsync(int bookId);
    Task<BookmarkDto> CreateBookmarkAsync(BookmarkDto bookmark);
    
}