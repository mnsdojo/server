using Microsoft.EntityFrameworkCore;
using Server.Interfaces;

using Server.Data;
using Server.DTOs;
using Server.Models;

namespace Server.Services;

public class BookmarkService: IBookService
{
    private readonly  AppDbContext _context;
    private readonly ILogger<BookmarkService> _logger;

    public BookmarkService(AppDbContext context, ILogger<BookmarkService> logger)
    {
        _logger = logger;
        _context = context;
    }

    public Task<IEnumerable<BookmarkDto>> GetAllBookmarksAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<BookmarkDto> GetBookByIdAsync(int bookId)
    {
        try
        {

            var b = await _context.Bookmarks.FindAsync(bookId);

            if (b == null) return null;
            return new BookmarkDto
            {
                Id = b.Id,
                Title = b.Title,
                Url = b.Url,
                Description = b.Description,
                UserId = b.UserId,
            };

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error retrieving bookmark with ID {bookId}.");
            return null;
        }
    }

    public async Task<BookmarkDto> CreateBookmarkAsync(BookmarkDto bookmark)
    {
        try
        {
            var b = new Bookmark
            {
                Title = bookmark.Title,
                Url = bookmark.Url,
                Description = bookmark.Description,
                UserId = bookmark.UserId,
            };
            
            _context.Bookmarks.Add(b);
            await _context.SaveChangesAsync();
            bookmark.Id = b.Id;
            return bookmark;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating bookmark.");
            return null;
        }
    }

    public async Task<IEnumerable<BookmarkDto>> GetBookmarksAsync()
    {
        try
        {
            return await _context.Bookmarks
                .Select(b => new BookmarkDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Url = b.Url,
                    Description = b.Description,
                    UserId = b.UserId,
                }).ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving bookmarks from database.");
            return [];
        }



    }
    
    

}