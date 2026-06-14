# Module 00: Prerequisite Diagnostic

## Goal

Check whether you are ready to start the AI Engineering Course, and identify weak spots to review while moving through the modules.

This is not a gatekeeping exam. It is a map of what will make the course smoother.

## Expected Starting Profile

The course assumes you have a C# background and can build ordinary .NET applications. It does not assume you are already an AI engineer.

You should be comfortable with:

- C# classes, records, interfaces, collections, LINQ, and async basics
- `dotnet` CLI commands
- Git basics
- JSON, CSV, and HTTP request/response concepts
- Basic SQL concepts such as tables, primary keys, indexes, and joins
- Unit testing with xUnit or a similar framework
- Reading documentation and small code examples independently

## Diagnostic Checklist

Score each item from 0 to 3.

| Score | Meaning |
|---|---|
| 0 | I do not know this yet |
| 1 | I recognize the term |
| 2 | I can follow a guided example |
| 3 | I can use it independently |

| Area | Check |
|---|---|
| C# | I can define DTOs, services, interfaces, and options classes |
| C# async | I can use `Task`, `CancellationToken`, and async methods |
| .NET CLI | I can create, build, test, and run a solution |
| ASP.NET Core | I understand endpoints, request DTOs, response DTOs, and middleware at a basic level |
| Worker Services | I understand why background jobs differ from request/response APIs |
| Testing | I can write a unit test for deterministic business logic |
| Data | I can parse JSON/CSV and explain malformed input handling |
| SQL | I understand primary keys, unique constraints, and simple queries |
| Probability | I understand percentages, averages, and false positive/false negative language |
| Statistics | I can explain train/test split at a basic level |
| Vectors | I know that embeddings are numeric vectors and cosine similarity measures direction-like similarity |
| Security | I know what secrets, PII, authorization, and audit logs mean |
| Git | I can commit changes and inspect diffs |

## Review Targets

If several C#/.NET items are below 2, slow down in Module 2 and build smaller examples before moving forward.

If data, SQL, or testing items are below 2, spend extra time on Modules 3, 7, and 8.

If probability/statistics items are below 2, expect Modules 4, 5, 6, 9, and 12 to need repetition.

If vectors or security items are below 2, that is normal at the start. Revisit this diagnostic before Modules 14, 16, 17, and 19.

## Mini Tasks

Complete these before Module 3 if possible:

1. Create a C# record for a support ticket.
2. Parse a tiny JSON file into typed records.
3. Write one xUnit test for invalid input.
4. Create a SQLite table with a primary key.
5. Explain why an API key should not be committed to source control.
6. Explain true positive, false positive, true negative, and false negative using any example.

## Pass Guidance

You are ready to start Module 1 if you can score 2 or higher on most C#/.NET basics and are willing to review the rest as they appear.

You are ready to start implementation-heavy modules if you can create, test, and run a small .NET solution without fighting the tooling for hours.
