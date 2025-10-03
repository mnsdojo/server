namespace Server.DTOs;

public class BookmarkDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Url { get; set; }
    public string Description { get; set; }
    public int UserId { get; set; }
}