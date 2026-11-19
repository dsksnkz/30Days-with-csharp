# Week 3: Writing real C# (Days 15–21)

Same rule as Week 2: **one new project per day**, one class per file, and only top-level code in `Program.cs`.

```bash
cd ~/30Days-with-csharp/progress && dotnet new console -o Day15 && cd Day15
```

---

# Day 15: Collections

**Goal:** store groups of things that grow and shrink.

Arrays have a fixed size. Collections don't.

## `List<T>`

`T` is the type inside. `List<string>` is a list of strings.

```csharp
var names = new List<string> { "Alex", "Sam" };

names.Add("Kim");
names.Remove("Sam");
Console.WriteLine(names.Count);     // 2 (Count, not Length)
Console.WriteLine(names[0]);        // Alex
Console.WriteLine(names.Contains("Kim")); // True

foreach (string n in names)
{
    Console.WriteLine(n);
}
```

Don't `Add` or `Remove` inside a `foreach` over the same list. It crashes with `InvalidOperationException`.

## `Dictionary<TKey, TValue>`

Looks things up by a key, like a phone book.

```csharp
var phone = new Dictionary<string, string>();

phone["Alex"] = "0400 111 222";     // add or replace
phone.Add("Sam", "0400 333 444");   // add only: crashes if Sam exists

if (phone.TryGetValue("Alex", out string? number))
{
    Console.WriteLine(number);
}

phone.Remove("Sam");

foreach (var pair in phone)
{
    Console.WriteLine($"{pair.Key}: {pair.Value}");
}
```

`phone["Nobody"]` crashes with `KeyNotFoundException`. Use `TryGetValue` or `ContainsKey` first.

## The others

| Type | Use it for |
|---|---|
| `HashSet<T>` | No duplicates. `Add` returns `false` if it's already there |
| `Queue<T>` | First in, first out, like a line at a shop: `Enqueue`, `Dequeue` |
| `Stack<T>` | Last in, first out, like a pile of plates or undo: `Push`, `Pop` |

## Exercise: contact book

Files: `Contact.cs` (a record with `Name`, `Phone`, `Email`) and `Program.cs`.

1. Store contacts in a `Dictionary<string, Contact>`, keyed by lowercase name.
2. Menu: add, find by name, delete, list all, quit.
3. Adding an existing name asks whether to replace it.
4. Finding or deleting a missing name prints `Not found`.

**Bonus:** keep a `Stack<string>` of actions and add an "undo last delete" option.

## Check yourself

1. When would you pick a `List` over an array?
2. Why use `TryGetValue` instead of `phone[name]`?
3. Queue or stack for an undo button? Why?

---

# Day 16: Generics

**Goal:** write one class that works with any type.

You've already used generics: `List<T>` works for strings, ints or books. Now write your own.

`Repository.cs`:

```csharp
class Repository<T>
{
    private readonly List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public List<T> GetAll()
    {
        return items;
    }

    public bool Remove(T item)
    {
        return items.Remove(item);
    }

    public int Count => items.Count; // => is a short property
}
```

```csharp
var books = new Repository<Book>();
books.Add(new Book("Dune", "Herbert"));

var numbers = new Repository<int>();
numbers.Add(42);
// numbers.Add("hi"); // error CS1503: it's a repository of int
```

## Constraints

`where` limits what `T` can be, so you can use its members.

```csharp
interface IHasId
{
    int Id { get; }
}

class Repository<T> where T : IHasId
{
    private readonly List<T> items = new();

    public T? FindById(int id)
    {
        foreach (T item in items)
        {
            if (item.Id == id) // allowed, because T must have Id
            {
                return item;
            }
        }
        return default;
    }
}
```

Common ones: `where T : class` (reference types), `where T : struct` (value types), `where T : SomeInterface`.

## Generic methods

```csharp
T Biggest<T>(T a, T b) where T : IComparable<T>
{
    return a.CompareTo(b) > 0 ? a : b;
}

Console.WriteLine(Biggest(3, 7));         // 7
Console.WriteLine(Biggest("ant", "bee")); // bee
```

`a ? b : c` means "if a then b, else c".

## Exercise

Files: `IHasId.cs`, `Repository.cs`, `Book.cs`, `Student.cs`, `Program.cs`.

1. `Repository<T> where T : IHasId` with `Add`, `GetAll`, `FindById` and `Remove`.
2. `Book` and `Student` both implement `IHasId`.
3. Make one repository of each, add 3 items, find one by id, remove one, print what's left.
4. Adding a duplicate id should be refused.

## Check yourself

1. What does the `T` in `Repository<T>` stand for?
2. Why does `item.Id` only compile with the constraint?
3. What does `default` return for a class? For an `int`?

---

# Day 17: Exceptions

**Goal:** stop crashing on bad input, and report real errors properly.

## `TryParse` for user input

The proper fix for the `abc` crash from Day 2:

```csharp
if (int.TryParse(Console.ReadLine(), out int number))
{
    Console.WriteLine($"Got {number}");
}
else
{
    Console.WriteLine("Not a number");
}
```

