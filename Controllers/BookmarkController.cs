using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Server.DTOs;
using Server.Interfaces;

namespace Server.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BookmarkController : ControllerBase
{
    
    
    private readonly IBookService _bookService;
    private readonly ILogger<BookmarkController> _logger;

    public BookmarkController(IBookService bookService, ILogger<BookmarkController> logger)
    {
        _bookService = bookService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<BookmarkDto>>> GetBookmarks()
    {
        try
        {
            var bookmarks = await _bookService.GetAllBookmarksAsync();
            return Ok(bookmarks);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,"Failed to get bookmarks");
            return StatusCode(500,new {message="An Error occured while fetching bookmarks"});
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BookmarkDto>> GetById(int id)
    {
        try
        {
            var bookmark = await _bookService.GetBookByIdAsync(id);
            if (bookmark == null)
            {
                _logger.LogWarning("Bookmark with ID {BookmarkId} not found.", id);
                return NotFound(new { message = $"Bookmark with ID {id} not found." });
            }
            return Ok(bookmark);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving bookmark with ID {BookmarkId}.", id);
            return StatusCode(500, new { message = "An error occurred while retrieving the bookmark." });
        }
    }

    [HttpPost]
    public async Task<ActionResult<BookmarkDto>> CreateBookmark(BookmarkDto bookmark)
    {
        if (!ModelState.IsValid)
        {
                            _logger.LogWarning("Invalid model state for bookmark creation.");
            return BadRequest(ModelState);
        }


        try
        {
            var createdBookmark = await _bookService.CreateBookmarkAsync(bookmark);

            if (createdBookmark == null)
            {
                _logger.LogError("Failed to create bookmark.");
                return StatusCode(500, new { message = "Error creating bookmark." });
            }

            return CreatedAtAction(nameof(GetById), new { id = createdBookmark.Id }, createdBookmark);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception thrown while creating bookmark.");
            return StatusCode(500, new { message = "An error occurred while creating the bookmark." });
        }



    }

}