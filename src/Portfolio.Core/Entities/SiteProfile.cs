namespace Portfolio.Core.Entities;

public class SiteProfile
{
    public const int SingleId = 1;

    public int Id { get; set; } = SingleId;
    public string FullName { get; set; } = "";
    public string Headline { get; set; } = "";
    public string Intro { get; set; } = "";
    public string Availability { get; set; } = "";
    public string ContactHeading { get; set; } = "";
    public string ContactText { get; set; } = "";
    public string? PublicEmail { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? GitHubUrl { get; set; }

    public string? CvFileName { get; set; }
    public Guid Version { get; set; }

    public List<Principle> Principles { get; set; } = [];
    public List<SkillGroup> Skills { get; set; } = [];
    public List<EducationItem> Education { get; set; } = [];
    public List<LanguageItem> Languages { get; set; } = [];
    public List<LogEntry> WorkLog { get; set; } = [];
}

public class Principle
{
    public string Title { get; set; } = "";
    public string Text { get; set; } = "";
}

public class SkillGroup
{
    public string Name { get; set; } = "";
    public string Items { get; set; } = "";
}

public class EducationItem
{
    public string Title { get; set; } = "";
    public string Details { get; set; } = "";
}

public class LanguageItem
{
    public string Name { get; set; } = "";
    public string Level { get; set; } = "";
    public string? Details { get; set; }
}

public class LogEntry
{
    public DateOnly Date { get; set; }
    public string Text { get; set; } = "";
}
