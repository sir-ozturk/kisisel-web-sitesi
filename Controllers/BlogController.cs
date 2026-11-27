using Microsoft.AspNetCore.Mvc;
using Portfolio.BusinessLayer;

namespace Portfolio.Controllers;

[Route("blog")]
public sealed class BlogController(BlogStore blog) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await blog.ReadAsync(null, true, null, cancellationToken));

    [HttpGet("{id:int:min(1)}")]
    public async Task<IActionResult> Detail(int id, CancellationToken cancellationToken)
    {
        var posts = await blog.ReadAsync(id, true, 1, cancellationToken);
        return posts.SingleOrDefault() is { } post ? View(post) : NotFound();
    }
}
