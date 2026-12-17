# HealthTrack

![Tests](https://github.com/jackboyleATU/.MAUI-Health-App/actions/workflows/tests.yml/badge.svg)

A cross-platform health tracker for **Android** and **Windows**, built with .NET MAUI (.NET 10).

HealthTrack records steps, calories, sleep, heart rate, workouts and health measurements. It tracks daily goals and shows trends over time. All data is simulated so it can be demonstrated without a sensor or device.

| Dashboard | Trends | Metric detail | Goals |
|---|---|---|---|
| ![](docs/screenshots/dashboard.png) | ![](docs/screenshots/trends.png) | ![](docs/screenshots/detail.png) | ![](docs/screenshots/goals.png) |

## Features

- **Profile:** Create and edit profile.
- **Goals:** daily targets for steps, calories and sleep.
- **Health measurements:** record heart rate, blood oxygen and weight.
- **Exercise:** time a workout with the stopwatch or log a past one.
- **Summary:** a dashboard showing today's figures against each goal.
- **History:** workout and measurement history.
- **Trends:** week, month and year comparisons, an automatic insight, a line chart and personal bests.
- **Charts:** 30-minute bar charts, a heart rate min/max range chart, and line charts that use monthly averages for the year view.
- **Settings:** metric or imperial units, light, dark or system theme, CSV export, and delete all data.
- **Persistence:** all data is stored locally in SQLite.

## Tech stack

| | |
|---|---|
| Framework | .NET MAUI, .NET 10 |
| Platforms | Android, Windows |
| MVVM | CommunityToolkit.Mvvm 8.4.2 (`[ObservableProperty]`, `[RelayCommand]`) |
| UI helpers | CommunityToolkit.Maui 16.0.0 |
| Database | sqlite-net-pcl 1.11.285 |
| Charts | Custom `GraphicsView` / `IDrawable` controls (no chart library) |
| Tests | xUnit 2.9.3 |

## Getting started

**Requirements:** Visual Studio 2022 or later with the .NET MAUI workload and the .NET 10 SDK. Running on Android needs an Android emulator or device.

1. Clone the repository.
2. Open `HealthTracker181486.slnx`.
3. Choose **Android emulator** or Windows machine as the target, then run.
4. On first launch, create a profile. The app generates simulated wearable data so the charts and trends have something to show.

To run the tests, open **Test Explorer** and run all tests, or run:

```
dotnet test HealthTracker181486.Tests
```

## Project structure

```
src/HealthTracker181486/
├── Models/        SQLite tables (User, Goal, GoalType, ExerciseSession, ...)
├── Data/          Database connection, generic repository, seeder, sample data
├── Services/      Business logic: summaries, goals, exercise, export, settings
├── ViewModels/    One ViewModel per page (MVVM)
├── View/          XAML pages with minimal code-behind
├── Controls/      Custom charts and the rounded progress bar
└── Resources/     Styles, light and dark themes, colours, icons
HealthTracker181486.Tests/   xUnit tests for services, validation and data
```

## Architecture

- **MVVM:** pages bind to ViewModels through compiled bindings (`x:DataType`). The code-behind only sets the binding context and triggers loading.
- **Dependency injection:** services, repositories, pages and ViewModels are registered in `MauiProgram.cs`.
- **Repository pattern:** a generic `Repository<T>` handles basic database operations. The specific repositories add queries and foreign key checks.
- **Normalised data model:** `ExerciseType`, `GoalType` and `MeasurementType` are lookup tables referenced by foreign keys. `DailySummary` is calculated when needed instead of being stored, so it can never go out of date.
- **Times:** stored in UTC and shown in local time. Activity is recorded in 30-minute slots (48 per day).
- **Shell navigation:** routes with query parameters. For example, `MetricDetail?metric=Steps` lets one detail page serve all four metrics.
- **Theming:** light and dark resource dictionaries are swapped at runtime, and pages use `DynamicResource` keys.

## Author

Jack Boyle (L00181486), Applied Computing, ATU Letterkenny
