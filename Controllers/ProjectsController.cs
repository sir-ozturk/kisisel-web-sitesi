using Microsoft.AspNetCore.Mvc;
using Portfolio.BusinessLayer;

namespace Portfolio.Controllers;

public sealed class ProjectsController(Projects projects) : Controller
{
    [HttpGet("/projeler")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await projects.GetPublishedAsync(null, cancellationToken));

    [HttpGet("/projeler/{slug:maxlength(100)}")]
    public async Task<IActionResult> Detail(string slug, CancellationToken cancellationToken)
    {
        var results = await projects.GetPublishedAsync(slug, cancellationToken);
        var project = results.SingleOrDefault();
        return project is null ? NotFound() : View(project);
    }
}
