# Module 02: .NET AI Engineering Setup

## Goal

Create the .NET foundation we will reuse throughout the course: solution structure, dependency injection, logging, configuration, testing, and a first AI-client boundary.

By the end of this module, you should be able to explain where different AI engineering code belongs in a .NET system:

- Data parsing and dataset code
- Feature engineering code
- Model or LLM client code
- API code
- Worker/background job code
- Tests
- Configuration
- Logging and telemetry

This module is not about training a model yet. It is about building the engineering skeleton that future modules will stand on.

## Why This Module Matters

A weak beginner AI project usually looks like this:

```text
one giant Program.cs
-> reads data
-> calls a model
-> prints output
-> no tests
-> no configuration boundary
-> no logging
-> hard to reuse
```

An industry-ready AI project moves toward this shape:

```text
clear project boundaries
-> typed services
-> dependency injection
-> configuration
-> logs and telemetry
-> testable business logic
-> reproducible runs
-> safe AI client boundaries
```

The model is only one part of an AI system. The engineering around the model is what makes it reliable.

## Module Plan

We will build a small .NET learning solution called `AiCourse`.

Minimum target structure:

```text
AiCourse/
  AiCourse.sln
  src/
    AiCourse.Core/
    AiCourse.Console/
  tests/
    AiCourse.Tests/
```

Optional later structure:

```text
AiCourse/
  src/
    AiCourse.Api/
    AiCourse.Worker/
    AiCourse.Infrastructure/
    AiCourse.AppHost/
```

For Module 2, the required build is small on purpose. The point is to understand the skeleton before adding ML, RAG, agents, or Aspire orchestration.

## Lesson 1: The AI Engineering Project Boundary

A good .NET AI system separates responsibilities.

| Responsibility | Where It Usually Belongs | Example |
|---|---|---|
| Domain concepts | Core library | `PredictionRequest`, `PredictionResult` |
| Data parsing | Core or Infrastructure | Parse logs into records |
| Feature engineering | Core library | Convert records into model inputs |
| Model training | Console app, Worker, or Training project | Train an ML.NET model |
| Model serving | API project | Prediction endpoint |
| LLM calls | Infrastructure or AI client service | `IChatClient` wrapper |
| Background ingestion | Worker Service | Parse files on schedule |
| Orchestration | Aspire AppHost | API + worker + database + vector store |
| Tests | Test project | Validate parser, features, and service behavior |

For this module, keep the rule simple:

```text
Core contains logic.
Console runs logic.
Tests verify logic.
```

If logic cannot be tested without running the whole app, it probably belongs somewhere else.

## Lesson 2: Console App vs API vs Worker Service

Different .NET project types serve different jobs.

### Console App

Best for:

- Learning exercises
- One-shot experiments
- Running a dataset builder manually
- Trying a model locally

Example:

```text
dotnet run --project src/AiCourse.Console
```

### ASP.NET Core API

Best for:

- Serving predictions
- Receiving structured requests
- Returning typed JSON
- App integration

Example future endpoint:

```text
POST /predict
{
  "features": { ... }
}
```

### Worker Service

Best for:

- Background ingestion
- Scheduled parsing
- Periodic model evaluation
- Monitoring jobs

Example future job:

```text
Every 5 minutes, parse new logs and store normalized records.
```

### Class Library

Best for:

- Shared models
- Business logic
- Data transformations
- Feature engineering
- Interfaces

### Test Project

Best for:

- Proving parsers work
- Proving features do not leak future data
- Proving API services handle bad input
- Proving safety gates block unsafe actions

## Lesson 3: Dependency Injection

Dependency injection, or DI, is how .NET apps assemble services without hard-coding everything together.

Bad pattern:

```csharp
var parser = new LogParser();
var service = new DatasetService(parser);
service.Run();
```

This can be fine for tiny demos, but it becomes hard to swap dependencies, test behavior, or configure real services.

Better pattern:

```csharp
services.AddSingleton<ILogParser, LogParser>();
services.AddSingleton<IDatasetService, DatasetService>();
```

Then the app asks for `IDatasetService`, and .NET creates it with the correct dependencies.

Why AI engineers care:

- Swap fake AI clients in tests
- Swap local model clients vs hosted model clients
- Add logging consistently
- Add configuration without rewriting constructors
- Keep LLM calls behind safe interfaces

## Lesson 4: Configuration

Configuration is how an app changes behavior without editing source code.

Examples:

