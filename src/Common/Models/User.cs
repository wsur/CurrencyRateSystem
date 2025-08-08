using System.ComponentModel.DataAnnotations;

namespace Common.Models;

public class User
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    public string PasswordHash { get; set; } = string.Empty;
    
    public ICollection<Currency> Favorites { get; set; } = new List<Currency>();
} 