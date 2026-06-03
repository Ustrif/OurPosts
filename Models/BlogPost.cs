using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OurPosts.Models;

public class BlogPost
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Yazı başlığı boş bırakılamaz.")]
    [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir.")]
    public string Title { get; set; }

    [Required(ErrorMessage = "Yazı içeriği boş bırakılamaz.")]
    public string Content { get; set; }

    // "Private değilse görüntülenebilir" kuralı için gizlilik kontrolü
    // true ise sadece yazan kişi, false ise herkes görebilir
    public bool IsPrivate { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // --- İlişki Tanımlamaları (Yazar Bilgisi) ---

    // Yazıyı yazan kullanıcının Id'sini tutan yabancı anahtar (Foreign Key)
    [Required]
    public int UserId { get; set; }

    // Entity Framework'ün ilişkileri yönetebilmesi için Navigation Property
    [ForeignKey("UserId")]
    public virtual User User { get; set; }
}
