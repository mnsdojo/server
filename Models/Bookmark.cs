namespace Server.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
public class Bookmark
{
    [Key]
    public int Id { get; set; }

    [Required] [MaxLength(200)] public string Title { get; set; }

    [Required] [Url] public string Url { get; set; }

    [MaxLength(500)] public string Description { get; set; }
    
    [Required]
    public int UserId { get; set; }
    
    [ForeignKey("UserId")] public User User { get; set; }
}