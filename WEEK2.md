# Week 2: Object-oriented programming (Days 8–14)

## How every day works now

**Each day is its own project.** Don't keep adding to one big file.

```bash
cd ~/30Days-with-csharp/progress && dotnet new console -o Day08 && cd Day08
```

- **One class per file**, named after the class: `BankAccount` lives in `BankAccount.cs`.
- **`Program.cs` only has the top-level code** that uses the classes. No classes in it.
- **No `namespace` line** at the top of `Program.cs`. It breaks top-level code.
- **To reuse an old class**, copy its file into the new project. Don't link projects together yet.
- **Big projects** (Day 14, Day 21 and the capstone) get one project that you keep working in.

To make a new class file from the terminal:

```bash
touch BankAccount.cs
```

All `.cs` files in the folder are part of the project, so there's nothing to import.

---

# Day 8: Classes and objects

**Goal:** make your own types.

A **class** is a blueprint. An **object** is one thing built from it. You can build as many objects as you like, and each has its own data.

## A first class

`BankAccount.cs`:

```csharp
class BankAccount
{
    // Fields: the data each object holds
    private string owner;
    private decimal balance;

    // Constructor: runs once, when the object is made with `new`
    public BankAccount(string owner, decimal startingBalance)
    {
        this.owner = owner;
        balance = startingBalance;
    }

    // Methods: what the object can do
    public void Deposit(decimal amount)
    {
        balance += amount;
    }

    public decimal GetBalance()
    {
        return balance;
    }

    public string GetOwner()
    {
        return owner;
    }
}
```

`Program.cs`:

```csharp
BankAccount a = new BankAccount("Alex", 100);
BankAccount b = new BankAccount("Sam", 50);

a.Deposit(25);

Console.WriteLine($"{a.GetOwner()}: {a.GetBalance():F2}"); // Alex: 125.00
Console.WriteLine($"{b.GetOwner()}: {b.GetBalance():F2}"); // Sam: 50.00
```

## The key words

- **`new`** creates an object and runs the constructor.
- **Constructor:** a method with the same name as the class and no return type.
- **`this.owner`** means "this object's field", which is needed when the parameter has the same name.
- **`private`** can only be used inside the class. **`public`** can be used from anywhere.
- **`.`** reaches into an object: `a.Deposit(25)`.

## Exercise

1. Add `Withdraw(decimal amount)`.
2. Make two accounts, deposit into one and withdraw from the other, then print both. They must keep separate balances.
3. Add a `PrintSummary()` method that prints the owner and balance in one line.

**Bonus:** add a `Transfer(BankAccount to, decimal amount)` method that moves money from this account into another.

## Check yourself

1. What's the difference between a class and an object?
2. When does the constructor run?
3. Why can't `Program.cs` write `a.balance = 1000000;`?

---

# Day 9: Properties and encapsulation

**Goal:** protect your data so the object can never be in a broken state.

**Encapsulation** means only the class can change its own data, and only by its own rules.

## Properties

A property looks like a field from outside but works like a pair of methods.

```csharp
class BankAccount
{
    public string Owner { get; }                 // read-only after the constructor
    public decimal Balance { get; private set; } // anyone can read, only the class can change

    public BankAccount(string owner, decimal startingBalance)
    {
        Owner = owner;
        Balance = startingBalance;
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0 || amount > Balance)
        {
            return false;
        }

        Balance -= amount;
        return true;
    }
}
```

```csharp
var acc = new BankAccount("Alex", 100);
Console.WriteLine(acc.Balance);   // works
// acc.Balance = 5;               // error CS0272: the set accessor is private
```

## A property with a check

```csharp
private int age;

public int Age
{
    get { return age; }
    set
    {
        if (value < 0)
        {
            Console.WriteLine("Age can't be negative");
            return;
        }
        age = value;
    }
}
```

`value` is the number someone tried to assign.

## Naming

- Properties and methods: `PascalCase` (`Balance`, `Deposit`).
- Private fields and local variables: `camelCase` (`balance`, `amount`).

## Exercise

Copy `BankAccount.cs` from Day 8 into a new `Day09` project, then:

1. Turn the fields into properties: `Owner { get; }` and `Balance { get; private set; }`.
2. Reject a deposit of 0 or less.
3. Reject a withdrawal bigger than the balance.
4. Make `Deposit` and `Withdraw` return `bool` so `Program.cs` can print whether it worked.

Try: depositing 0, depositing -5, withdrawing exactly the full balance (allowed), and withdrawing 1 more than the balance.

## Check yourself

1. What does `{ get; private set; }` allow, and what does it block?
2. Why return `bool` from `Withdraw` instead of `void`?
3. What is `value` inside a `set`?

---

# Day 10: Inheritance

**Goal:** share code between classes that are kinds of the same thing.

`Manager : Employee` means "a manager **is an** employee". It gets everything `Employee` has, and can change parts of it.

`Employee.cs`:

