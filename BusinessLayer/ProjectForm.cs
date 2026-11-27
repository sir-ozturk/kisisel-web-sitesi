using System.ComponentModel.DataAnnotations;

namespace Portfolio.BusinessLayer;

public sealed class ProjectForm
{
    [Required, StringLength(100), RegularExpression("^[a-z0-9]+(?:-[a-z0-9]+)*$")]
    public string Slug { get; set; } = "";
    [Required, StringLength(200)] public string Title { get; set; } = "";
    [Required, StringLength(300)] public string DetailTitle { get; set; } = "";
    [Required, StringLength(80)] public string Status { get; set; } = "";
    [Required, StringLength(500)] public string Summary { get; set; } = "";
    [Required, StringLength(1500)] public string Description { get; set; } = "";
    [Required, StringLength(100)] public string ResultHeading { get; set; } = "";
    [Required, StringLength(1500)] public string Result { get; set; } = "";
    [Required, StringLength(300), RegularExpression(@"https://github\.com/[^\s]+")]
    public string RepositoryUrl { get; set; } = "";
    public bool IsPublished { get; set; }
    public bool IncludeInCv { get; set; }
    [StringLength(500)] public string? CvSummary { get; set; }
    public int SortOrder { get; set; }
}
