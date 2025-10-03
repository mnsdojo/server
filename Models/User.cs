namespace Server.Models;
using System.ComponentModel.DataAnnotations;

public class User
{
    [Key]
    public  int Id { get; set; }
    
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    
    
    [Required]
    public String Name { get; set; }

    [Required] public string PasswordHash { get; set; }
    
    public ICollection<Bookmark> Bookmarks { get; set; }
    
}

