using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portfolio.BusinessLayer;

namespace Portfolio.Controllers;

[Authorize]
[AutoValidateAntiforgeryToken]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Route("yonetim/blog")]
public sealed class BlogAdminController(BlogStore blog) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await blog.ReadAsync(null, false, null, cancellationToken));

    [HttpGet("yeni")]
    public IActionResult Create() => View("Edit", new BlogForm());

    [HttpPost("yeni")]
    public Task<IActionResult> Create(BlogForm form, CancellationToken cancellationToken) =>
        Save(null, form, cancellationToken);

    [HttpGet("{id:int:min(1)}")]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var posts = await blog.ReadAsync(id, false, 1, cancellationToken);
        if (posts.SingleOrDefault() is not { } post) return NotFound();
        ViewData["PostId"] = id;
        return View(new BlogForm { Title = post.Title, Body = post.Body, IsPublished = post.IsPublished });
    }

    [HttpPost("{id:int:min(1)}")]
    public Task<IActionResult> Edit(int id, BlogForm form, CancellationToken cancellationToken) =>
        Save(id, form, cancellationToken);

    [HttpGet("{id:int:min(1)}/onizleme")]
    public async Task<IActionResult> Preview(int id, CancellationToken cancellationToken)
    {
        var posts = await blog.ReadAsync(id, false, 1, cancellationToken);
        return posts.SingleOrDefault() is { } post ? View(post) : NotFound();
    }

    [HttpGet("{id:int:min(1)}/sil")]
    public async Task<IActionResult> ConfirmDelete(int id, CancellationToken cancellationToken)
    {
        var posts = await blog.ReadAsync(id, false, 1, cancellationToken);
        return posts.SingleOrDefault() is { } post ? View(post) : NotFound();
    }

    [HttpPost("{id:int:min(1)}/sil")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (!await blog.DeleteAsync(id, cancellationToken)) return NotFound();
        TempData["Deleted"] = "Yazı kalıcı olarak silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> Save(int? id, BlogForm form, CancellationToken cancellationToken)
    {
        ViewData["PostId"] = id;
        if (!ModelState.IsValid) return View("Edit", form);
        var savedId = await blog.SaveAsync(id, form, cancellationToken);
        if (savedId is null) return NotFound();
        TempData["Saved"] = form.IsPublished ? "Yazı yayımlandı." : "Taslak kaydedildi.";
        return RedirectToAction(nameof(Edit), new { id = savedId });
    }
}
