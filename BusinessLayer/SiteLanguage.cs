using System.Globalization;

namespace Portfolio.BusinessLayer;

public sealed class SiteLanguage(IHttpContextAccessor context, IConfiguration configuration)
{
    public bool IsEnglish => string.Equals(context.HttpContext?.Request.Query["lang"], "en", StringComparison.OrdinalIgnoreCase);
    public string Code => IsEnglish ? "en" : "tr";
    public CultureInfo Culture => CultureInfo.GetCultureInfo(Code);
    public string Text(string turkish, string english) => IsEnglish ? english : turkish;

    public string Content(string? value)
    {
        if (string.IsNullOrEmpty(value) || !IsEnglish) return value ?? "";
        var key = value.Trim();
        return configuration.GetSection("EnglishTranslations")[key] ??
            EnglishContent.GetValueOrDefault(key, value);
    }

    internal string ExperienceDates(ExperienceEntry entry) =>
        CvEntries.Join(" – ", Date(entry.Start), entry.Current ? Text("devam ediyor", "Present") : Date(entry.End));

    internal string EducationDates(EducationEntry entry) =>
        CvEntries.Join(" – ", Date(entry.Start), Date(entry.End));

    internal string LanguageEntry(string entry) =>
        string.Join(" | ", entry.Split('|', StringSplitOptions.TrimEntries).Select(Content));

    private string? Date(string? value)
    {
        if (!IsEnglish || string.IsNullOrWhiteSpace(value)) return value;
        return DateTime.TryParseExact(value.Trim(), "MMMM yyyy", CultureInfo.GetCultureInfo("tr-TR"),
            DateTimeStyles.None, out var date) ? date.ToString("MMMM yyyy", Culture) : Content(value);
    }