```csharp
class Employee
{
    public string Name { get; }
    public decimal BaseSalary { get; }

    public Employee(string name, decimal baseSalary)
    {
        Name = name;
        BaseSalary = baseSalary;
    }

    // virtual: child classes are allowed to replace this
    public virtual decimal CalculatePay()
    {
        return BaseSalary;
    }
}
```

`Manager.cs`:

```csharp
class Manager : Employee
{
    public decimal Bonus { get; }

    // base(...) passes values up to the Employee constructor
    public Manager(string name, decimal baseSalary, decimal bonus) : base(name, baseSalary)
    {
        Bonus = bonus;
    }

    public override decimal CalculatePay()
    {
        return base.CalculatePay() + Bonus;
    }
}
```

`Program.cs`:

```csharp
Employee[] staff =
{
    new Employee("Alex", 3000),
    new Manager("Sam", 4000, 1000),
};

foreach (Employee e in staff)
{
    Console.WriteLine($"{e.Name}: {e.CalculatePay():F2}");
}
```

Output: `Alex: 3000.00` and `Sam: 5000.00`. The loop only knows they're `Employee`s, but each one runs its own `CalculatePay`.

## The key words

- **`:`** after the class name: inherits from.
- **`virtual`:** this method may be replaced.
- **`override`:** this replaces it. Without `virtual` in the parent, you get error CS0506.
- **`base(...)`:** calls the parent's constructor.
- **`base.Method()`:** calls the parent's version.
- A class can inherit from **only one** class.

## Exercise

In a new `Day10` project:

1. `Employee.cs` as above.
2. `Manager.cs`: pay is base salary plus bonus.
3. `Intern.cs`: pay is half the base salary.
4. In `Program.cs`, put one of each in an array and print everyone's pay.

**Bonus:** add a `virtual string Describe()` and override it so each prints its role.

## Check yourself

1. What does `virtual` do, and what happens without it?
2. What does `base(name, baseSalary)` do?
3. How many classes can one class inherit from?

---

# Day 11: Interfaces and polymorphism

**Goal:** write code that works with anything that can do a job, whatever class it is.

An **interface** is a promise: "any class that signs this has these methods." It has no code and no data of its own.

`IPayment.cs`:

```csharp
interface IPayment
{
    void Pay(decimal amount);
}
```

`CardPayment.cs`:

```csharp
class CardPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"You paid {amount:F2} by card");
    }
}
```

`CashPayment.cs`:

```csharp
class CashPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"You paid {amount:F2} in cash");
    }
}
```

`Program.cs`:

```csharp
IPayment[] payments = { new CardPayment(), new CashPayment() };

foreach (IPayment payment in payments)
{
    payment.Pay(10);
}
```

Output: `You paid 10.00 by card`, then `You paid 10.00 in cash`.

**Polymorphism** is that loop: the same call, `payment.Pay(10)`, does different things depending on the real object.

## Interface vs. inheritance

| | Class inheritance | Interface |
|---|---|---|
| Meaning | "is a kind of" | "can do" |
| How many | One parent only | As many as you want |
| Contains code | Yes | No (just the method list) |
| Example | `Manager : Employee` | `CardPayment : IPayment, IRefundable` |

Interface names start with `I` by convention.

## Steps

