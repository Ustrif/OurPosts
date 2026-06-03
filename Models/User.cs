using System;
using System.ComponentModel.DataAnnotations;

namespace OurPosts.Models;

public class User
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [StringLength(50)]
    public string Username { get; set; }

    [Required(ErrorMessage = "E-posta adresi zorunludur.")]
    [EmailAddress]
    public string Email { get; set; }

    // Hatanın çözümü: Şifre alanı artık string
    [Required(ErrorMessage = "Şifre zorunludur.")]
    public string Password { get; set; }

    [StringLength(20)]
    public string Role { get; set; } = "User";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;
}
