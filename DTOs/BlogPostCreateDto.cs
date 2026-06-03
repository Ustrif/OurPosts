using System.ComponentModel.DataAnnotations;

namespace OurPosts.DTOs;

public class BlogPostCreateDto
{
    [Required(ErrorMessage = "Başlık alanı zorunludur.")]
    [StringLength(200)]
    public string Title { get; set; }

    [Required(ErrorMessage = "İçerik alanı zorunludur.")]
    public string Content { get; set; }

    public bool IsPrivate { get; set; }
}