    private static readonly Dictionary<string, string> EnglishContent = new(StringComparer.Ordinal)
    {
        ["İstanbul Gelişim Üniversitesi’nde Endüstri Mühendisliği okuyorum. Neden Tekstil’de üretim, kalite ve operasyon takibinde edindiğim saha deneyiminden yararlanarak şirket içi iş süreçleri için web uygulamaları geliştiriyorum."] =
            "I study Industrial Engineering at Istanbul Gelisim University. I draw on my experience in production, quality, and operations at Neden Tekstil to develop web applications for internal business processes.",
        ["Neden Tekstil’de önce üretimden sevkiyata uzanan iş akışlarını ve kalite süreçlerini takip ettim. Ardından idari işler ve operasyon takibi görevinde farklı departmanlarla çalıştım. Bugün bu deneyimden yararlanarak ekiplerin ihtiyaçlarını analiz ediyor, C#, ASP.NET ve SQL Server ile şirket içi web uygulamaları geliştiriyorum."] =
            "At Neden Tekstil, I began by monitoring workflows and quality processes from production to shipping. I then worked across departments in administration and operations. Today, I use that experience to analyse team needs and develop internal web applications with C#, ASP.NET, and SQL Server.",
        ["Endüstri Mühendisi"] = "Industrial Engineer",
        ["Endüstri Mühendisliği · Yazılım Geliştirme"] = "Industrial Engineering · Software Development",
        ["Endüstri Mühendisliği"] = "Industrial Engineering",
        ["İstanbul Gelişim Üniversitesi"] = "Istanbul Gelisim University",
        ["Yazılım Geliştirici"] = "Software Developer",
        ["İdari İşler ve Operasyon Takibi"] = "Administration and Operations",
        ["Üretim, Kalite ve Süreç Takibi"] = "Production, Quality and Process Monitoring",
        ["Şirket içi iş süreçlerini analiz ediyor, C#, ASP.NET ve SQL Server ile web uygulamaları geliştiriyorum. Veritabanı, kullanıcı arayüzü ve yetki yönetimi üzerinde çalışıyorum."] =
            "I analyse internal business processes and develop web applications with C#, ASP.NET, and SQL Server. I work on databases, user interfaces, and access management.",
        ["Personel ve ön muhasebe süreçlerini takip ettim. Operasyonel verilerin raporlanmasına ve üretim, kalite ve sevkiyat ekipleri arasındaki koordinasyona katkı sağladım."] =
            "I tracked personnel and bookkeeping processes. I contributed to operational reporting and coordination between production, quality, and shipping teams.",
        ["Üretimden sevkiyata uzanan iş akışlarını ve kalite kontrol süreçlerini takip ettim. Tespit edilen uygunsuzlukların ilgili birimlere iletilmesine ve süreç raporlamasına destek oldum."] =
            "I monitored workflows and quality control from production to shipping. I helped report nonconformities to the teams responsible and supported process reporting.",
        ["C#, ASP.NET ve SQL Server ile şirket içi web uygulamaları geliştirme"] = "Internal web application development with C#, ASP.NET, and SQL Server",
        ["HTML, CSS ve JavaScript ile kullanıcı arayüzü geliştirme"] = "User interface development with HTML, CSS, and JavaScript",
        ["Git ve GitHub ile sürüm kontrolü"] = "Version control with Git and GitHub",
        ["İş süreçleri ve kullanıcı ihtiyaçları analizi"] = "Business process and user needs analysis",
        ["Veritabanı ve kullanıcı yetkilendirme süreçleri"] = "Database and user access management",
        ["Üretim, kalite ve sevkiyat takibi"] = "Production, quality, and shipping monitoring",
        ["Operasyonel raporlama ve departmanlar arası koordinasyon"] = "Operational reporting and cross-department coordination",
        ["İngilizce"] = "English",
        ["Türkçe"] = "Turkish",
        ["Sınırlı mesleki yeterlilik"] = "Limited working proficiency",
        ["Kitap okumak"] = "Reading",
        ["Kitap okuma"] = "Reading",
        ["Futbol"] = "Football",
        ["Modbus ile Örme Makinesi Kontrolü"] = "Knitting Machine Control with Modbus",
        ["Otomasyon · Saha testinde"] = "Automation · Field testing",
        ["Yazılımını ve saha çalışmalarını yürüttüğüm projede örme makinesini uzaktan durdurmayı saha testinde doğruladım."] =
            "I led software development and fieldwork and confirmed that the knitting machine could be stopped remotely in a field test.",
        ["Örme makinelerine uzaktan komut gönderebilmek için Modbus tabanlı bir kontrol altyapısı geliştirdim. Yazılım geliştirmeyi ve saha çalışmalarını başından bu yana ben yürüttüm."] =
            "I developed a Modbus-based control system to send remote commands to knitting machines. I have led software development and fieldwork since the project began.",
        ["Saha testi"] = "Field test",
        ["İlk işlev olan uzaktan durdurma komutuyla saha testinde makineyi başarıyla durdurdum. İlerleyen aşamalarda aynı altyapıya uzaktan başlatma gibi işlevler eklemeyi planlıyorum."] =
            "I successfully stopped the machine in a field test using the first feature, a remote stop command. I plan to add features such as remote start using the same system.",
        ["Triko Üretiminde Dijital İzlenebilirlik"] = "Digital Traceability in Knitwear Production",
        ["Bir Triko İşletmesinde Dijital Ürün Pasaportuna Hazırlık Kapsamında İzlenebilirlik Sürecinin AHP ve TOPSIS Yöntemleriyle Tasarlanması"] =
            "Designing a Traceability Process with AHP and TOPSIS to Prepare a Knitwear Manufacturer for Digital Product Passports",
        ["Bitirme projesi · Devam ediyor"] = "Capstone project · In progress",
        ["Dijital Ürün Pasaportuna hazırlık için triko üretimindeki izlenebilirlik seçeneklerini AHP ve TOPSIS ile değerlendirmeyi planlıyorum."] =
            "I plan to evaluate traceability options in knitwear production using AHP and TOPSIS to prepare for Digital Product Passports.",
        ["Mevcut QR kodlu çuval takibi ve üretim kayıtlarından yola çıkarak çuvaldan bitmiş ürüne kadar izlenebilirliği sağlayacak bir süreç tasarlamayı hedefliyorum. AHP ile değerlendirme kriterlerini ağırlıklandırmayı, TOPSIS ile alternatif süreçleri sıralamayı planlıyorum."] =
            "I aim to design a process that traces materials from sacks to finished products using existing QR-coded sack tracking and production records. I plan to weight the evaluation criteria with AHP and rank alternative processes with TOPSIS.",
        ["Güncel durum"] = "Current status",
        ["Literatür taramasını tamamladım, kaynakçayı hazırladım ve ara raporu teslim ettim."] =
            "I have completed the literature review, prepared the bibliography, and submitted the interim report."
    };
}