```json
{
  "AiCourse": {
    "InputPath": "data/input",
    "OutputPath": "data/output",
    "MaxRows": 1000,
    "EnableAiCalls": false
  }
}
```

Good configuration values:

- Input and output paths
- Model file path
- API endpoint URL
- Batch size
- Feature flags
- Safety thresholds
- Logging levels

Bad configuration values:

- Secrets committed to source control
- Hard-coded API keys
- Values that change model behavior without being logged

For this course, prefer options classes:

```csharp
public sealed class AiCourseOptions
{
    public string InputPath { get; init; } = "data/input";
    public string OutputPath { get; init; } = "data/output";
    public int MaxRows { get; init; } = 1000;
    public bool EnableAiCalls { get; init; }
}
```

## Lesson 5: Logging and Telemetry

AI systems need logs because failures are often subtle.

You need to know:

- What input was processed?
- Which model version was used?
- Which feature set was used?
- How long did the request take?
- Did parsing fail?
- Did the model return low confidence?
- Did a safety gate block an action?

Use structured logs where possible:

```csharp
logger.LogInformation(
    "Parsed {RecordCount} records from {InputPath}",
    records.Count,
    options.InputPath);
```

This is better than:

```csharp
logger.LogInformation("Done parsing records");
```

The first log is searchable and measurable. The second is vague.

## Lesson 6: Testing AI/Data Code

Testing AI systems is not only about checking exact predictions.

In early modules, we test deterministic code:

- Parsers
- Feature builders
- Validators
- Safety gates
- DTO mapping
- Configuration behavior

Examples of good tests:

```text
Parser ignores blank lines.
Parser records malformed rows as errors.
Feature builder does not use future records.
Safety gate blocks live action when confidence is missing.
Service returns warnings for invalid input.
```

Bad test mindset:

```text
The model predicted exactly 0.724, so the system works.
```

Better test mindset:

```text
The system validates input, produces a typed result, logs model version, and handles failure safely.
```

## Lesson 7: Microsoft.Extensions.AI

`Microsoft.Extensions.AI` provides common .NET abstractions for AI services.

You do not need to master it in Module 2. You only need the concept:

```text
Instead of tying the whole app directly to one vendor or SDK,
use typed abstractions so AI clients can be configured, swapped, logged, cached, and tested.
```

Important concepts:

| Concept | Meaning |
|---|---|
| `IChatClient` | Abstraction for chat/completion models |
| `IEmbeddingGenerator` | Abstraction for embedding generation |
| DI integration | Register AI clients like other .NET services |
| Middleware-style wrappers | Add logging, caching, telemetry, or safety behavior |
| Test doubles | Replace real model calls with fake clients during tests |

Related .NET AI libraries will appear later:

| Library | Why It Matters Later |
|---|---|
| `Microsoft.Extensions.AI.Evaluation` | Helps measure LLM, RAG, and agent output quality instead of trusting demos by feel |
| `Microsoft.Extensions.VectorData` | Gives .NET apps a cleaner boundary for vector storage and retrieval |
| `Microsoft.Extensions.DataIngestion` | Helps structure content ingestion, chunking, enrichment, and reprocessing in larger AI apps |

Do not try to master all of these in Module 2. The habit to learn now is simpler: AI clients, retrieval stores, evaluators, and data ingestion code should all sit behind testable boundaries.

Module 2 assignment does not require a real paid AI call. In fact, we should start with a fake AI client so the app is testable and free to run.

Example fake boundary:

```csharp
public interface IAiSummaryClient
{
    Task<string> SummarizeAsync(string input, CancellationToken cancellationToken = default);
}
```

Later, this can wrap `IChatClient`. For now, it teaches the boundary.

## Lesson 8: .NET Aspire Awareness

.NET Aspire helps orchestrate distributed apps.

You do not need to build the full Aspire app in Module 2. You need to know why it matters.

Future AI systems may include:

```text
API service
+ Worker service
+ database
+ vector database
+ cache
+ telemetry dashboard
```

Aspire helps run and observe those pieces together.

Important ideas:

| Aspire Concept | Meaning |
|---|---|
| AppHost | Project that describes the distributed app |
| Service defaults | Shared logging, telemetry, health checks, resilience |
| Dashboard | Local view of logs, traces, metrics, and resources |
| Container resources | Run dependencies like databases or vector stores locally |

For Module 2, just identify where Aspire would fit later:

```text
AiCourse.AppHost will eventually orchestrate Api, Worker, database, and vector store.
```

