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

## Deep Dive: How To Use This Diagnostic

This diagnostic is not asking whether you are already good at AI. It is asking whether the surrounding engineering skills are strong enough that AI concepts will not be buried under tooling friction.

### Reading Your Scores

A score of 0 or 1 is not a failure. It is a signal that a module may need slower repetition, smaller examples, or external practice before the assignment feels natural.

A score of 2 means you can probably move through the course with the provided examples. You may still need to pause during labs, but you should not be completely blocked.

A score of 3 means you can use the topic independently. That is the level you are trying to reach for the AI-specific ideas by the end of the course.

### Why .NET Basics Matter

AI engineering still ships as software. If a model feature cannot be tested, configured, logged, deployed, or called through a stable API, it will be fragile even if the model itself is impressive.

For example, a classifier that predicts ticket urgency still needs DTOs, validation, error handling, tests, and a service boundary. Your C# background is an advantage because many AI failures are ordinary software failures wearing AI clothing.

### Why Data and Testing Matter

Most beginner AI projects fail before the model is the problem. The data is malformed, the label leaks future information, the split is dishonest, or the test only proves the happy path.

When this course asks you to parse files, store invalid rows, write deterministic tests, and document dataset contracts, it is training the habits that make later AI work credible.

### Why Probability and Vectors Matter

You do not need advanced math to start, but you do need the language of uncertainty. False positives, false negatives, precision, recall, and thresholds are how model behavior becomes product behavior.

Vectors matter later because embeddings turn text into numbers that can be searched. At the start, it is enough to know that vectors are not magic meaning. They are numeric representations that make similarity search possible and sometimes wrong.

### How This Can Break

If you skip weak prerequisites entirely, the course can become confusing for the wrong reason. You might think "ML.NET is hard" when the real blocker is CSV parsing, or think "RAG is vague" when the real blocker is not understanding IDs, metadata, and joins.

Use the diagnostic as a routing tool. Weak areas do not stop you. They tell you where to slow down and build one smaller example before continuing.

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
