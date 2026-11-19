# Week 4: Professional tools (Days 22–30)

Days 22–27 are **one project each**. Days 28–30 are **one big capstone project** you keep working in.

Some days need the internet to download packages. Do those at home.

---

# Day 22: Async and await

**Goal:** wait for slow things without freezing the program.

```bash
cd ~/30Days-with-csharp/progress && dotnet new console -o Day22 && cd Day22
```

## The idea

Downloading, reading files or talking to a database is slow. `await` means "start this, and come back when it's done". A `Task` is a job that finishes later.

```csharp
async Task<string> DownloadAsync(string name, int ms)
{
    Console.WriteLine($"Start {name}");
    await Task.Delay(ms); // pretend to be slow
    Console.WriteLine($"Done {name}");
    return $"{name} data";
}
```

- `async` on the method lets you use `await` inside it.
- Return `Task` instead of `void`, or `Task<T>` instead of `T`.
- Method names end in `Async` by convention.
- Top-level code can use `await` directly.

## One after another vs. together

```csharp
using System.Diagnostics;

var timer = Stopwatch.StartNew();

await DownloadAsync("A", 1000);
await DownloadAsync("B", 1000);
await DownloadAsync("C", 1000);
Console.WriteLine($"In order: {timer.ElapsedMilliseconds} ms"); // about 3000

timer.Restart();

Task<string> a = DownloadAsync("A", 1000);
Task<string> b = DownloadAsync("B", 1000);
Task<string> c = DownloadAsync("C", 1000);
string[] results = await Task.WhenAll(a, b, c);
Console.WriteLine($"Together: {timer.ElapsedMilliseconds} ms"); // about 1000
```

Starting the tasks first and awaiting them all together lets them overlap.

## Mistakes to avoid

- `async void`: you can't wait for it or catch its errors. Use `async Task`.
- `.Result` or `.Wait()`: blocks and can freeze. Use `await`.
- Forgetting `await`: the work starts but you never wait for it (warning CS4014).

## Exercise

1. Write `DownloadAsync` and time 3 downloads in order, then together.
2. Give them different delays (500, 1500, 1000). How long does "together" take, and why?
3. Use `Task.WhenAny` to print which one finished first.

## Check yourself

1. What does `await` do?
2. Why is `async Task` better than `async void`?
3. Why is "together" as long as the slowest task, not the sum?

---

# Day 23: HTTP, JSON and NuGet

**Goal:** get real data from the internet.

```bash
cd ~/30Days-with-csharp/progress && dotnet new console -o Day23-Weather && cd Day23-Weather
```

## Calling an API

