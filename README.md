# OurPosts - ASP.NET Core MVC Blog Uygulaması

Bu proje, ASP.NET Core MVC mimarisi kullanılarak geliştirilmiş, kullanıcıların kendi hesaplarını oluşturup herkese açık veya sadece kendilerine özel (gizli) blog yazıları yayınlayabildikleri minimal ve modern bir blog platformudur.

## 🚀 Özellikler

* **Kullanıcı Yönetimi:** Kayıt olma ve giriş yapma işlemleri.
* **Güvenli Oturum Yönetimi:** ASP.NET Core Cookie Authentication (Çerez tabanlı kimlik doğrulama) kullanılarak güvenli oturum kontrolü.
* **İçerik Gizliliği:** Kullanıcılar yazılarını "Herkese Açık" veya "Gizli" olarak belirleyebilir. Gizli yazılar ana akışta listelenmez ve sadece yazarın kendi panelinde görünür.
* **Dinamik Blog Akışı:** Ana sayfada herkese açık yazılar, en yeniden en eskiye doğru listelenir.
* **Kişisel Kütüphane:** Kullanıcılar "Yazılarım" sayfası üzerinden kendi yazdıkları tüm (gizli ve açık) gönderileri yönetebilir.
* **Modern Arayüz:** Bootstrap 5 ile tam uyumlu (responsive), şık kart tasarımlarına ve CSS Line-Clamp (metin sınırlama) özelliklerine sahip kullanıcı dostu tasarım.

## 🛠️ Kullanılan Teknolojiler

* **Backend:** C#, ASP.NET Core MVC (.NET 10)
* **Veritabanı Erişimi:** Entity Framework Core (Code-First yaklaşımı)
* **Veritabanı:** SQLite (Geliştirme ve prototipleme kolaylığı için)
* **Frontend:** Razor Pages (.cshtml), HTML5, CSS3, Bootstrap 5
* **Veri Transferi:** DTO (Data Transfer Object) mimarisi

## 📂 Proje Yapısı

* `Models/`: Veritabanı tablolarını temsil eden sınıflar (`User`, `BlogPost`).
* `DTOs/`: Kullanıcıdan alınan verileri güvenli bir şekilde backend'e taşıyan nesneler.
* `Controllers/`: HTTP isteklerini karşılayan ve iş mantığını yöneten sınıflar (`UserController`, `BlogPostController`).
* `Views/`: Kullanıcıya gösterilen arayüz sayfaları (Razor Tag Helpers ile desteklenmiş).
* `Data/`: Veritabanı bağlantısını ve DbSet konfigürasyonlarını içeren `AppDbContext` sınıfı.

## ⚙️ Kurulum ve Çalıştırma

Projeyi kendi yerel bilgisayarınızda (localhost) çalıştırmak için aşağıdaki adımları izleyebilirsiniz.

### Ön Koşullar
* [.NET 8.0 SDK](https://dotnet.microsoft.com/download) (veya daha güncel bir sürüm) yüklü olmalıdır.
* Entity Framework Core CLI araçları global olarak yüklü olmalıdır. (Yüklü değilse terminale `dotnet tool install --global dotnet-ef` yazarak kurabilirsiniz).

### Adımlar

1. **Projeyi Klonlayın**
   ```bash
   git clone [https://github.com/Ustrif/OurPosts.git](https://github.com/Ustrif/OurPosts.git)
   cd OurPosts
   ```

2. **Bağımlılıkları Yükleyin**
	```bash
	dotnet restore
	```

3. **Veritabanını Oluşturun (Migrations)**
	```bash
	dotnet ef database update
	```

4. **Uygulamayı Çalıştırın**
	```bash
	dotnet run
	```

5. **Tarayıcıda Görüntüleyin**
Terminalde belirtilen adrese (genellikle http://localhost:5000 veya https://localhost:7053) giderek uygulamayı test edebilirsiniz.

## 🔒 Güvenlik Notu

Bu proje şu anda geliştirme (prototipleme) aşamasında olduğu için şifreler veritabanında düz metin (plain-text) olarak saklanmaktadır.

## 📄 Lisans
Bu proje eğitim ve kişisel gelişim amacıyla oluşturulmuştur.