`TryParse` never crashes. It returns `true` or `false`, and puts the result in the `out` variable.

## `try`, `catch` and `finally`

For things you can't check in advance, like files or the network:

```csharp
try
{
    string text = File.ReadAllText("missing.txt");
    Console.WriteLine(text);
}
catch (FileNotFoundException)
{
    Console.WriteLine("That file doesn't exist");
}
catch (Exception ex)
{
    Console.WriteLine($"Something else went wrong: {ex.Message}");
}
finally
{
    Console.WriteLine("This always runs");
}
```

- Put the **most specific** `catch` first. `Exception` catches everything, so it goes last.
- Don't wrap everything in `try`. Use `TryParse` and `if` checks where you can.
- An empty `catch { }` hides bugs. Always at least print something.

## Throwing your own

```csharp
public void Withdraw(decimal amount)
{
    if (amount <= 0)
    {
        throw new ArgumentException("Amount must be positive");
    }

    if (amount > Balance)
    {
        throw new InsufficientFundsException(Balance, amount);
    }

    Balance -= amount;
}
```

`InsufficientFundsException.cs`:

```csharp
class InsufficientFundsException : Exception
{
    public InsufficientFundsException(decimal balance, decimal wanted)
        : base($"Wanted {wanted:F2} but only {balance:F2} available")
    {
    }
}
```

## Exercise

New project `Day17`, with `BankAccount.cs` copied from Day 9:

