# 30 Days with C#

A 30-day C# course, built to work with no AI help. Plan on 1–2 hours a day.

**Progress:** Days 1–10 done. **Next up: Day 11.**

**Every day is its own project.** Make a new folder each day with `dotnet new console -o DayXX`. Only the big projects (Day 7, Day 14, Day 21 and Days 28–30) are bigger, and the capstone runs across three days.

## Where to go

| File | What it's for |
|---|---|
| [SETUP.md](SETUP.md) | Install .NET on Windows, macOS or Linux |
| [PORTABLE.md](PORTABLE.md) | Run C# on a Windows laptop where you can't install anything |
| [REVISION.md](REVISION.md) | Quiz on Days 1–3, with answers |
| [WEEK1.md](WEEK1.md) | Full lessons for Days 4–7 |
| [WEEK2.md](WEEK2.md) | Days 8–14: classes, inheritance, interfaces, library project |
| [WEEK3.md](WEEK3.md) | Days 15–21: collections, generics, exceptions, LINQ, expense tracker |
| [WEEK4.md](WEEK4.md) | Days 22–30: async, APIs, tests, databases, web, capstone |
| [ROADMAP.md](ROADMAP.md) | All 30 days on one page |
| [ERRORS.md](ERRORS.md) | What common compiler errors mean and how to fix them |
| [my-code/](my-code/) | The code you've written so far |

## Getting stuck without AI

Work through these in order:

1. **Read the error.** Note the file, the line and column, and the error code.
2. **Look it up** in [ERRORS.md](ERRORS.md).
3. **Check the line above too.** A missing `;` or `}` is often reported one line late.
4. **Use `Console.WriteLine`** to print your variables and see what they really hold.
5. **Search the error code**, for example `C# CS0165`. Good sources are [Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/csharp/) and Stack Overflow.
6. **Still stuck after 20 minutes?** Write down the problem, move on, and bring it back later.

## If the computer has no .NET

See [SETUP.md](SETUP.md) to install it. If you can't install anything on a Windows laptop, use the portable version in [PORTABLE.md](PORTABLE.md). You can also run your code in a browser with [ONLINE.md](ONLINE.md).

If you can't get online either, write the code on paper and trace it by hand. It's great practice.

## Starting each day

```bash
dotnet new console -o Day04
cd Day04
dotnet run
```

These commands work in Windows PowerShell, macOS and Linux.

Only one file in a project can have top-level code. From Day 8 on, put each class in its own file named after it, and keep `Program.cs` for the code that uses them. Don't add a `namespace` line to `Program.cs`.

## The daily routine

1. **Learn (20–30 min):** read the lesson and run the examples.
2. **Build (45–60 min):** do the exercise without copying.
3. **Test:** run every test value, especially the boundaries.
4. **Break it (10 min):** change something, read the error, and fix it.
5. **Answer the check-yourself questions** from memory.

## Saving your work

Make each day's project inside `progress/` (for example `progress/Day12`), then run this from the repo folder:

```bash
git add .
git commit -m "Finish Day 4"
git push
```

To get this repo on another computer:

```bash
git clone https://github.com/dsksnkz/30Days-with-csharp
```

## The plan

| Week | Topic | Project |
|---|---|---|
| 1 | Fundamentals | Console quiz game |
| 2 | Object-oriented programming | Library management system |
| 3 | Collections, generics, LINQ, files | Expense tracker that saves its data |
| 4 | Async, APIs, testing, databases, web | To-do REST API |
| Days 28–30 | Putting it all together | Task manager API on GitHub |
