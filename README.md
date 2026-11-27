# Sirac Öztürk · Kişisel Web Sitesi

.NET 10 SDK ve SQL Server LocalDB ile çalışır. Aşağıdaki komutlar Windows PowerShell 5.1 ve PowerShell 7 ile kullanılabilir.

```powershell
Set-Location -LiteralPath '.\kisisel-web-sitesi'
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$portfolioPassword = Read-Host 'Yönetici parolan (en az 12 karakter)' -AsSecureString
$env:Admin__Password = [System.Net.NetworkCredential]::new('', $portfolioPassword).Password
Remove-Variable portfolioPassword
dotnet run --urls http://127.0.0.1:8766
```

Yeni bir bilgisayarda, mevcut veritabanı yedeği yoksa proje klasöründe aşağıdaki komutlarla başlangıç veritabanını kur. Önceden kaydedilen içerik ve fotoğrafları taşımak için yerel SQL Server yedeğini ayrı olarak geri yükle.

```powershell
sqlcmd -S '(localdb)\MSSQLLocalDB' -E -b -f 65001 -i .\Sql\Setup.sql
sqlcmd -S '(localdb)\MSSQLLocalDB' -E -b -f 65001 -i .\Sql\Admin.sql
sqlcmd -S '(localdb)\MSSQLLocalDB' -E -b -f 65001 -i .\Sql\Blog.sql
sqlcmd -S '(localdb)\MSSQLLocalDB' -E -b -f 65001 -i .\Sql\CvDetails.sql
sqlcmd -S '(localdb)\MSSQLLocalDB' -E -b -f 65001 -i .\Sql\CvRevision.sql
```

