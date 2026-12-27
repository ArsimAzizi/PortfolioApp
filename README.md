# Portfolio

My portfolio as a full-stack web app. The front end is React, the back end is ASP.NET Core MVC on .NET 11, and the data is in SQLite.

Visitors read about my projects and send me messages. I sign in to add projects, upload pictures, read messages and see how often each page was opened. None of that needs a code change.

## Run it

You need the [.NET 11 SDK](https://dotnet.microsoft.com/download).

```
dotnet run --project src/Portfolio.Web
```

Open http://localhost:5080. The first start creates the database and fills it with three projects.

In Visual Studio, open `Portfolio.sln`, right-click **Portfolio.Web**, choose **Set as Startup Project** and press F5.

### Create your account

1. Look in the window where the app runs. It says: `This site has no owner yet. Open /admin and use this setup code: ...`
2. Open http://localhost:5080/admin and enter that code, your email and a password.

This works once. Without the code, the first stranger on a new site could make it theirs.

**Forgot the password?** Stop the app, run the line below, and start again. Your content stays.

```
dotnet run --project src/Portfolio.Web -- reset-owner
```

## Change the React code

You also need [Node.js](https://nodejs.org) 22 or newer. Use two terminals:

```
dotnet run --project src/Portfolio.Web
```

```
cd client
npm install
npm run dev
```

Work on http://localhost:5173. It reloads when you save a file. When you are done, `npm run build` puts the finished files into the .NET app.

After a fresh `git clone`, run `npm install` and `npm run build` once, because the built files are not in Git.

## Tests

```
dotnet test
```

66 tests. Most of them start the real app in memory, with a real SQLite database, and send real requests.

## How it is built

```
client/                React, TypeScript, Vite
  src/api/             Requests, queries and types
  src/components/      Parts shared by the public pages and the admin area
  src/hooks/, src/lib/ Small shared helpers
  src/pages/           Public pages, with a folder each for home and project
  src/admin/           Admin area, loaded only when it is opened
  src/styles/          Base styles, then one folder each for the public site and the admin area
src/Portfolio.Core/    Entities and rules. References nothing
src/Portfolio.Data/    EF Core: DbContext, migrations, starting content
src/Portfolio.Web/     ASP.NET Core MVC: controllers, page shell, uploads, login, email
tests/Portfolio.Tests/ xUnit
```

One request to `/projects/dinemenupro`:

1. `SiteController` finds the project and returns the `Shell.cshtml` view. The title, description and picture for that page are already in the HTML, because Google and LinkedIn read them without running JavaScript.
2. The same HTML carries the project's data as JSON, so React shows the page without a second request.
3. After that, React calls the JSON API: `/api/...` for everybody, `/api/admin/...` for the owner.

### Decisions worth knowing

| Decision | Reason |
|---|---|
| SQLite, not SQL Server | One owner and a few dozen rows. No server to pay for, and a backup is a copy of one folder. |
| One address for React and the API | The login cookie stays `HttpOnly` and `SameSite=Strict`, and no CORS rules are needed. |
| Highlights, layers and skills are JSON columns | They are always read and saved together with their project or profile. |
| Uploads are checked by their bytes | A file name and a content type are only claims. The server also picks the stored name. |
| Every save sends the version it started from | Two open tabs cannot overwrite each other without a warning. |
| Messages are saved first and emailed later | A broken mail server cannot lose a message. |
| Page views are counted without visitor data | No address, cookie or browser name is stored. |

## Get messages by email (optional)

Messages always arrive in the admin inbox. To get them by email too, set these values. With Gmail you need an [app password](https://support.google.com/accounts/answer/185833), not your normal one.

```
cd src/Portfolio.Web
dotnet user-secrets set "Smtp:Host" "smtp.gmail.com"
dotnet user-secrets set "Smtp:User" "you@gmail.com"
dotnet user-secrets set "Smtp:Password" "your app password"
dotnet user-secrets set "Smtp:From" "you@gmail.com"
dotnet user-secrets set "Smtp:To" "you@gmail.com"
```

User secrets work only on your own computer. On a server, use settings or environment variables with two underscores: `Smtp__Host`. Never put the password in `appsettings.json`.

## Put it online

```
dotnet publish src/Portfolio.Web -c Release -o publish
```

This builds React first, so it needs Node.js on the computer where you run it. Then copy the `publish` folder to the host.

The host must do two things. Check both before you choose one:

- run ASP.NET Core 11 (GitHub Pages and other static hosts cannot)
- **keep a folder between deployments.** The database and uploads are in `App_Data`. If a deployment empties it, everything you added is gone.

Set `Storage__Path` to a folder outside the app if the host offers one. If the app runs behind a proxy, set `Proxy__TrustForwardedHeaders` to `true`.

After the first deployment:

1. Read the setup code in the host's log and create your account at once. You can also choose the code yourself with `Setup__Code`.
2. Open the `http://` address and check that it changes to `https://`.
3. Send yourself a message through the contact form.
4. Deploy a second time and check that the message is still there.

**Backup:** stop the app and copy the `App_Data` folder.

## Change the database

```
dotnet tool install --global dotnet-ef
dotnet ef migrations add YourChange --project src/Portfolio.Data --startup-project src/Portfolio.Web
```

The app applies new migrations when it starts. A test fails if the model and the migrations do not match.