## Lesson 9: Reproducible Local Runs

An AI engineering project should be runnable by a future version of you.

Minimum reproducibility checklist:

- Solution file exists
- Projects are organized clearly
- Commands are documented
- Config has safe defaults
- Tests run locally
- No secrets are required for basic tests
- Output paths are predictable
- Generated files are separated from source files

Bad:

```text
Run whatever worked last time from my terminal history.
```

Good:

```text
dotnet build
dotnet test
dotnet run --project src/AiCourse.Console
```

## Deep Dive: Why This Setup Matters

This module is not busywork before the "real AI." It creates the engineering boundary that lets AI work become testable, replaceable, observable, and safe. Later modules will add classifiers, retrieval, LLMs, tools, and agents. Those pieces need somewhere disciplined to live.

### Lesson 1: The AI Engineering Project Boundary

The boundary answers a simple question: where does AI behavior end and ordinary software begin? DTOs, interfaces, validators, repositories, and application services help keep that boundary visible.

For example, an AI summarizer should not be a random prompt inside `Program.cs`. It should have a request DTO, a service interface, an implementation, validation, tests, logging, and a clear response shape. That lets you swap a fake client for a real model later without changing the whole app.

How it breaks: if the prompt, file parsing, model call, and console output are tangled together, every future change becomes risky. You cannot test failure cases cheaply, and you cannot tell whether a bug came from data parsing, prompt design, model output, or display logic.

### Lesson 2: Console App vs API vs Worker Service

Project type is a product behavior decision. A console app is good for a local one-shot run. An API is good when other systems need request/response predictions. A worker is good when work happens on a schedule or queue. A class library holds reusable logic. A test project protects behavior.

The same AI capability may move through several shapes. You might prototype a classifier in a console app, move the training pipeline into a worker, serve predictions through an API, and keep shared DTOs in a class library.

Common misconception: the first project type is not destiny. The important habit is separating reusable logic from the host so the host can change later.

### Lesson 3: Dependency Injection

Dependency injection lets your services declare what they need instead of constructing everything directly. For AI engineering, this is especially useful because model clients, vector stores, clocks, file systems, and configuration often need fake versions in tests.

Example: `TicketSummarizer` depends on `IChatClient`. In tests, you register a fake deterministic client. In development, you register a local or hosted provider. The summarizer code does not need to know which one it received.

How it breaks: if a service creates its own HTTP client, reads secrets directly, or calls the live model from inside business logic, tests become slow, expensive, flaky, and hard to isolate.

### Lesson 4: Configuration

Configuration separates code from environment-specific values. Paths, model names, thresholds, feature flags, batch sizes, and provider endpoints should be configurable because they change more often than the code should.

Secrets are not ordinary configuration. They should come from user secrets, environment variables, a vault, or deployment configuration, not committed files.

How it breaks: hard-coded paths make the project work only on one machine. Hard-coded thresholds make experiments hard to compare. Committed secrets create security incidents.

### Lesson 5: Logging and Telemetry

Logs should explain what happened without leaking sensitive data. In AI systems, useful logs include dataset version, model version, request ID, threshold used, validation warnings, latency, cost, and refusal reason.

Good logging is structured. Instead of `"AI worked"`, log fields like `TicketId`, `ModelVersion`, `ElapsedMs`, `WarningCount`, and `Decision`. This makes later debugging and monitoring possible.

How it breaks: if logs contain raw prompts, PII, API keys, or tenant data, observability becomes a privacy and security risk. If logs are vague, incidents become guesswork.

### Lesson 6: Testing AI/Data Code

Not every AI behavior is deterministic, but much of the surrounding system can be. You can test parsers, feature builders, validators, prompt builders, schema parsing, thresholds, safety gates, and fake model responses.

The goal is not to pretend a fake client proves real model quality. The goal is to prove your software boundary behaves correctly before spending time or money on live model calls.

How it breaks: if the first test requires a real provider, network access, and a secret key, developers stop running tests. That is how small AI demos quietly become fragile systems.

### Lesson 7: Microsoft.Extensions.AI

The important idea is provider abstraction. Your application should depend on stable concepts like chat clients or embedding generators, not on provider-specific code spread through business logic.

This is similar to depending on `ILogger<T>` instead of one logging vendor directly. The abstraction does not remove all provider differences, but it gives your code a cleaner boundary.

Common misconception: an abstraction does not make model behavior identical across providers. You still need tests, validation, and versioned expectations.

