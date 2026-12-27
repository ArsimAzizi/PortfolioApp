using Portfolio.Core.Entities;

namespace Portfolio.Data;

public static class SeedContent
{
    public const string CvFile = "Arsim-Azizi-Portfolio.pdf";

    public static SiteProfile Profile() => new()
    {
        FullName = "Arsim Azizi",
        Headline = "I build web apps for the work behind a business",
        Intro = "Orders, kitchen tickets, time records, job applications, and the admin tools around them. "
            + "I am a .NET developer in North Macedonia with a degree in Applied Programming.",
        Availability = "Open to remote .NET roles",
        ContactHeading = "Looking for a .NET developer? Write to me.",
        ContactText = "Your message goes straight to my inbox on this site, and I answer by email.",
        LinkedInUrl = "https://www.linkedin.com/in/arsim-azizi-a886473aa",
        GitHubUrl = "https://github.com/ArsimAzizi",
        CvFileName = CvFile,
        Principles =
        [
            new() { Title = "I write the spec before the code", Text = "For AttendanceTracker I listed what breaks in the idea first. Every rule in the app comes from that list, and things that are not in version 1 are written down so they stay out." },
            new() { Title = "A test is the proof, not the screen", Text = "A page that says \"Checked in\" does not mean the feature works. I write integration tests that run the real app in memory and send real requests, and I fix what they find." },
            new() { Title = "I use AI, and I check its work", Text = "I build with Claude Code as a pair programmer, and my commit history shows it. My part is the spec, the decisions, reviewing every change and the tests that prove it." }
        ],
        Skills =
        [
            new() { Name = "Back end", Items = "C#, .NET 10, ASP.NET Core MVC and Razor Pages, REST APIs with JWT and OpenAPI, SignalR, LINQ" },
            new() { Name = "Data", Items = "SQL Server, SQLite, Entity Framework Core with migrations, transactions and concurrency checks, Redis caching" },
            new() { Name = "Security", Items = "ASP.NET Core Identity, roles and permissions, two-factor login, anti-forgery, rate limiting" },
            new() { Name = "Front end", Items = "HTML, CSS, JavaScript, Bootstrap 5, htmx, Razor views. Learning React and TypeScript now" },
            new() { Name = "Testing and delivery", Items = "xUnit, integration tests with WebApplicationFactory, Git, pull requests, GitHub Actions" },
            new() { Name = "Also", Items = "Stripe payments and webhooks, email, QR codes, the Anthropic API, and Java from university" }
        ],
        Education =
        [
            new() { Title = "Graduated Engineer in Applied Programming", Details = "Bachelor's degree, 180 ECTS. Faculty of Informatics Sciences, Mother Teresa University, Skopje. Graduated November 2025." }
        ],
        Languages =
        [
            new() { Name = "Albanian", Level = "Native" },
            new() { Name = "English", Level = "B1 (CEFR)", Details = "Certificate from English For Life, June 2026, after 400 class hours. I practise every week and it keeps getting better." }
        ],
        WorkLog =
        [
            new() { Date = new(2026, 11, 13), Text = "Finished version 1 of AttendanceTracker" },
            new() { Date = new(2026, 11, 10), Text = "Added CI to JobApplicationTracker and merged 12 pull requests" },
            new() { Date = new(2026, 11, 1), Text = "DineMenuPro reached 142 commits" },
            new() { Date = new(2026, 9, 11), Text = "Started DineMenuPro" },
            new() { Date = new(2026, 6, 15), Text = "Completed a B1 English course" },
            new() { Date = new(2025, 11, 24), Text = "Graduated in Applied Programming" },
            new() { Date = new(2025, 11, 11), Text = "First commit of JobApplicationTracker" }
        ]
    };