1. Make the project and the four files above.
2. Run it and check the two lines.
3. Comment out `Pay` in `CashPayment` and run. Read the error (CS0535: doesn't implement interface member). Put it back.
4. **Bonus:** add `CryptoPayment.cs`. Add it to the array. Notice you didn't touch the loop at all.

## Check yourself

1. What does an interface contain, and what doesn't it contain?
2. How many interfaces can one class sign?
3. Why can the loop call `Pay` without knowing which class it has?

---

# Day 12: Abstract classes, `static` and enums

**Goal:** three tools that finish off the class toolbox.

## Abstract classes

Halfway between a class and an interface. It can have code, but you can't `new` it, and it can force children to write certain methods.

`Shape.cs`:

```csharp
abstract class Shape
{
    public static int Count { get; private set; }

    protected Shape()
    {
        Count++;
    }

    public abstract double Area(); // no body: every child must write it

    public void Print()
    {
        Console.WriteLine($"{GetType().Name}: {Area():F2}");
    }
}
```

`Circle.cs`:

```csharp
class Circle : Shape
{
    public double Radius { get; }

    public Circle(double radius)
    {
        Radius = radius;
    }

    public override double Area()
    {
        return Math.PI * Radius * Radius;
    }
}
```

- `new Shape()` gives error CS0144.
- **`protected`** means only this class and its children can use it.

## `static`

A `static` member belongs to the **class**, not to each object. There's only one copy.

```csharp
new Circle(1);
new Circle(2);
Console.WriteLine(Shape.Count); // 2: called on the class name, not an object
```

You've used static all along: `Console.WriteLine`, `Math.PI` and `int.Parse` are all static.

## Enums

A fixed set of named options. Safer than strings, because typos don't compile.

`Size.cs`:

```csharp
enum Size
{
    Small,
    Medium,
    Large
}
```

```csharp
Size s = Size.Medium;

string label = s switch
{
    Size.Small => "S",
    Size.Medium => "M",
    Size.Large => "L",
    _ => "?"
};
```

## Exercise

New project `Day12`:

1. `Shape.cs` (abstract), `Circle.cs`, `Rectangle.cs` (width × height).
2. Put several shapes in a `Shape[]` and call `Print()` on each.
3. Print `Shape.Count` at the end.
4. Add an enum `Color` with 3 colors, a `Color` property on `Shape`, and print it too.

**Bonus:** add `Triangle.cs` (base × height ÷ 2).

## Check yourself

1. Abstract class vs. interface: name one thing each can do that the other can't.
2. Why is `Count` written `Shape.Count` and not `circle.Count`?
3. Why use an enum instead of a string like `"medium"`?

---

# Day 13: Structs, records and nullable types

**Goal:** understand how values are copied, and handle `null` properly.

## Value types vs. reference types

```csharp
int a = 5;
int b = a;
b = 10;
Console.WriteLine(a); // 5: ints are copied

int[] x = { 1, 2, 3 };
int[] y = x;
y[0] = 99;
Console.WriteLine(x[0]); // 99: both names point at the same array
```

- **Value types** (`int`, `double`, `bool`, `char`, `decimal`, `struct`) are copied.
- **Reference types** (`class`, arrays, `string`) are shared. Strings act like values because they can't be changed.

A `struct` is a small value type:

```csharp
struct Point
{
    public int X;
    public int Y;
}
```

## Records

A record is a class made for holding data. One line gives you properties, a constructor, printing and comparing by value.

```csharp
record Book(string Title, string Author);
```

```csharp
var a = new Book("Dune", "Herbert");
var b = new Book("Dune", "Herbert");

Console.WriteLine(a);       // Book { Title = Dune, Author = Herbert }
Console.WriteLine(a == b);  // True: same values

var c = a with { Title = "Dune Messiah" }; // a copy with one change
```

With a normal class, `a == b` would be `False`, because they're two different objects.

## Nullable types

`null` means "no value". `string?` says "this may be null". This is warning CS8602.

```csharp
string? input = Console.ReadLine();

// ?? : use the right side if the left is null
string name = input ?? "nobody";

// ?. : only call it if it's not null, otherwise give null
int? length = input?.Length;

// a normal check
if (input != null)
{
    Console.WriteLine(input.ToUpper());
}
```

`int?` is an int that can also be `null`. The `!` you used on `ReadLine()!` means "trust me, it's not null", which silences the warning but crashes if you're wrong.

## Exercise

New project `Day13`:

1. Make `record Book(string Title, string Author)` in `Book.cs`.
2. Make two equal books and print `==`. Then make a `class BookClass` with the same data and compare two of those.
3. Copy one book with `with` and change the author.
4. Ask for a name with `ReadLine()` and use `??` to fall back to `"Guest"`. Press Ctrl+D (Ctrl+Z on Windows) to send null and test it.

## Check yourself

1. After `int[] y = x; y[0] = 99;`, why does `x[0]` change?
2. Why does `==` give `True` for two records but `False` for two classes?
3. What do `??` and `?.` each do?

---

# Day 14: Project: library management system

**One project for the whole day.** Name it `LibrarySystem`.

```bash
cd ~/30Days-with-csharp/progress && dotnet new console -o Day14-LibrarySystem && cd Day14-LibrarySystem
```

## Files

| File | What's in it |
|---|---|
| `Book.cs` | `Title`, `Author`, `Id`, and `IsBorrowed { get; private set; }`, with `Borrow()` and `Return()` methods that return `bool` |
| `Member.cs` | `Name`, `Id`, and an array (or list) of the books they hold |
| `Library.cs` | Holds all books and members. `AddBook`, `AddMember`, `BorrowBook`, `ReturnBook`, `ListBooks` |
| `Program.cs` | The menu loop only |

You may use `List<Book>` here (`using` is not needed): `var books = new List<Book>(); books.Add(b);`. It's covered fully on Day 15.

## Requirements

1. A menu in a loop: `1) Add book  2) List books  3) Borrow  4) Return  5) Add member  0) Quit`.
2. A book that's already borrowed can't be borrowed again, and says so.
3. A book that isn't borrowed can't be returned.
4. Listing shows each book and whether it's available.
5. Invalid menu choices print a message instead of crashing.
6. Only `Library` changes the books. `Program.cs` never touches a book's data directly.

## Hints

- Start with `Book.cs` and test it from `Program.cs` before writing the menu.
- Find a book by looping and comparing `Id`.
- Use a `switch` on the menu choice.

## Bonus

- A member can hold at most 3 books.
- Search books by part of the title with `Contains`, ignoring capitals.

**Week 2 done.**
