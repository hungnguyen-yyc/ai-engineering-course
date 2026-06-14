# Module 20: Capstone and AI Engineer Portfolio

## Goal

Build portfolio-quality proof that you can engineer an AI system end to end.

By the end of this module, you should be able to present:

- A clear product problem
- A working .NET AI application
- Data ingestion and persistence
- ML, LLM, RAG, or agent capability
- Evaluation evidence
- Tests
- Monitoring/logging
- Safety, privacy, cost, and security controls
- Incident response and rollback evidence
- A demo script and architecture walkthrough

## Why This Module Matters

The capstone is not just a final assignment. It is evidence.

A strong portfolio project says:

```text
I can turn an ambiguous AI idea into a testable, observable, safer software system.
```

That is the AI engineering profile this course is building.

## Default Implementation Stack

- C#
- .NET 8 or newer
- ASP.NET Core API
- Worker Service
- `Microsoft.Extensions.AI` concepts
- ML.NET where classic ML is useful
- Qdrant or Azure AI Search where RAG is useful
- .NET Aspire for orchestration
- OpenTelemetry-style logging and metrics
- xUnit

## Preferred Capstone: Advanced Technical Log and Metadata Intelligence Agent

What it does:

```text
Ingest logs, structured events, and metadata
-> store normalized records
-> build features and retrieval chunks
-> index technical content
-> answer diagnostic questions with citations
-> use safe tools for investigation
-> produce audit logs and monitoring evidence
```

Example questions:

```text
Which components produced anomalous timestamp patterns this week?
Which records suggest unauthorized stream creation?
What changed between these two metadata snapshots?
Which log clusters indicate repeated authentication failure?
```

This capstone is strong because it combines data engineering, retrieval, LLM workflows, tool use, safety, and .NET service architecture.

## Alternative Capstones

Good alternatives:

- ML-backed ranking API
- Enterprise document assistant with hybrid RAG
- Secure tool-calling workflow
- Approval-gated research agent
- Stock automation AI scanner ranker

Choose the project that gives the strongest evidence of transferable skill.

Use [Capstone Milestones](milestones/capstone-milestones.md) so the project starts during earlier modules. Module 20 should be integration, polish, final evaluation, and demo preparation.

## Required Architecture Evidence

Your project should include an architecture document.

Minimum sections:

```text
Problem
Users
Data sources
System components
AI components
API contracts
Storage
Evaluation
Monitoring
Safety and security
Cost controls
Known limitations
```

Diagram text is acceptable if you do not want to use a drawing tool.

Example:

```text
Worker -> SQLite/Postgres -> Feature Builder
Worker -> Chunk Store -> Qdrant/Azure AI Search
API -> Retrieval Service -> LLM Service
API -> Tool Policy -> Audit Log
Aspire AppHost -> API + Worker + DB + Vector Store
```

## Required Evaluation Evidence

Depending on the project, include:

Classic ML:

- Baseline comparison
- Train/test or walk-forward split
- Metrics by threshold
- Slice metrics
- Error analysis

RAG:

- Retrieval eval cases
- Citation accuracy checks
- Groundedness checks
- No-answer/refusal cases
- Tenant/source filter tests

Agent:

- Tool-call accuracy cases
- Forbidden tool tests
- Approval-gate tests
- Max-step and cost-limit tests
- Final-answer evidence checks

LLM structured workflow:

- Schema validation tests
- Prompt injection tests
- Expected-output examples
- Regression sample set

## Required Safety and Production Evidence

Include:

- Threat model
- OWASP 2025 matrix
- Data-governance note
- Guardrails
- At least two security controls
- At least one privacy control
- At least one cost control
- Audit logs
- Secrets plan
- Tenant isolation notes if applicable
- Cost controls
- Rollback plan
- Monitoring report
- Incident-response path
- Red-team demo evidence: attack input, expected control, actual refusal/block, telemetry or audit record, and regression test link

The goal is not perfection. The goal is to show that you think like someone who can ship responsibly.

## Demo Script

Write a demo script before recording or presenting.

Recommended flow:

1. Explain the product problem in 30 seconds.
2. Show the architecture.
3. Run ingestion.
4. Show stored records or chunks.
5. Run one successful AI workflow.
6. Run one safety or refusal case.
7. Show logs, metrics, or audit records.
8. Explain evaluation results.
9. Run one red-team or misuse case.
10. Explain incident response, rollback, known limitations, and next improvements.

## Portfolio README

Your portfolio README should make the project easy to judge.

Minimum sections:

```text
What this project does
Why it matters
Architecture
Tech stack
How to run
Example workflows
Evaluation results
Safety and security
Monitoring
Known limitations
Future work
```

Avoid vague claims like:

```text
Uses AI to analyze data.
```

Prefer specific claims:

```text
Uses hybrid retrieval over technical logs and metadata to produce cited diagnostic answers, with tenant filters, tool allowlists, and approval-gated actions.
```

## Assignment: Build the Capstone

Build one portfolio-quality AI engineering project.

Required behavior:

1. Ingest real or synthetic structured data.
2. Store data durably.
3. Implement ML, LLM, RAG, or agent capability.
4. Expose a .NET API or app boundary.
5. Add tests.
6. Add evaluation evidence.
7. Add monitoring or logging.
8. Add safety constraints.
9. Add documentation and demo script.
10. Run an end-to-end demo.

## Assessment

Final review includes:

- Architecture walkthrough
- Code review
- Data and feature review
- Evaluation review
- Failure-mode analysis
- Security and privacy review
- Cost review
- Demo review
- Portfolio readiness review

## Short-Answer Assessment

1. What product problem does your capstone solve?
2. What data does it use?
3. What AI capability does it include?
4. How do you know it works?
5. How does it fail?
6. What guardrails exist?
7. What would you improve next?

## Pass Criteria

Minimum pass:

- End-to-end system runs locally using documented commands such as `dotnet build`, `dotnet test`, `dotnet run`, or `dotnet aspire run`
- Core AI workflow has a named demo command/request and expected output
- Tests include named categories: data/parser, feature or retrieval, API/service, safety/security, eval regression, and budget/cost where applicable
- Evaluation gates are repeatable and have pass/fail thresholds for the chosen project type
- CI/CD or local verification command runs build, tests, eval gate, package audit, and secret scan
- README and demo script exist
- Threat model exists
- OWASP 2025 matrix exists
- Data-governance note exists
- At least two security controls are implemented
- At least one privacy control is implemented
- At least one cost control is implemented
- Budget control enforces deny, degrade, or circuit-break behavior and has tests
- At least one monitoring signal is captured
- Log/trace/audit redaction tests prove raw prompts, retrieved documents, PII, and secrets are not emitted
- Incident-response path includes preparation, detection/analysis, containment, eradication/recovery, post-incident improvement, and CSF 2.0 mapping
- Red-team demo evidence exists with attack input, expected control, actual refusal/block, telemetry/audit record, and regression test link

Strong pass:

- Aspire composition runs
- Monitoring/audit evidence is visible
- RAG/LLM/agent evals are repeatable
- Security, privacy, cost, and rollback are documented
- The project can be shown to an interviewer without needing a long verbal rescue

## Repetition Drill

For your capstone, fill this in:

```text
Product problem:
Primary user:
Input data:
AI task:
Output:
Decision supported:
Evaluation metric:
Failure mode:
Guardrail:
Monitoring signal:
Demo moment:
Portfolio claim:
```

If any line feels vague, the capstone is not ready yet.
