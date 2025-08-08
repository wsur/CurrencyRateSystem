using System.ComponentModel.DataAnnotations;

namespace Common.Models;

public class Currency
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(10)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    public decimal Rate { get; set; }
    
    public ICollection<User> Users { get; set; } = new List<User>();
} 