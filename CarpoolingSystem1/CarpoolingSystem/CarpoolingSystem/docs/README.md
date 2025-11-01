# How to Add Your Task Answers into the Project

There are two ways to add answers:

## A) Markdown (recommended for writing)
- Open **`docs/TasksAnswers.md`** and fill each *Task* section.
- Or edit the per-task files under **`docs/tasks/TaskN.md`** (1..10).

This is perfect for submitting written answers or sharing the repo with your instructor.

## B) In-App Page (to view in the running website)
- Edit **`Pages/Tasks/Answers.cshtml`** and paste your answers under each section.
- Run the web app and visit **`/Tasks/Answers`** to view them inside the site.

> Tip: Keep Markdown as your source of truth. When you finalize answers, copy them into the Razor page so your app shows them too.

## Where the files live
- Markdown master file: `docs/TasksAnswers.md`
- Individual task files: `docs/tasks/Task1.md`, `docs/tasks/Task2.md`, ... `Task10.md`
- Razor page: `Pages/Tasks/Answers.cshtml` (+ code-behind `Answers.cshtml.cs`).

## How to run (from the project root containing `.sln`)
```bash
dotnet restore
dotnet build
dotnet run --project CarpoolingSystem/CarpoolingSystem
```
Then open `http://localhost:5000/Tasks/Answers` (or the HTTPS port shown in console).

---

Generated on 2025-10-31.
