# Module 03: Enterprise Data, Features, and Labels

This module is part of the 20-module AI Engineering Course.

Status: planned stub. Expand this into a full lesson when we reach the module.

See [Course Map](course-map.md) for the current goal, lessons, assignment, and assessment.

## Enterprise Direction

- Parse messy logs, nested JSON, CSV, XML, or metadata
- Build clean datasets from messy inputs
- Identify features, labels, leakage, and parse failures
- Prefer high-density technical data after the first tiny demo

## Default Implementation Stack

Coding assignments are .NET-first unless we deliberately choose another tool for a specific industry reason.

Preferred stack:

- C#
- .NET 8+
- ASP.NET Core where an API is useful
- Worker Services where background processing is useful
- Microsoft.Extensions.AI for modern .NET AI abstractions
- ML.NET for classic ML where appropriate
- Qdrant or Azure AI Search for vector/hybrid search where appropriate
- .NET Aspire for orchestration and observability where appropriate
- xUnit for tests
- SQLite or PostgreSQL-style persistence for durable assignments

## Module Development Reminder

Teach transferable AI engineering skill first. Use stock automation, existing ML code, enterprise logs/metadata, or another project only when it helps the learning goal.
