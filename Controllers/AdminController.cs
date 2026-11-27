using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Portfolio.BusinessLayer;
using PdfSharp.Drawing;

namespace Portfolio.Controllers;

[Authorize]
[AutoValidateAntiforgeryToken]
[Route("yonetim")]
public sealed class AdminController(ProfileStore profiles, Projects projects, CvDetailsStore cv, IConfiguration configuration) : Controller
{
    [AllowAnonymous, HttpGet("giris")]
    public IActionResult Login() => View();

    [AllowAnonymous, HttpPost("giris"), EnableRateLimiting("login")]
    public async Task<IActionResult> Login(string? password)
    {
        var expected = configuration["Admin:Password"];
        if (string.IsNullOrWhiteSpace(expected) || expected.Length < 12 ||
            password is null || !CryptographicOperations.FixedTimeEquals(
                SHA256.HashData(Encoding.UTF8.GetBytes(expected)), SHA256.HashData(Encoding.UTF8.GetBytes(password))))
        {
            ModelState.AddModelError("", "Giriş yapılamadı.");
            return View();
        }

        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, "Yönetici")], CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("cikis")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await projects.GetForAdminAsync(null, cancellationToken));

    [HttpGet("profil")]
    public async Task<IActionResult> Profile(CancellationToken cancellationToken) =>
        View(await profiles.GetAsync(cancellationToken));

    [HttpPost("profil")]
    public async Task<IActionResult> Profile(Profile profile, CancellationToken cancellationToken)
    {
        RequireRecordNames(profile.Experiences, nameof(profile.Experiences), nameof(ExperienceEntry.Title), entry => entry.Title,
            "Deneyim için unvan gir.");
        RequireRecordNames(profile.Educations, nameof(profile.Educations), nameof(EducationEntry.School), entry => entry.School,
            "Eğitim için okul adını gir.");
        RequireRecordNames(profile.Certificates, nameof(profile.Certificates), nameof(CertificateEntry.Name), entry => entry.Name,
            "Sertifika adını gir.");
        var existingIds = profile.Experiences.Where(entry => entry.Id != Guid.Empty).Select(entry => entry.Id).ToArray();
        if (existingIds.Distinct().Count() != existingIds.Length)
            ModelState.AddModelError(nameof(profile.Experiences), "Deneyim kayıtları tekrar ediyor. Sayfayı yeniden aç.");
        if (!ModelState.IsValid) return View(profile);
        foreach (var entry in profile.Experiences.Where(entry => entry.Id == Guid.Empty))
            entry.Id = Guid.NewGuid();
        await profiles.SaveAsync(profile, cancellationToken);
        TempData["Saved"] = "Profil kaydedildi.";
        return RedirectToAction(nameof(Profile));
    }

    [HttpGet("cv")]
    public async Task<IActionResult> CvDetails(CancellationToken cancellationToken)
    {
        var details = await cv.GetAsync(cancellationToken);
        ViewData["HasPhoto"] = details.Photo is not null;
        return View(details);
    }

    [HttpPost("cv")]
    [RequestSizeLimit(3 * 1024 * 1024)]
    public async Task<IActionResult> CvDetails(CvDetails details, IFormFile? photoFile, bool removePhoto,
        CancellationToken cancellationToken)
    {
        RequireRecordNames(details.References, nameof(details.References), nameof(ReferenceEntry.Name), entry => entry.Name,
            "Referans için ad soyad gir.");
        if (photoFile is not null && !removePhoto)
        {
            details.Photo = await ReadPhotoAsync(photoFile, cancellationToken);
            if (details.Photo is null)
                ModelState.AddModelError(nameof(photoFile), "En fazla 2 MB boyutunda bir JPG veya PNG seç.");
        }
        if (!ModelState.IsValid)
        {
            ViewData["HasPhoto"] = (await cv.GetAsync(cancellationToken)).Photo is not null;
            return View(details);
        }
        await cv.SaveAsync(details, removePhoto, cancellationToken);
        TempData["Saved"] = "CV bilgileri kaydedildi.";
        return RedirectToAction(nameof(CvDetails));
    }

    private void RequireRecordNames<T>(IReadOnlyList<T> entries, string collection, string property,
        Func<T, string?> name, string message)
    {
        for (var index = 0; index < entries.Count; index++)
            if (string.IsNullOrWhiteSpace(name(entries[index])))
                ModelState.AddModelError($"{collection}[{index}].{property}", message);
    }

    private static async Task<byte[]?> ReadPhotoAsync(IFormFile photoFile, CancellationToken cancellationToken)
    {
        if (photoFile.Length is < 8 or > 2 * 1024 * 1024) return null;
        using var stream = new MemoryStream();
        await photoFile.CopyToAsync(stream, cancellationToken);
        var bytes = stream.ToArray();
        if (!bytes.AsSpan().StartsWith(new byte[] { 0xff, 0xd8, 0xff }) &&
            !bytes.AsSpan().StartsWith(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }))
            return null;

        try
        {
            stream.Position = 0;
            using var image = XImage.FromStream(stream);
            return image.PixelWidth is > 0 and <= 4000 && image.PixelHeight is > 0 and <= 4000 ? bytes : null;
        }
        catch (Exception error) when (error is ArgumentException or InvalidOperationException
            or NotSupportedException or IOException or IndexOutOfRangeException)
        {
            return null;
        }
    }

    [HttpGet("projeler/yeni")]
    public IActionResult NewProject() => View("Project", new ProjectForm());

    [HttpPost("projeler/yeni")]
    public Task<IActionResult> NewProject(ProjectForm form, CancellationToken cancellationToken) =>
        SaveProject(form, true, cancellationToken);

    [HttpGet("projeler/duzenle/{slug:maxlength(100)}")]
    public async Task<IActionResult> EditProject(string slug, CancellationToken cancellationToken)
    {
        var results = await projects.GetForAdminAsync(slug, cancellationToken);
        ViewData["Editing"] = true;
        return results.SingleOrDefault() is { } project ? View("Project", project) : NotFound();
    }

    [HttpPost("projeler/duzenle/{slug:maxlength(100)}")]
    public Task<IActionResult> EditProject([FromRoute] string slug, ProjectForm form, CancellationToken cancellationToken)
    {
        if (!string.Equals(slug, form.Slug, StringComparison.Ordinal)) return Task.FromResult<IActionResult>(BadRequest());
        return SaveProject(form, false, cancellationToken);
    }

    private async Task<IActionResult> SaveProject(ProjectForm form, bool create, CancellationToken cancellationToken)
    {
        ViewData["Editing"] = !create;
        if (!ModelState.IsValid) return View("Project", form);
        if (!await projects.SaveAsync(form, create, cancellationToken))
        {
            if (!create) return NotFound();
            ModelState.AddModelError(nameof(form.Slug), "Bu adres zaten kullanılıyor.");
            return View("Project", form);
        }

        TempData["Saved"] = "Proje kaydedildi.";
        return RedirectToAction(nameof(EditProject), new { slug = form.Slug });
    }
}