1. Write `int ReadInt(string prompt)` that keeps asking until the input is a valid number. Use `TryParse` and a loop.
2. Add `ReadInt(string prompt, int min, int max)` that also checks the range. (Put both in a `static class Input` in `Input.cs`, since top-level code can't overload.)
3. Make `Withdraw` throw `InsufficientFundsException`.
4. In `Program.cs`, catch it and print the message.

## Check yourself

1. Why is `TryParse` better than `try`/`catch` around `int.Parse`?
2. Why must `catch (Exception)` go last?
3. When does `finally` run?

---

# Day 18: Delegates, lambdas and events

**Goal:** store methods in variables and pass them around.

## `Func` and `Action`

- `Action<string>`: a method that takes a string and returns nothing.
- `Func<int, int>`: takes an int, returns an int. The **last** type is the return type.

```csharp
Func<int, int> doubleIt = x => x * 2;
Func<int, int, int> add = (a, b) => a + b;
Action<string> shout = text => Console.WriteLine(text.ToUpper());

Console.WriteLine(doubleIt(5)); // 10
Console.WriteLine(add(2, 3));   // 5
shout("hi");                    // HI
```

`x => x * 2` is a **lambda**: a short method with no name. Left of `=>` are the inputs, right is the result.

## Passing a method in

```csharp
void ApplyToAll(int[] numbers, Func<int, int> change)
{
    for (int i = 0; i < numbers.Length; i++)
    {
        numbers[i] = change(numbers[i]);
    }
}

int[] nums = { 1, 2, 3 };
ApplyToAll(nums, x => x * 10); // 10, 20, 30
```

This is exactly how LINQ works tomorrow.

## Events

An event lets an object announce "this happened" to anyone listening.

`Oven.cs`:

```csharp
class Oven
{
    public event Action<string>? Done;

    public void Bake(string food)
    {
        Console.WriteLine($"Baking {food}...");
        Done?.Invoke(food); // tell everyone who subscribed
    }
}
```

```csharp
var oven = new Oven();

oven.Done += food => Console.WriteLine($"Alarm: {food} is ready");
oven.Done += food => Console.WriteLine($"Text sent: come get the {food}");

oven.Bake("bread");
```

`+=` subscribes, `-=` unsubscribes. `?.Invoke` avoids a crash when nobody is listening.

## Exercise

New project `Day18`:

1. `Notifier.cs` with `event Action<string>? MessageSent` and a `Send(string message)` method.
2. `EmailLogger.cs` and `ScreenLogger.cs`, each with a method that handles a message differently.
3. Subscribe both in `Program.cs`, send 2 messages, unsubscribe one, send another.
4. Write a `Func<double, double>` for each of: square, half, negate. Put them in an array and apply each to 8.

## Check yourself

1. In `Func<int, string>`, which is the input and which is the return type?
2. What does `x => x + 1` mean in words?
3. Why `Done?.Invoke(...)` and not `Done(...)`?

---

# Day 19: LINQ basics

**Goal:** search, filter and sort collections in one line.

Add `using System.Linq;` if your editor complains, though .NET 10 includes it already.

`Product.cs`:

```csharp
record Product(string Name, string Category, decimal Price, int Stock);
```

```csharp
var products = new List<Product>
{
    new("Pen", "Office", 2.50m, 100),
    new("Laptop", "Tech", 1200m, 5),
    new("Mouse", "Tech", 25m, 0),
    new("Desk", "Furniture", 300m, 3),
};
```

The `m` on `2.50m` makes it a `decimal`.

## The main methods

```csharp
// Where: keep the ones that match
var cheap = products.Where(p => p.Price < 100);

// Select: change each item into something else
var names = products.Select(p => p.Name);

// OrderBy / OrderByDescending / ThenBy
var sorted = products.OrderBy(p => p.Category).ThenBy(p => p.Price);

// First / FirstOrDefault: one item
var laptop = products.First(p => p.Name == "Laptop");          // crashes if none
var tablet = products.FirstOrDefault(p => p.Name == "Tablet"); // null if none

// Any / All: true or false
bool anyOutOfStock = products.Any(p => p.Stock == 0);
bool allCheap = products.All(p => p.Price < 50);

// Count
int techCount = products.Count(p => p.Category == "Tech");

// Chaining, then ToList to make a real list
var result = products
    .Where(p => p.Stock > 0)
    .OrderByDescending(p => p.Price)
    .Select(p => $"{p.Name}: {p.Price:F2}")
    .ToList();
```

LINQ never changes the original list. It gives you a new result.

## Exercise

New project `Day19`, with `Product.cs` and 10 products in `Program.cs`:

1. Print all products under 50, sorted by price.
2. Ask for a search word and print products whose name contains it, ignoring capitals.
3. Print the names of products that are out of stock, or `All in stock`.
4. Print the most expensive product.
5. Menu to choose sort order: by name, by price up, by price down.

## Check yourself

1. What's the difference between `Where` and `Select`?
2. `First` vs. `FirstOrDefault`: when would each be the right choice?
3. Does `products.OrderBy(...)` change `products`?

---

# Day 20: Advanced LINQ

**Goal:** turn data into reports.

`Sale.cs`:

```csharp
record Sale(string Product, string Category, int Quantity, decimal UnitPrice)
{
    public decimal Total => Quantity * UnitPrice;
}
```

## Totals

```csharp
decimal revenue = sales.Sum(s => s.Total);
decimal average = sales.Average(s => s.Total);
decimal biggest = sales.Max(s => s.Total);
Sale best = sales.MaxBy(s => s.Total)!; // the whole item, not just the number
```

## `GroupBy`

Puts items into buckets by a key.

```csharp
var byCategory = sales.GroupBy(s => s.Category);

foreach (var group in byCategory)
{
    Console.WriteLine($"{group.Key}: {group.Sum(s => s.Total):F2} from {group.Count()} sales");
}
```

Each `group` has a `.Key` and is itself a list of the items in it.

## Making new shapes with `Select`

```csharp
var report = sales
    .GroupBy(s => s.Product)
    .Select(g => new { Product = g.Key, Units = g.Sum(s => s.Quantity) })
    .OrderByDescending(x => x.Units);
```

`new { ... }` is an **anonymous type**: a quick object with no class.

## `Join`

Combines two lists that share a key.

```csharp
record Customer(int Id, string Name);
record Order(int CustomerId, decimal Amount);

var joined = orders.Join(
    customers,
    o => o.CustomerId,
    c => c.Id,
    (o, c) => $"{c.Name} spent {o.Amount:F2}");
```

## Exercise: sales report

New project `Day20`. Make at least 12 sales across 3 categories, then print:

1. Total revenue.
2. Revenue per category, biggest first.
3. The best-selling product by units.
4. The average sale value.
5. Categories where every sale was over 20.

**Bonus:** add `Customer` and `CustomerId` on `Sale`, then use `Join` to print each customer's total spend.

## Check yourself

1. What is `group.Key`?
2. `Max` vs. `MaxBy`?
3. What's an anonymous type, and when is it handy?

---

# Day 21: Project: expense tracker

**One project for the day**, and it saves its data.

```bash
cd ~/30Days-with-csharp/progress && dotnet new console -o Day21-ExpenseTracker && cd Day21-ExpenseTracker
```

## Saving and loading JSON

```csharp
using System.Text.Json;

var list = new List<Expense> { new("Lunch", "Food", 12.5m, DateTime.Today) };

// Save
string json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
File.WriteAllText("expenses.json", json);

// Load
if (File.Exists("expenses.json"))
{
    string text = File.ReadAllText("expenses.json");
    list = JsonSerializer.Deserialize<List<Expense>>(text) ?? new List<Expense>();
}
```

`using` lines go at the top of the file.

## Files

| File | What's in it |
|---|---|
| `Expense.cs` | `record Expense(string Description, string Category, decimal Amount, DateTime Date)` |
| `ExpenseStore.cs` | Holds the list. `Add`, `Delete`, `GetAll`, `Save`, `Load` |
| `Report.cs` | A `static class` with LINQ methods: totals per category, this month's total, biggest expense |
| `Input.cs` | Your `ReadInt` / `ReadDecimal` methods from Day 17 |
| `Program.cs` | The menu loop only |

## Requirements

1. Menu: add, list, delete by number, report, quit.
2. Amounts must be positive. Use your `Input` helpers, so bad input never crashes.
3. Load from `expenses.json` on startup, and save after every change.
4. If the file is broken, catch `JsonException`, say so, and start empty.
5. The report shows totals per category and the overall total.
6. Close the program, open it again, and check the data is still there.

## Bonus

- Filter the list by category or by month.
- Export a CSV file with `File.WriteAllLines`.

**Week 3 done.**