[Proje listesini aç](http://127.0.0.1:8766/projeler) veya [yönetim paneline gir](http://127.0.0.1:8766/yonetim). Girişte PowerShell’de belirlediğin parolayı kullan. Parola çalıştırdığın oturumun ortam değişkeninde tutulur.

Kurulum, Modbus örneğini yayında ve bitirme projesini taslak olarak ekler. Kurulumu tekrarlamak kayıtların yayın durumunu değiştirmez.

- `Controllers/ProjectsController.cs` liste ve detay isteklerini karşılar.
- `BusinessLayer/Projects.cs` SQL Server saklı yordamını ADO.NET ile çağırır.
- `Sql/Setup.sql` tabloyu, örnek kayıtları ve `dbo.Projects_GetPublished` yordamını içerir.
- `Views/Shared/_ProjectCards.cshtml` ana sayfa ve proje listesinde kullanılan Razor kartlarını oluşturur.

Faz 2’de mobil (320 ve 390 piksel) ve masaüstü (1280 piksel) düzenleri, uzun tez başlığı, proje gezinmesi ve CV düğmesi doğrulandı. Blog yazısı daha sonraya bırakıldığı için Blog sayfasının boş durumu kontrol edildi.

Faz 3A’da bir yayında ve bir taslak kayıtla yayın filtresi, taslak detayının 404 yanıtı ve iki kayıt taslakken boş liste mesajı doğrulandı.

Faz 3B’de oturumsuz yönetim erişimi ve güvenlik belirteci olmayan kayıt isteği engellendi. Deneyim tarihindeki değişiklik Hakkımda sayfasına yansıdı. Proje ekleme, düzenleme, yayından kaldırma ve yayından kaldırılan proje adresinin 404 yanıtı doğrulandı.

Faz 4’te yönetim panelindeki **Blog yazıları** bölümünden yeni yazı oluştur. Taslak için **Yayında** kutusunu boş bırak ve kaydet. Kaydettikten sonra **Kaydedilen yazıyı önizle** bağlantısı açılır. Yayımlamak için kutuyu işaretleyip kaydet. Yayından kaldırmak için işareti kaldırıp tekrar kaydet. Yazı başlığı değiştiğinde ziyaretçi adresi aynı kalır.

Yazıyı veritabanından kaldırmak için düzenleme ekranında **Kalıcı sil** bağlantısını aç ve onay ekranında **Kalıcı olarak sil** düğmesine bas.

## PDF CV

Ana Sayfa ve Hakkımda’daki **CV indir** bağlantısı her istekte veritabanındaki güncel bilgilerle `Sirac_Ozturk_CV.pdf` oluşturur. [CV’yi indir](http://127.0.0.1:8766/cv).

Yönetim panelinde bir projeyi açıp **CV’ye ekle** kutusunu işaretle. CV’ye yalnızca yayındaki seçili projeler girer. **CV için kısa özet** boşsa kart özeti kullanılır. Faz 5 kurulumu mevcut projelerde seçimi kapalı başlatır.

Faz 4 kurulumu bulunan başka bir bilgisayarı güncelliyorsan proje klasöründe `Sql/Admin.sql` betiğini tekrar çalıştır. Güncelleme mevcut içerikleri ve yayın durumlarını korur. PDF oluşturucu yerel Windows kurulumu için sistemdeki Arial yazı tipini kullanır.

[CV bilgileri](http://127.0.0.1:8766/yonetim/cv) ekranından mesleki başlık, telefon, e-posta, konum, fotoğraf, diller, hobiler, sosyal bağlantılar ve referanslar düzenlenir. PDF’de boş alanlar gösterilmez. Şablondaki fotoğraf görünümü için siyah-beyaz bir JPG veya PNG yükleyebilirsin. Telefon, e-posta ve konum, yayın seçeneği işaretlendiğinde PDF’de görünür.

Mevcut kurulumda `Sql/CvRevision.sql` betiğini uygulamayı başlatmadan önce çalıştır. Profil ekranından deneyim, eğitim ve sertifika kayıtlarını düzenleyebilirsin. Sertifikalar Hakkımda sayfasında ve PDF’de görünür. Önceki deneyim açıklamaları mevcut deneyimlere ilk açılışta bağlanır ve profil kaydedildiğinde kayıt kimlikleriyle birlikte saklanır.

## Faz 6 — Yayın hazırlığı

Faz 5 ve CV yol haritası, Release çıktısı ve ayrı bir SQL Server LocalDB veritabanıyla yeniden denendi. Profil ve CV alanlarının kayıt sonrası okunması, deneyim kimliği, sertifika ve referans değişiklikleri, sosyal bağlantılar, fotoğraf işlemleri, proje seçimi ve üç sayfalık PDF doğrulandı. Ziyaretçi oturumuyla yönetim formuna ve taslak yazıya erişim engellendi.

Yedekleme provasında SQL Server yedeği ayrı bir veritabanına geri yüklendi. Yayımlanmış yazı, Modbus proje kaydı ve CV fotoğrafı doğrulandı. Blog yazısı modelinde ilişkili görsel alanı bulunmadığı için yazıya bağlı görsel kontrolü bekliyor.

Yayın için alan adı ve Windows üzerinde ASP.NET Core 10, SQL Server ve Arial desteği olan bir barındırma hedefi gerekiyor. IIS seçilirse sunucuya .NET 10 Hosting Bundle kurulur. Release çıktısı yayın klasörüne alınır. Sunucu ortamında `ASPNETCORE_ENVIRONMENT=Production`, `ConnectionStrings__Portfolio` ve `Admin__Password` ayarlanır. Mevcut içeriği taşımak için veritabanı yedeği hedef SQL Server’da geri yüklenir.

Alan adı ve TLS sertifikası bağlandıktan sonra mobil internet üzerinden ana sayfa, proje detayı, yazı ve PDF indirme kontrol edilir. Panelde yapılan geçici bir değişiklik ayrı ziyaretçi oturumuyla sayfada ve yeni PDF’de doğrulanır. Ardından test değişikliği geri alınır.

[IIS yayın kılavuzu](https://learn.microsoft.com/aspnet/core/host-and-deploy/iis/?view=aspnetcore-10.0)

## Türkçe ve İngilizce

Ziyaretçi menüsündeki **English** ve **Türkçe** bağlantıları mevcut sayfanın dilini değiştirir. Ziyaretçi bağlantıları seçilen dili taşır. Varsayılan CV adresi `/cv`, İngilizce sürüm `/cv?lang=en` adresindedir.

İki sürüm de güncel profil, proje ve CV kayıtlarını kullanır. İngilizce karşılığı bulunan metinler çevrilir. Yeni veya güncellenen bir metnin İngilizce karşılığını eklemek için uygulama ayarlarında `EnglishTranslations` bölümüne Türkçe metin ve İngilizce karşılığını gir. Çeviri henüz eklenmediyse kaynak metin gösterilir. Blog detayında bu durum ayrıca belirtilir. Yönetim paneli Türkçedir.
