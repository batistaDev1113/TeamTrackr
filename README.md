# TeamTrackr

A team task-tracking web app built with Blazor Server and Entity Framework Core. Create tasks, assign them to teammates, and follow progress through their status: Not Started, In Progress, or Completed.

## Features

- Task list showing completed tasks with strikethrough
- Incomplete-task counter above the list
- Create, edit, view details, and delete tasks with data annotation validation
- Task status stored as an enum (`NotStarted`, `InProgress`, `Completed`)
- Task grid with sortable columns built on Blazor QuickGrid
- SQL Server persistence with EF Core migrations
- Soccer-themed landing page and layout

## Tech stack

- .NET 8 / ASP.NET Core Blazor Web App (Interactive Server components registered; pages render statically)
- Entity Framework Core 9 with SQL Server (LocalDB for local development)
- Blazor QuickGrid and its Entity Framework adapter
- Bootstrap 5 (bundled under `TeamTrackr/wwwroot/bootstrap`) and Bootstrap Icons (CDN)

## Project structure

```
TeamTrackr/
├── Components/
│   ├── Layout/              MainLayout, NavMenu
│   └── Pages/
│       ├── Home.razor
│       └── TaskItemPages/   TasksDisplay, Create, Edit, Details, Delete
├── Core/Services/           ITaskItemService, TaskItemService (CRUD via IDbContextFactory)
├── Data/                    TeamTrackrContext
├── Model/
│   ├── TaskItem.cs
│   └── Enum/                TaskItemStatus, TaskItemStatusExtensions
├── Migrations/
├── Program.cs
└── appsettings.json
```

## Routes

| Route | Page |
| --- | --- |
| `/` | Home |
| `/taskitems` | Task list (QuickGrid) |
| `/taskitems/create` | Create task |
| `/taskitems/edit` | Edit task |
| `/taskitems/details` | Task details |
| `/taskitems/delete` | Delete task |

## Getting started

Prerequisites: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) and SQL Server (LocalDB is used by default on Windows).

```bash
git clone https://github.com/batistaDev1113/TeamTrackr.git
cd TeamTrackr
```

1. Configure the database connection string `ConnectionStrings:DefaultConnection` in `TeamTrackr/appsettings.json`. The default points at `(localdb)\mssqllocaldb`; change it if you use another SQL Server instance.
2. Apply the EF Core migrations (requires the `dotnet-ef` tool: `dotnet tool install --global dotnet-ef`):

   ```bash
   dotnet ef database update --project TeamTrackr
   ```

3. Run the app:

   ```bash
   dotnet run --project TeamTrackr
   ```

   Then open `https://localhost:7162`.

## License

MIT — see [LICENSE.txt](LICENSE.txt).
