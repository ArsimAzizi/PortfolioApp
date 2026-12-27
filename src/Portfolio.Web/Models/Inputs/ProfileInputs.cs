using System.ComponentModel.DataAnnotations;
using Portfolio.Core.Entities;

namespace Portfolio.Web.Models;

public class ProfileInput
{
    public Guid Version { get; set; }

    [Required(ErrorMessage = "Enter your name."), StringLength(100)] public string FullName { get; set; } = "";
    [Required(ErrorMessage = "Enter a headline."), StringLength(120)] public string Headline { get; set; } = "";
    [Required(ErrorMessage = "Enter a short introduction."), StringLength(600)] public string Intro { get; set; } = "";
    [StringLength(80)] public string? Availability { get; set; }
    [Required(ErrorMessage = "Enter a heading."), StringLength(120)] public string ContactHeading { get; set; } = "";
    [StringLength(300)] public string? ContactText { get; set; }
    [EmailAddress(ErrorMessage = "Enter a valid email address."), StringLength(254)] public string? PublicEmail { get; set; }
    [StringLength(300), WebAddress] public string? LinkedInUrl { get; set; }
    [StringLength(300), WebAddress] public string? GitHubUrl { get; set; }

    [MaxLength(6)] public List<TitledTextInput> Principles { get; set; } = [];
    [MaxLength(12)] public List<SkillGroupInput> Skills { get; set; } = [];
    [MaxLength(10)] public List<TitledTextInput> Education { get; set; } = [];
    [MaxLength(10)] public List<LanguageInput> Languages { get; set; } = [];
    [MaxLength(30)] public List<LogEntryInput> WorkLog { get; set; } = [];

    public void ApplyTo(SiteProfile profile)
    {
        profile.FullName = FullName.Trim();
        profile.Headline = Headline.Trim();
        profile.Intro = Intro.Trim();
        profile.Availability = Availability?.Trim() ?? "";
        profile.ContactHeading = ContactHeading.Trim();
        profile.ContactText = ContactText?.Trim() ?? "";
        profile.PublicEmail = Text.OrNull(PublicEmail);
        profile.LinkedInUrl = Text.OrNull(LinkedInUrl);
        profile.GitHubUrl = Text.OrNull(GitHubUrl);
        profile.Principles = [.. Principles.Select(p => new Principle { Title = p.Title.Trim(), Text = p.Text.Trim() })];
        profile.Skills = [.. Skills.Select(s => new SkillGroup { Name = s.Name.Trim(), Items = s.Items.Trim() })];
        profile.Education = [.. Education.Select(e => new EducationItem { Title = e.Title.Trim(), Details = e.Text.Trim() })];
        profile.Languages = [.. Languages.Select(l => new LanguageItem { Name = l.Name.Trim(), Level = l.Level.Trim(), Details = Text.OrNull(l.Details) })];
        profile.WorkLog = [.. WorkLog.Select(w => new LogEntry { Date = w.Date!.Value, Text = w.Text.Trim() })];
    }
}

public class TitledTextInput
{
    [Required(ErrorMessage = "Enter a title."), StringLength(120)] public string Title { get; set; } = "";
    [Required(ErrorMessage = "Enter the text."), StringLength(600)] public string Text { get; set; } = "";
}

public class SkillGroupInput
{
    [Required(ErrorMessage = "Enter a name."), StringLength(60)] public string Name { get; set; } = "";
    [Required(ErrorMessage = "Enter the skills."), StringLength(400)] public string Items { get; set; } = "";
}

public class LanguageInput
{
    [Required(ErrorMessage = "Enter the language."), StringLength(60)] public string Name { get; set; } = "";
    [Required(ErrorMessage = "Enter your level."), StringLength(60)] public string Level { get; set; } = "";
    [StringLength(300)] public string? Details { get; set; }
}

public class LogEntryInput
{
    [Required(ErrorMessage = "Enter a date.")] public DateOnly? Date { get; set; }
    [Required(ErrorMessage = "Say what happened."), StringLength(200)] public string Text { get; set; } = "";
}
