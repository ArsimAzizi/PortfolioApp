using System.ComponentModel.DataAnnotations;
using Portfolio.Core.Entities;

namespace Portfolio.Web.Models;

public class ProjectInput : IValidatableObject
{
    public Guid Version { get; set; }

    [Required(ErrorMessage = "Enter the project's name."), StringLength(100)] public string Name { get; set; } = "";

    [StringLength(Core.Rules.Slug.MaxLength)] public string? Slug { get; set; }

    [Required(ErrorMessage = "Enter one line that says what it is."), StringLength(160)] public string Tagline { get; set; } = "";
    [Required(ErrorMessage = "Enter a summary."), StringLength(1500)] public string Summary { get; set; } = "";
    [StringLength(80)] public string? Period { get; set; }
    [StringLength(160)] public string? Size { get; set; }
    [StringLength(300), WebAddress] public string? RepoUrl { get; set; }
    [StringLength(300), WebAddress] public string? LiveUrl { get; set; }
    [StringLength(200)] public string? CodeNote { get; set; }

    [RegularExpression("^#[0-9a-fA-F]{6}$", ErrorMessage = "Use a colour like #F8E3B5.")]
    public string Accent { get; set; } = "#ECE8FB";

    public bool IsPublished { get; set; }

    [MaxLength(30, ErrorMessage = "Use at most 30 technologies.")] public List<string> Technologies { get; set; } = [];
    [MaxLength(20, ErrorMessage = "Use at most 20 highlights.")] public List<HighlightInput> Highlights { get; set; } = [];
    [MaxLength(12, ErrorMessage = "Use at most 12 parts.")] public List<LayerInput> Layers { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ChosenSlug().Length == 0)
        {
            yield return new ValidationResult("The address needs at least one letter a to z or a number.", ["slug"]);
        }

        if (Technologies.Any(t => string.IsNullOrWhiteSpace(t) || t.Length > 40))
        {
            yield return new ValidationResult("Each technology needs 1 to 40 characters.", ["technologies"]);
        }
    }

    public void ApplyTo(Project project)
    {
        project.Name = Name.Trim();
        project.Slug = ChosenSlug();
        project.Tagline = Tagline.Trim();
        project.Summary = Summary.Trim();
        project.Period = Period?.Trim() ?? "";
        project.Size = Size?.Trim() ?? "";
        project.RepoUrl = Text.OrNull(RepoUrl);
        project.LiveUrl = Text.OrNull(LiveUrl);
        project.CodeNote = Text.OrNull(CodeNote);
        project.Accent = Accent.ToUpperInvariant();
        project.IsPublished = IsPublished;
        project.Technologies = [.. Technologies.Select(t => t.Trim()).Distinct()];
        project.Highlights = [.. Highlights.Select(h => new Highlight { Title = h.Title.Trim(), Text = h.Text.Trim() })];
        project.Layers = [.. Layers.Select(l => new Layer { Name = l.Name.Trim(), Role = l.Role.Trim() })];
    }

    private string ChosenSlug() => Core.Rules.Slug.From(string.IsNullOrWhiteSpace(Slug) ? Name : Slug);
}

public class HighlightInput
{
    [Required(ErrorMessage = "Enter a title."), StringLength(100)] public string Title { get; set; } = "";
    [Required(ErrorMessage = "Enter the text."), StringLength(600)] public string Text { get; set; } = "";
}

public class LayerInput
{
    [Required(ErrorMessage = "Enter a name."), StringLength(100)] public string Name { get; set; } = "";
    [Required(ErrorMessage = "Say what it does."), StringLength(300)] public string Role { get; set; } = "";
}

public class ImageInput
{
    [Required(ErrorMessage = "Say what the picture shows."), StringLength(250)] public string AltText { get; set; } = "";
}

public class OrderInput
{
    [Required] public List<int> Ids { get; set; } = [];
}
