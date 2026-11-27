using Microsoft.AspNetCore.Mvc;
using Portfolio.BusinessLayer;

namespace Portfolio.Controllers;

public sealed class CvController(ProfileStore profiles, Projects projects, CvDetailsStore details, CvPdf pdf) : Controller
{
    [HttpGet("/cv")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Download(CancellationToken cancellationToken)
    {
        var profile = await profiles.GetAsync(cancellationToken);
        var selectedProjects = await projects.GetForCvAsync(cancellationToken);
        return File(pdf.Create(profile, await details.GetAsync(cancellationToken), selectedProjects),
            "application/pdf", "Sirac_Ozturk_CV.pdf");
    }
}