    public static List<Project> Projects() =>
    [
        new()
        {
            Slug = "dinemenupro",
            Name = "DineMenuPro",
            Tagline = "QR menu, ordering and back office for restaurants",
            Summary = "Guests scan the QR code on their table, order from the menu in their own language and pay in cash or by card. The kitchen and the owner see the order live, without refreshing the page. One installation serves many restaurants, and each restaurant only sees its own data.",
            Period = "September to November 2026",
            Size = "4 projects plus tests, about 75,000 lines, 826 xUnit tests",
            CodeNote = "Private, because it is a commercial product. I am happy to show the code on a call.",
            Accent = "#F8E3B5",
            Technologies = ["C#", "ASP.NET Core MVC", "Razor Pages", "EF Core", "SQL Server", "Identity", "SignalR", "Stripe", "htmx", "Bootstrap 5"],
            Highlights =
            [
                new() { Title = "Live kitchen board", Text = "An order that needs the grill and the bar becomes two tickets, and the order is ready only when every station has finished. SignalR sends each change to the open screens." },
                new() { Title = "Each restaurant's data stays separate", Text = "Restaurant data is marked in the model, and a guard on every database query rejects a query that forgets the restaurant filter. A test fails if the guard ever stops running." },
                new() { Title = "Payments that do not trust the browser", Text = "Prices are always calculated on the server. Card payments use Stripe Checkout, and the webhook checks Stripe's signature before it trusts an event." },
                new() { Title = "No double booking", Text = "When two waiters book the same table at the same moment, the check and the insert run in one serializable transaction, so only one booking wins." },
                new() { Title = "Back office", Text = "Split bills in whole cents, reservations, delivery, inventory that goes down when a dish is sold, profit per dish from real supplier invoices, CSV exports and an audit log." },
                new() { Title = "API and phone app", Text = "A version 1 REST API with JWT staff tokens and OpenAPI. Each restaurant's menu installs on a phone as its own app, in Albanian, English, German and Macedonian." }
            ],
            Layers =
            [
                new() { Name = "DineMenuPro", Role = "Web app: controllers, views, areas, SignalR hubs, REST API" },
                new() { Name = "Menu.DataAccess", Role = "DbContext, migrations and business services" },
                new() { Name = "Menu.Models", Role = "Entities and view models" },
                new() { Name = "Menu.Utility", Role = "Roles, permissions, statuses and shared helpers" }
            ],
            Images =
            [
                new() { FileName = "dinemenupro-kitchen.webp", AltText = "Kitchen board with order tickets in three columns: new, preparing and ready", Width = 1600, Height = 1000 },
                new() { FileName = "dinemenupro-menu-phone.webp", AltText = "The guest menu on a phone, with search, categories and best sellers", Width = 585, Height = 1266 },
                new() { FileName = "dinemenupro-dashboard.webp", AltText = "Owner dashboard with today's orders, revenue and quick actions", Width = 1600, Height = 1000 },
                new() { FileName = "dinemenupro-menu.webp", AltText = "The guest menu in a desktop browser", Width = 1600, Height = 1000 }
            ]
        },
        new()
        {
            Slug = "attendancetracker",
            Name = "AttendanceTracker",
            Tagline = "Employee check-in, check-out and working hours",
            Summary = "Employees record their working time with one button. Admins see who is in right now, fix mistakes with a written reason, approve correction requests and export hours. Every change to a time record is audited.",
            Period = "November 2026",
            Size = "4 projects plus tests, about 18,000 lines, 401 xUnit tests",
            RepoUrl = "https://github.com/ArsimAzizi/AttendanceTracker",
            Accent = "#DCDDFA",
            Technologies = ["C#", "ASP.NET Core MVC", "Clean Architecture", "EF Core", "SQL Server", "Identity", "xUnit", "SQLite"],
            Highlights =
            [
                new() { Title = "Spec first", Text = "Before any code, I wrote down eight ways the idea breaks in real life, and the decision for each one." },
                new() { Title = "Time done right", Text = "Times are stored in UTC and shown in the company's time zone. DateTime.Now and similar calls fail the build, and \"now\" comes from TimeProvider, so tests control the clock." },
                new() { Title = "One open session per employee", Text = "A filtered unique index in the database enforces it, and a test sends parallel check-ins to prove it." },
                new() { Title = "No silent edits", Text = "Nothing is hard-deleted. An admin change needs a reason and writes an audit row in the same transaction." },
                new() { Title = "Real access control", Text = "Employees only see their own records. Asking for another employee's record returns 404, not just a hidden link." },
                new() { Title = "The daily work around it", Text = "Correction requests that nobody can approve for themselves, work schedules with lateness, a dashboard and CSV reports." }
            ],
            Layers =
            [
                new() { Name = "Web", Role = "MVC controllers and views" },
                new() { Name = "Infrastructure", Role = "EF Core, Identity and seeding" },
                new() { Name = "Application", Role = "Services and interfaces" },
                new() { Name = "Domain", Role = "Entities and rules. References nothing" }
            ],
            Images =
            [
                new() { FileName = "attendance-dashboard.webp", AltText = "Admin dashboard showing who is checked in now, pending corrections and late arrivals", Width = 1600, Height = 1000 },
                new() { FileName = "attendance-reports.webp", AltText = "Report of hours and lateness for each employee, with CSV export", Width = 1600, Height = 1000 },
                new() { FileName = "attendance-corrections.webp", AltText = "Correction requests with the current time, the requested time and the reason", Width = 1600, Height = 1000 }
            ]
        },
        new()
        {
            Slug = "jobapplicationtracker",
            Name = "JobApplicationTracker",
            Tagline = "Every job application, note and status in one place",
            Summary = "Users follow each application from Applied to Offer or Rejected, with the company, notes, documents, tags, and follow-up and interview dates. Admins manage users, roles and deleted items. This is my longest project: I started it in November 2025 and I keep improving it.",
            Period = "November 2025 to November 2026",
            Size = "4 projects plus tests, about 18,000 lines, 47 xUnit tests",
            RepoUrl = "https://github.com/ArsimAzizi/JobApplicationTracker_Project",
            Accent = "#FBD9BF",
            Technologies = ["C#", "ASP.NET Core MVC", "EF Core", "SQL Server", "Identity", "Redis", "Mailjet", "GitHub Actions"],
            Highlights =
            [
                new() { Title = "Secure sign-in", Text = "Email confirmation, two-factor login with an authenticator app, Facebook login and account lockout." },
                new() { Title = "Recycle bin", Text = "Deletes are soft: admins see who deleted what and when, and can restore it." },
                new() { Title = "Safe concurrent edits", Text = "Applications and notes use row versions, and every note edit is kept in a history." },
                new() { Title = "User and admin areas", Text = "Dashboards and charts, user and role management, and an audit log." },
                new() { Title = "Team-style workflow", Text = "Feature branches merged through pull requests, with tests running in GitHub Actions." }
            ],
            Layers =
            [
                new() { Name = "JobApplicationTracker", Role = "Web app with user and admin areas" },
                new() { Name = "Tracker.DataAccess", Role = "DbContext, migrations and services" },
                new() { Name = "Tracker.Models", Role = "Entities and view models" },
                new() { Name = "Tracker.Utility", Role = "Shared constants and helpers" }
            ],
            Images =
            [
                new() { FileName = "jobtracker-applications.webp", AltText = "List of job applications with company, title, status and date", Width = 1600, Height = 1000 },
                new() { FileName = "jobtracker-dashboard.webp", AltText = "Admin dashboard with totals for applications, interviews, offers and rejections", Width = 1600, Height = 1000 },
                new() { FileName = "jobtracker-details.webp", AltText = "One application with its company, status, timeline and documents", Width = 1600, Height = 1000 }
            ]
        }
    ];
}
