using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace FastFoodApp.Models;

public class ApplicationUser : IdentityUser
{
    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    [Required]
    public string Role { get; set; } = "User";
    
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