[Open-Meteo](https://open-meteo.com/) is free and needs no key.

`Weather.cs`:

```csharp
using System.Text.Json.Serialization;

record WeatherResponse(
    [property: JsonPropertyName("current")] CurrentWeather Current);

record CurrentWeather(
    [property: JsonPropertyName("temperature_2m")] double Temperature,
    [property: JsonPropertyName("wind_speed_10m")] double WindSpeed);
```

`JsonPropertyName` matches the JSON's names to your C# names.

`Program.cs`:

```csharp
using System.Net.Http.Json;

using var http = new HttpClient();
string url = "https://api.open-meteo.com/v1/forecast?latitude=-33.87&longitude=151.21&current=temperature_2m,wind_speed_10m";

try
{
    var data = await http.GetFromJsonAsync<WeatherResponse>(url);
    Console.WriteLine($"Temperature: {data!.Current.Temperature} °C");
    Console.WriteLine($"Wind: {data.Current.WindSpeed} km/h");
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"Network problem: {ex.Message}");
}
```

Open the URL in a browser first to see the raw JSON.

## NuGet packages

NuGet is where C# libraries live. To add one:

```bash
dotnet add package Spectre.Console
```

It's added to your `.csproj` file. Then `using Spectre.Console;` and, for example:

```csharp
AnsiConsole.MarkupLine("[green]It's sunny[/]");
```

Browse packages at [nuget.org](https://www.nuget.org/).

## Exercise

1. Print the current temperature and wind for your city (search "latitude longitude" for it).
2. Ask the user to pick from 3 cities, stored in a `Dictionary<string, (double Lat, double Lon)>`.
3. Turn off Wi-Fi and run it. It must print a clear message, not crash.
4. **Bonus:** add `daily=temperature_2m_max` to the URL and show the next 7 days. Use Spectre.Console to draw a table.

## Check yourself

1. What does `GetFromJsonAsync<T>` do in one call?
2. Why is `JsonPropertyName` needed here?
3. What does `dotnet add package` change in your project?

---

# Day 24: Modern C#

**Goal:** write shorter, clearer code with newer features.

```bash
cd ~/30Days-with-csharp/progress && cp -r Day14-LibrarySystem Day24-LibraryRefactor && cd Day24-LibraryRefactor
```

Today you copy the library system and improve it. It must behave exactly the same.

## Pattern matching

```csharp
object thing = 42;

if (thing is int n && n > 10)
{
    Console.WriteLine($"Big int: {n}");
}

string describe = thing switch
{
    int i when i < 0 => "negative",
    int i => $"int {i}",
    string s => $"text of length {s.Length}",
    null => "nothing",
    _ => "something else"
};
```

Property patterns:

```csharp
string status = book switch
{
    { IsBorrowed: true } => "Out",
    { Author: "Herbert" } => "Classic, available",
    _ => "Available"
};
```

## Extension methods

Add methods to types you didn't write. They go in a `static class`.

```csharp
static class StringExtensions
{
    public static bool ContainsIgnoreCase(this string text, string part)
    {
        return text.Contains(part, StringComparison.OrdinalIgnoreCase);
    }
}

"Dune Messiah".ContainsIgnoreCase("dune"); // True
```

The `this` before the first parameter is what makes it an extension.

## Shorter syntax

```csharp
// Collection expressions
List<int> nums = [1, 2, 3];
int[] more = [..nums, 4, 5];   // .. spreads another collection in

// Target-typed new
Book b = new("Dune", "Herbert");

// Expression-bodied members
public int Count => books.Count;
public override string ToString() => $"{Title} by {Author}";

// Primary constructors (C# 12)
class Member(string name)
{
    public string Name { get; } = name;
}

// Raw strings: no escaping needed
string json = """
    { "name": "Alex" }
    """;
```

## Exercise

Refactor the copied library system:

1. Replace at least two `if`/`else` chains with switch expressions or patterns.
2. Write one extension method and use it (title search is a good one).
3. Use collection expressions and `=>` members wherever they fit.
4. Run through every menu option and check that nothing changed.

## Check yourself

1. What does `when` add to a switch arm?
2. What makes a method an extension method?
3. Why must behavior stay the same during a refactor?

---

# Day 25: Unit testing

**Goal:** let the computer check your code for you, every time.

## Setting up

Tests live in a separate project next to the code.

```bash
cd ~/30Days-with-csharp/progress && mkdir Day25 && cd Day25
dotnet new classlib -o Bank
dotnet new xunit -o Bank.Tests
dotnet add Bank.Tests reference Bank
```

`classlib` makes a project with no top-level code, just classes. Copy `BankAccount.cs` and `InsufficientFundsException.cs` from Day 17 into `Bank/`, and make the classes `public` so the test project can see them.

## A test

`Bank.Tests/BankAccountTests.cs`:

```csharp
public class BankAccountTests
{
    [Fact]
    public void Deposit_AddsToBalance()
    {
        // Arrange
        var acc = new BankAccount("Alex", 100);

        // Act
        acc.Deposit(50);

        // Assert
        Assert.Equal(150, acc.Balance);
    }

    [Fact]
    public void Withdraw_TooMuch_Throws()
    {
        var acc = new BankAccount("Alex", 100);

        Assert.Throws<InsufficientFundsException>(() => acc.Withdraw(101));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Deposit_NotPositive_Throws(decimal amount)
    {
        var acc = new BankAccount("Alex", 100);

        Assert.Throws<ArgumentException>(() => acc.Deposit(amount));
    }
}
```

Run them:

```bash
cd Bank.Tests && dotnet test
```

- `[Fact]`: one test.
- `[Theory]` with `[InlineData]`: the same test with different inputs.
- Name tests `What_When_Expected`, so a failure explains itself.
- **Arrange, Act, Assert**: set up, do the thing, check the result.

## Exercise

1. Set up the two projects and get the 3 tests above passing.
2. Add tests for: withdrawing exactly the full balance, withdrawing a negative amount, and two accounts staying separate.
3. Break `Withdraw` on purpose (change `>` to `>=`). Run the tests and read the failure. Fix it.

**Bonus:** move `Report.cs` from Day 21 into a class library and test the totals.

## Check yourself

1. `[Fact]` vs. `[Theory]`?
2. Why does testing need the code in a `classlib` instead of a console app?
3. Why break the code on purpose?

---

# Day 26: Databases with SQLite and EF Core

**Goal:** store data in a real database instead of a JSON file.

```bash
cd ~/30Days-with-csharp/progress && dotnet new console -o Day26-ExpenseDb && cd Day26-ExpenseDb
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
```

## A little SQL first

A database holds **tables**, like spreadsheets. Each row is one item.

```sql
SELECT * FROM Expenses WHERE Amount > 20 ORDER BY Date;
INSERT INTO Expenses (Description, Amount) VALUES ('Lunch', 12.5);
UPDATE Expenses SET Amount = 15 WHERE Id = 3;
DELETE FROM Expenses WHERE Id = 3;
```

EF Core writes this SQL for you from C# and LINQ.

## The model and context

`Expense.cs`:

```csharp
class Expense
{
    public int Id { get; set; } // EF uses Id as the key automatically
    public string Description { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
}
```

`AppDb.cs`:

```csharp
using Microsoft.EntityFrameworkCore;

class AppDb : DbContext
{
    public DbSet<Expense> Expenses => Set<Expense>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite("Data Source=expenses.db");
    }
}
```

## Using it

```csharp
using var db = new AppDb();
db.Database.EnsureCreated(); // makes the file and table if missing

// Create
db.Expenses.Add(new Expense { Description = "Lunch", Category = "Food", Amount = 12.5m, Date = DateTime.Today });
db.SaveChanges();

// Read, with normal LINQ
var food = db.Expenses.Where(e => e.Category == "Food").OrderBy(e => e.Date).ToList();

// Update
var first = db.Expenses.First();
first.Amount = 15;
db.SaveChanges();

// Delete
db.Expenses.Remove(first);
db.SaveChanges();
```

Nothing is written until `SaveChanges()`.

SQLite stores decimals as text, so sorting by `Amount` in the database may warn. Sorting after `.ToList()` always works.

## Exercise

Copy your Day 21 expense tracker in, then:

1. Replace `ExpenseStore`'s JSON code with `AppDb`. Keep the same menu.
2. Delete uses the `Id` instead of a list position.
3. Close and reopen: the data is still there, now in `expenses.db`.
4. **Bonus:** open `expenses.db` with [DB Browser for SQLite](https://sqlitebrowser.org/) and look at the table.

## Check yourself

1. What does `SaveChanges()` do, and what happens if you forget it?
2. What's a `DbSet`?
3. Why is a database better than one JSON file once you have lots of data?

---

# Day 27: Web APIs

**Goal:** make a program other programs can talk to over HTTP.

```bash
cd ~/30Days-with-csharp/progress && dotnet new web -o Day27-TodoApi && cd Day27-TodoApi
```

## A minimal API

`Todo.cs`:

```csharp
record Todo(int Id, string Title, bool Done);
```

`Program.cs`:

```csharp
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var todos = new List<Todo>();
int nextId = 1;

app.MapGet("/todos", () => todos);

app.MapGet("/todos/{id}", (int id) =>
{
    var todo = todos.FirstOrDefault(t => t.Id == id);
    return todo is null ? Results.NotFound() : Results.Ok(todo);
});

app.MapPost("/todos", (Todo input) =>
{
    if (string.IsNullOrWhiteSpace(input.Title))
    {
        return Results.BadRequest("Title is required");
    }

    var todo = input with { Id = nextId++ };
    todos.Add(todo);
    return Results.Created($"/todos/{todo.Id}", todo);
});

app.MapDelete("/todos/{id}", (int id) =>
{
    int removed = todos.RemoveAll(t => t.Id == id);
    return removed > 0 ? Results.NoContent() : Results.NotFound();
});

app.Run();
```

Run `dotnet run` and note the URL it prints, like `http://localhost:5123`.

## Testing with curl

In a second terminal:

```bash
curl http://localhost:5123/todos
curl -X POST http://localhost:5123/todos -H "Content-Type: application/json" -d '{"id":0,"title":"Learn C#","done":false}'
curl http://localhost:5123/todos/1
curl -X DELETE http://localhost:5123/todos/1
curl -i http://localhost:5123/todos/99
```

`-i` shows the status code.

## Status codes

| Code | Meaning | When |
|---|---|---|
| 200 OK | It worked, here's the data | `GET` |
| 201 Created | Made something new | `POST` |
| 204 No Content | It worked, nothing to send back | `DELETE` |
| 400 Bad Request | Your input is wrong | Validation fails |
| 404 Not Found | That doesn't exist | Unknown id |

## Exercise

1. Get the API above running and try every curl command.
2. Add `MapPut("/todos/{id}", ...)` to update a todo. Return 404 if it doesn't exist.
3. Add `GET /todos?done=true` to filter. Add `bool? done` as a parameter and it's read from the query string.
4. **Bonus:** open the URL with `/todos` in your browser.

## Check yourself

1. What's the difference between `MapGet` and `MapPost`?
2. When do you return 400, and when 404?
3. Why does the list empty itself when you restart?

---

# Days 28–30: Capstone: task manager API

**One project for all three days.** This is the thing you show people.

```bash
cd ~/30Days-with-csharp/progress && dotnet new web -o TaskManager && cd TaskManager
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
```

## What it does

A REST API for tasks with a title, description, status (`Todo`, `InProgress`, `Done`), priority and due date, stored in SQLite.

## Day 28: Design and structure

### Folder layout

```
TaskManager/
  Program.cs            setup and endpoints only
  Models/TaskItem.cs
  Models/TaskStatus.cs  enum
  Data/AppDb.cs
  Services/ITaskService.cs
  Services/TaskService.cs
  Dtos/CreateTaskRequest.cs
```

Folders are only for tidiness. C# doesn't care where a `.cs` file is.

### Dependency injection

Instead of each piece making its own `new AppDb()`, you register things once, and ASP.NET hands them to whoever asks.

```csharp
builder.Services.AddDbContext<AppDb>(o => o.UseSqlite("Data Source=tasks.db"));
builder.Services.AddScoped<ITaskService, TaskService>();
```

```csharp
class TaskService : ITaskService
{
    private readonly AppDb db;

    public TaskService(AppDb db) // given to you automatically
    {
        this.db = db;
    }

    public List<TaskItem> GetAll() => db.Tasks.ToList();
}
```

```csharp
app.MapGet("/tasks", (ITaskService service) => service.GetAll());
```

The endpoint asks for `ITaskService` and doesn't know or care that it's `TaskService`. That's Day 11's interfaces doing real work.

For `AddDbContext`, change `AppDb` to take options in its constructor:

```csharp
class AppDb(DbContextOptions<AppDb> options) : DbContext(options)
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
}
```

### Day 28 goal

The model, the enum, `AppDb`, the service with `GetAll` and `Create`, and `GET /tasks` and `POST /tasks` working through curl.

## Day 29: Finish the features

1. `GET /tasks/{id}`, `PUT /tasks/{id}`, `DELETE /tasks/{id}`.
2. Filtering: `GET /tasks?status=Done&priority=1`.
3. Validation: title required and under 100 characters, due date not in the past. Return 400 with a clear message.
4. Correct status codes everywhere (200, 201, 204, 400, 404).
5. A test project for `TaskService`. Use the `Microsoft.EntityFrameworkCore.InMemory` package for a test database.

## Day 30: Ship it

1. **Logging:** ask for `ILogger<TaskService>` in the constructor and log creates and deletes.
2. **Configuration:** move the connection string into `appsettings.json` and read it with `builder.Configuration.GetConnectionString("Default")`.
3. **Publish:**
   ```bash
   dotnet publish -c Release -o out
   ```
   Then run the result in `out/`.
4. **README:** what it does, how to run it, every endpoint with an example curl, and what you'd add next.
5. **Push it** to its own GitHub repo:
   ```bash
   git init && git add . && git commit -m "Task manager API"
   gh repo create TaskManager --public --source . --push
   ```
   Add a `.gitignore` first with `dotnet new gitignore`.

**That's 30 days. You can write C#.**

## Where to go next

- **Blazor:** web pages in C#.
- **Unity or Godot:** games in C#.
- **.NET MAUI:** phone and desktop apps.
- **Authentication:** add logins to your API with JWT.
- Build something for yourself. That's where you really learn.
