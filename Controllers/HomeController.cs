using Microsoft.AspNetCore.Mvc;
using Portfolio.BusinessLayer;

namespace Portfolio.Controllers;

public sealed class HomeController(Projects projects, ProfileStore profiles, BlogStore blog) : Controller
{
    [HttpGet("/")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(new HomePage(await profiles.GetAsync(cancellationToken),
            await projects.GetPublishedAsync(null, cancellationToken),
            await blog.ReadAsync(null, true, 3, cancellationToken)));

    [HttpGet("/hakkimda")]
    public async Task<IActionResult> About(CancellationToken cancellationToken) =>
        View(await profiles.GetAsync(cancellationToken));

}

public sealed record HomePage(Profile Profile, IReadOnlyList<Project> Projects, IReadOnlyList<BlogPost> RecentPosts);