### Lesson 8: .NET Aspire Awareness

Aspire becomes useful when the app grows beyond one process. A realistic AI system may include an API, worker, database, vector store, cache, telemetry, and model provider configuration.

You do not need Aspire on day one to understand AI concepts. But knowing where it fits prevents you from designing everything as disconnected console scripts.

How it breaks: when infrastructure is not described anywhere, local setup becomes tribal knowledge. New developers cannot run the system, and production behavior drifts away from development behavior.

### Lesson 9: Reproducible Local Runs

A reproducible run is a trust contract. It means another person can clone the repo, run documented commands, and see the same kind of behavior without private machine state.

For portfolio work, reproducibility is part of credibility. A reviewer should be able to see how to build, test, run, and inspect the system.

How it breaks: if a demo depends on hidden files, shell history, one-off manual steps, or live paid calls with no fallback, it becomes impossible to review fairly.

## Assignment: Build the Module 2 .NET Skeleton

Create a new lab folder for this course. A relative path inside a course workspace is easiest to keep portable:

```text
labs/module-02
```

Build this solution:

```text
module-02/
  AiCourse.sln
  src/
    AiCourse.Core/
      AiCourseOptions.cs
      HealthCheckResult.cs
      SystemReadinessService.cs
      IAiSummaryClient.cs
      FakeAiSummaryClient.cs
    AiCourse.Console/
      Program.cs
      appsettings.json
  tests/
    AiCourse.Tests/
      SystemReadinessServiceTests.cs
```

### Required Behavior

The console app should:

1. Load configuration.
2. Register services with dependency injection.
3. Register logging.
4. Run `SystemReadinessService`.
5. Print a readiness summary.
6. Use a fake AI summary client, not a real paid model call.

The core service should check:

- Input path configured
- Output path configured
- `MaxRows` is greater than zero
- AI calls are disabled by default
- Fake AI summary client can return a deterministic summary

The tests should verify:

- Valid options produce ready status
- Invalid `MaxRows` produces not-ready status
- Fake AI client returns deterministic output
- The readiness service does not require a real external AI call

### Suggested Commands

```powershell
mkdir labs\module-02
cd labs\module-02

dotnet new sln -n AiCourse
mkdir src
mkdir tests

dotnet new classlib -n AiCourse.Core -o src\AiCourse.Core
dotnet new console -n AiCourse.Console -o src\AiCourse.Console
dotnet new xunit -n AiCourse.Tests -o tests\AiCourse.Tests

dotnet sln add src\AiCourse.Core\AiCourse.Core.csproj
dotnet sln add src\AiCourse.Console\AiCourse.Console.csproj
dotnet sln add tests\AiCourse.Tests\AiCourse.Tests.csproj

dotnet add src\AiCourse.Console\AiCourse.Console.csproj reference src\AiCourse.Core\AiCourse.Core.csproj
dotnet add tests\AiCourse.Tests\AiCourse.Tests.csproj reference src\AiCourse.Core\AiCourse.Core.csproj
```

Packages may be needed for hosting, options, logging, and configuration depending on the project template and target framework. Add them deliberately and document why each package exists.

## Assessment

You pass Module 2 when you can:

- Explain why Core logic should not live in `Program.cs`
- Explain Console vs API vs Worker Service
- Explain dependency injection in plain language
- Explain why configuration belongs outside source logic
- Explain what structured logging gives us
- Explain what deterministic tests can cover before model training
- Explain why fake AI clients are useful
- Explain what `Microsoft.Extensions.AI` is for conceptually
- Explain where Aspire fits later
- Run build and tests successfully

## Multiple-Choice Assessment

Choose one answer for each question. Write your answers separately, for example: `1B, 2A, 3B`.

### 1. What is the main purpose of Module 2?

A. Train the first ML model
B. Build the .NET engineering skeleton for future AI work
C. Create a production RAG system
D. Deploy an Aspire app to the cloud

### 2. Which project should contain reusable business logic and DTOs?

A. `AiCourse.Core`
B. `AiCourse.Console`
C. `AiCourse.Tests`
D. `AiCourse.sln`

### 3. Why should most logic avoid living directly in `Program.cs`?

A. `Program.cs` cannot compile with AI code
B. Logic in `Program.cs` is usually harder to test and reuse
C. `Program.cs` cannot use dependency injection
D. Logging does not work in `Program.cs`

### 4. Which project type is best for a one-shot local experiment?

