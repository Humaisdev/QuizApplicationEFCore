# Quiz Application — .NET & EF Core

A **console-based Quiz Management System** built with **C# (.NET)** and **Entity Framework Core**, demonstrating real-world ORM usage with code-first migrations, relational data modelling, and LINQ queries across core quiz entities such as quizzes, questions, options, categories, and results.

---

## Features

- **Quiz Management** — Create, read, update, and delete quizzes
- **Question Bank** — Add multiple-choice questions linked to quizzes
- **Options / Choices** — Define answer options per question with correct answer flagging
- **Category System** — Organise quizzes and questions by topic/category
- **Score & Result Tracking** — Record quiz attempt results and scores per session
- **EF Core Code-First** — Full database schema managed via C# models and migrations
- **LINQ Queries** — Strongly-typed data retrieval with eager loading (`.Include()`)

---

## Tech Stack

| Layer | Technology |
|---|---|
| Language | C# (.NET 9) |
| ORM | Entity Framework Core |
| Database | SQL Server / SQL Server LocalDB |
| IDE | Visual Studio 2022 (`.slnx` format) |
| Architecture | Console Application (Single Project) |

---

## Project Structure

```
QuizApplicationEFCore/
│
├── Models/                        # Entity classes
│   ├── Quiz.cs
│   ├── Question.cs
│   ├── Option.cs
│   ├── Category.cs
│   └── Result.cs
│
├── Data/                          # EF Core DbContext
│   └── QuizDbContext.cs
│
├── Migrations/                    # Auto-generated EF Core migrations
│
├── Program.cs                     # Application entry point & menu logic
│
└── QuizApplicationEFCore.csproj
```

---

## Getting Started

### Prerequisites

- [.NET SDK 9.0+](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB / Express / Full)
- Visual Studio 2022 **or** VS Code with C# Dev Kit

### 1. Clone the Repository

```bash
git clone https://github.com/Humaisdev/QuizApplicationEFCore.git
cd QuizApplicationEFCore
```

### 2. Configure the Connection String

Open `Program.cs` or `appsettings.json` and update your connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=QuizAppDB;Trusted_Connection=True;"
}
```

### 3. Apply Migrations & Create Database

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 4. Run the Application

```bash
dotnet run --project QuizApplicationEFCore
```

---

## Database Schema (Overview)

```
Category
 └── CategoryId, Name

Quiz
 └── QuizId, Title, Description, CategoryId (FK), CreatedAt

Question
 └── QuestionId, QuizId (FK), Text, CorrectOptionId

Option
 └── OptionId, QuestionId (FK), Text

Result
 └── ResultId, QuizId (FK), Score, TakenAt
```

**Relationships:**
- A `Category` has many `Quizzes`
- A `Quiz` has many `Questions`
- A `Question` has many `Options` (one marked as correct)
- A `Quiz` has many `Results` (one per attempt/session)

---

## EF Core Commands Reference

```bash
# Add a new migration after model changes
dotnet ef migrations add <MigrationName>

# Apply pending migrations to the database
dotnet ef database update

# Remove the last unapplied migration
dotnet ef migrations remove

# Drop and recreate the database
dotnet ef database drop
dotnet ef database update
```

---

## Sample Code

```csharp
// Get all quizzes with their questions and options
var quizzes = context.Quizzes
    .Include(q => q.Questions)
        .ThenInclude(q => q.Options)
    .ToList();

// Add a new quiz
context.Quizzes.Add(new Quiz
{
    Title = "C# Basics",
    Description = "Test your C# knowledge",
    CategoryId = 1,
    CreatedAt = DateTime.Now
});
context.SaveChanges();

// Get all quizzes in a category
var csQuizzes = context.Quizzes
    .Where(q => q.CategoryId == 2)
    .Include(q => q.Questions)
    .ToList();

// Save a quiz result
context.Results.Add(new Result
{
    QuizId = 1,
    Score = 8,
    TakenAt = DateTime.Now
});
context.SaveChanges();
```

---

## Roadmap

- [x] Quiz & Question CRUD operations
- [x] Options / answer choices management
- [x] Category management
- [x] EF Core code-first migrations
- [x] Score/result tracking
- [ ] ASP.NET Core Web API layer
- [ ] Timer-based quiz sessions
- [ ] User authentication & leaderboard
- [ ] Unit tests (xUnit)

---

## Contributing

Pull requests are welcome! For major changes, please open an issue first to discuss what you would like to change.

1. Fork the repository
2. Create your feature branch: `git checkout -b feature/YourFeature`
3. Commit your changes: `git commit -m 'Add YourFeature'`
4. Push to the branch: `git push origin feature/YourFeature`
5. Open a Pull Request

---

## 👤 Author

**Humais**
GitHub: [@Humaisdev](https://github.com/Humaisdev)
