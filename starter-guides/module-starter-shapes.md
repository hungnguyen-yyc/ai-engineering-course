# Module Starter Shapes and Expected Outputs

Use this guide when a module assignment feels too open-ended. It does not replace the module instructions; it gives you a practical starting shape and a concrete artifact to produce.

## How To Use This Guide

For each module:

1. Start from the suggested shape.
2. Keep the implementation smaller than you think.
3. Produce the expected output or evidence.
4. Paste commands, paths, metrics, and notes into the module work file or web app.

## Starter Matrix

| Module | Starter Shape | Expected Output |
|---:|---|---|
| 00 | Self-assessment plus tiny prerequisite tasks | Diagnostic scores, weak spots, and mini-task notes |
| 01 | Markdown product map | One product goal translated into AI task, data, prediction, decision, risk, and feedback |
| 02 | `AiCourse.sln` with Core, Console, and Tests projects | `dotnet build`, `dotnet test`, deterministic fake AI client, readiness output |
| 03 | C# parser for JSON/CSV/log fixtures | Clean dataset file, parse-error file, dataset contract, leakage notes |
| 04 | ML.NET binary classifier console app | Baseline metrics, model metrics, confusion matrix, error examples |
| 05 | Regression or scoring service | MAE/RMSE or ranking report, typed score response, warnings |
| 06 | Metrics and threshold report console app | Threshold table with precision/recall tradeoff and product recommendation |
| 07 | Feature builder class library | Feature rows, missing-value handling, train-only preprocessing notes, feature tests |
| 08 | Worker Service plus SQLite store | Idempotent ingestion run, raw/parsed/error tables, run log, retry or poison-record evidence |
| 09 | Walk-forward evaluator | Time-ordered windows, leakage checks, per-window metrics |
| 10 | ML.NET training pipeline with artifact folder | `model.zip`, `metadata.json`, schema/threshold/metric notes |
| 11 | ASP.NET Core prediction API | `POST /predict` response with score, label, model version, warnings, request ID |
| 12 | Experiment log store | Runs table/report, slice metrics, reviewed errors, ship/no-ship decision |
| 13 | Explanation and review DTOs | Supporting/opposing factors, warnings, review log, human decision notes |
| 14 | Structured LLM summarizer with fake client first | Valid JSON response, refusal response, prompt-injection test |
| 15 | Tool-calling workflow with policy service | Allowed/blocked tool calls, validation errors, audit log rows |
| 16 | Hybrid RAG prototype | Chunks, metadata, retrieval eval, cited answer, no-answer refusal, tenant negative test |
| 17 | Approval-gated agent workflow | Replayable trace, allowed tool sequence, blocked tool evidence, approval record |
| 18 | Aspire-style app composition | API + worker + store + optional vector store, telemetry samples, CI/CD gate notes |
| 19 | Safety review and guardrail services | Threat model, OWASP matrix, red-team cases, budget and privacy controls |
| 20 | Integrated capstone | End-to-end demo, README, evaluation evidence, safety evidence, monitoring/rollback notes |

## Expected Command Evidence

Most implementation modules should leave behind a small command transcript like this:

```powershell
dotnet build
dotnet test
dotnet run --project src/ModuleName.Console
```

Expected shape:

```text
Build succeeded.
Tests passed.
Report written to artifacts/module-XX/report.md
```

## Expected Report Shape

Use this report shape when the module does not provide a stricter format:

```text
# Module XX Report

## Goal

What this module artifact proves.

## Commands

Commands run and important output.

## Artifact Paths

Files, reports, databases, model artifacts, logs, or screenshots.

## Results

Metrics, eval results, validation results, or demo response.

## Failure Cases

At least one bad input, blocked action, refusal, parse error, or known limitation.

## Next Improvement

One specific improvement you would make with more time.
```

## Minimal Folder Shape

For code-heavy modules, this folder shape is usually enough:

```text
labs/module-XX/
  ModuleXX.sln
  src/
    ModuleXX.Core/
    ModuleXX.Console/ or ModuleXX.Api/
    ModuleXX.Worker/       optional
  tests/
    ModuleXX.Tests/
  data/
    input/
    output/
  artifacts/
    report.md
```

Use fewer projects when the assignment is small. Use more only when the module explicitly needs an API, worker, or reusable library boundary.