A. Worker Service
B. Console app
C. Aspire AppHost
D. Vector database

### 5. Which project type is best for scheduled background ingestion?

A. Worker Service
B. xUnit project
C. Solution file
D. Static website

### 6. Which project type is best for serving predictions over HTTP?

A. Class library
B. ASP.NET Core API
C. xUnit project
D. Console-only app

### 7. What is dependency injection mainly used for?

A. Encrypting model files
B. Creating and supplying services without hard-coding dependencies everywhere
C. Training neural networks faster
D. Replacing all tests

### 8. Why are interfaces useful for AI clients?

A. They make API calls free
B. They let us swap real clients for fake clients in tests
C. They remove the need for configuration
D. They guarantee model accuracy

### 9. What should configuration be used for?

A. Values like paths, feature flags, thresholds, and model locations
B. Secret API keys committed to source control
C. Replacing all logging
D. Hiding compile errors

### 10. Which log is more useful?

A. `Done`
B. `Parsed {RecordCount} records from {InputPath}`
C. `Stuff happened`
D. `AI worked`

### 11. What is the safest AI client choice for Module 2?

A. A fake deterministic AI client
B. A live paid model call with no tests
C. A hard-coded API key in source code
D. No interface and no abstraction

### 12. What is `Microsoft.Extensions.AI` mainly for in this course?

A. Replacing all .NET projects
B. Providing common .NET abstractions for AI services such as chat and embeddings
C. Guaranteeing that hallucinations never happen
D. Training ML.NET models only

### 13. What does `IChatClient` represent conceptually?

A. A database table
B. A chat/completion model abstraction
C. A unit test runner
D. A console logger

### 14. What does `IEmbeddingGenerator` represent conceptually?

A. A service that creates vector representations for text or data
B. A service that executes shell commands
C. A service that writes appsettings files
D. A service that builds C# projects

### 15. Why should basic tests not require real external AI calls?

A. Real calls are always illegal
B. Tests should be deterministic, fast, and cheap
C. AI calls cannot be used in .NET
D. xUnit blocks HTTP calls automatically

### 16. What is .NET Aspire useful for later in the course?

A. Orchestrating distributed app pieces like API, worker, database, vector store, and telemetry
B. Replacing C# with Python
C. Making every app a console app
D. Removing the need for logs

### 17. What is an Aspire AppHost?

A. A project that describes and runs the distributed app composition
B. A model accuracy metric
C. A CSV parser
D. A unit test assertion

### 18. Which test is a good Module 2 test?

A. The model predicts the exact future price
B. Valid options produce ready status
C. A live API key exists in source control
D. The vector database ranks documents perfectly

### 19. What does reproducible local run mean?

A. The app only works on one machine with secret terminal history
B. The project has documented commands, safe defaults, and tests that can run locally
C. The app never uses configuration
D. The app has no generated output

### 20. Why does an AI engineer care about logging before training models?

A. Logs are only useful after deployment
B. Logs help diagnose data, service, safety, and runtime behavior
C. Logs replace model evaluation
D. Logs guarantee predictions are correct

## Short-Answer Assessment

Answer these after the multiple-choice section:

1. Why should the first AI client be fake instead of real?
2. What belongs in `AiCourse.Core`?
3. What belongs in `AiCourse.Console`?
4. What does dependency injection help us do?
5. Why is configuration important for AI systems?
6. What should a readiness service check before running AI work?
7. Where would Aspire fit once we add API, worker, database, and vector store?
8. What would make this setup portfolio-quality instead of just a toy?

## Pass Criteria

Minimum pass:

- Multiple choice: at least 16/20
- Short answers: no major conceptual errors
- Coding assignment: builds and tests pass
- You can explain the project boundaries without reading the document word-for-word

Strong pass:

- Multiple choice: at least 18/20
- Coding assignment has clean names, tests, logging, and safe defaults
- You can explain how the skeleton evolves into API, Worker, RAG, and Aspire modules later

## Repetition Drill

For each item, say where it belongs: Core, Console, API, Worker, Tests, or Aspire.

1. `PredictionResult` DTO
2. `Program.cs` that runs a local readiness check
3. Test proving invalid `MaxRows` fails readiness
4. Future endpoint `POST /predict`
5. Future scheduled job that parses logs every hour
6. Future AppHost that starts API, worker, database, and Qdrant
7. Fake AI client used by tests
8. Feature builder that converts parsed records into model inputs
