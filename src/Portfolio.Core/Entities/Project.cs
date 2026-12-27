namespace Portfolio.Core.Entities;

public class Project
{
    public int Id { get; set; }

    public string Slug { get; set; } = "";
    public string Name { get; set; } = "";
    public string Tagline { get; set; } = "";
    public string Summary { get; set; } = "";
    public string Period { get; set; } = "";
    public string Size { get; set; } = "";
    public string? RepoUrl { get; set; }
    public string? LiveUrl { get; set; }

    public string? CodeNote { get; set; }

    public string Accent { get; set; } = "#ECE8FB";
    public int SortOrder { get; set; }

    public bool IsPublished { get; set; }
    public DateTime UpdatedUtc { get; set; }

    public Guid Version { get; set; }

    public List<string> Technologies { get; set; } = [];
    public List<Highlight> Highlights { get; set; } = [];
    public List<Layer> Layers { get; set; } = [];
    public List<ProjectImage> Images { get; set; } = [];
}

public class Highlight
{
    public string Title { get; set; } = "";
    public string Text { get; set; } = "";
}

public class Layer
{
    public string Name { get; set; } = "";
    public string Role { get; set; } = "";
}

public class ProjectImage
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string FileName { get; set; } = "";

    public string AltText { get; set; } = "";
    public int Width { get; set; }
    public int Height { get; set; }
    public int SortOrder { get; set; }
}
