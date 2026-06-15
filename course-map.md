# AI Engineering Course Map

This is the full roadmap from basic to advanced AI engineering. The target outcome is industry-standard AI engineering readiness with a strong .NET enterprise profile: secure AI services, complex data orchestration, RAG, tool-calling, observability, and production-minded architecture.

## Positioning

The course is tuned toward a high-rigor enterprise AI engineering profile:

```text
.NET AI Engineer who can build secure, observable, production-grade AI systems over messy real-world data.
```

This is intentionally more rigorous than generic "chat with a PDF" projects. The course still teaches fundamentals from scratch, but the portfolio direction emphasizes:

- Complex data ingestion and parsing
- Worker-based orchestration
- Typed .NET service boundaries
- `Microsoft.Extensions.AI` abstractions
- .NET-native AI evaluation habits
- AI-ready ingestion and vector data boundaries
- Secure LLM and tool-calling workflows
- Enterprise-grade RAG with hybrid retrieval
- Qdrant or Azure AI Search
- .NET Aspire orchestration and observability
- OpenTelemetry-style monitoring
- Safety, privacy, and cost controls
- Enough Python literacy to read common AI examples without leaving C# as the main stack

Before Module 1, use [Module 00: Prerequisite Diagnostic](module-00-prerequisite-diagnostic.md) as a readiness check. It is not counted as one of the 20 course modules.

Use [Course Assessment Rubric](rubrics/assessment-rubric.md), [Modules 03-20 Short-Answer Key](answer-keys/modules-03-20-short-answer-key.md), [Starter Data](starter-data/README.md), [Module Starter Shapes and Expected Outputs](starter-guides/module-starter-shapes.md), and [Capstone Milestones](milestones/capstone-milestones.md) throughout the course.

## Coding Default

Coding assignments are .NET-first.

Default stack:

- C#
- .NET 8 or newer
- ASP.NET Core Web API or minimal APIs
- Worker Services for background jobs
- `Microsoft.Extensions.AI` for modern .NET AI abstractions
- `Microsoft.Extensions.AI.Evaluation` concepts for generative AI quality, safety, and regression testing
- `Microsoft.Extensions.DataIngestion` and `Microsoft.Extensions.VectorData` concepts for AI-ready content and retrieval boundaries
- ML.NET for classic ML when appropriate
- Semantic Kernel or direct OpenAI-compatible SDK patterns when useful
- Qdrant locally for vector search, with Azure AI Search as the enterprise cloud comparison
- Hybrid retrieval: keyword + vector search, with reranking concepts
- SQLite for small assignments; PostgreSQL-style persistence for larger assignments
- .NET Aspire for distributed app orchestration, containers, telemetry, and capstone work
- OpenTelemetry concepts for traces, metrics, and logs
- xUnit for tests
- Optional Python literacy for notebooks, examples, and research tools

Python may appear as optional comparison material, but it is not the main implementation language unless a specific industry tool is much clearer in Python.

## Time Planning

There are 20 modules, plus optional Module 00 as a prerequisite diagnostic.

Suggested pacing:

| Pace | Time per module | Total time |
|---|---:|---:|
| Accelerated | 3-4 focused days | 10-12 weeks |
| Standard | 1 week | 20 weeks |
| Deep | 1.5-2 weeks | 30-40 weeks |

Expected effort:

- Basic modules: 3-6 hours each
- Core ML/data engineering modules: 6-10 hours each
- LLM/RAG/agent modules: 8-12 hours each
- Production/capstone modules: 10-25 hours each

Do not rush assessments. The goal is durable skill, not finishing the table.

Suggested module workload should be tracked as four buckets:

| Bucket | What It Includes |
|---|---|
| Reading | Lessons, intuition and failure-mode notes, worked examples, and review notes |
| Build | Implementation, data preparation, and configuration |
| Verify | Tests, evals, and local run evidence |
| Report | Short written explanation, tradeoffs, risks, and next steps |

If a module takes longer than the estimate, prefer reducing scope over skipping verification.

## Module Overview

| # | Module | Level | Main Outcome | .NET-First Build |
|---:|---|---|---|---|
| 0 | Prerequisite Diagnostic | Prep | Check .NET, data, testing, statistics, vector, and security readiness | Self-assessment and mini tasks |
| 1 | AI Engineering Orientation | Basic | Understand the AI engineering role and product mental model | AI product map, no code required |
| 2 | .NET AI Engineering Setup | Basic | Set up a modern .NET AI workspace | Solution with DI, logging, tests, `Microsoft.Extensions.AI`, Aspire preview notes |
| 3 | Enterprise Data, Features, and Labels | Basic | Build datasets from messy structured data | C# parser for logs/JSON/CSV/XML plus dataset writer |
| 4 | First Classifier | Basic | Train and evaluate a binary classifier | ML.NET classifier for anomaly/urgency/outcome detection |
| 5 | Regression, Ranking, and Scoring | Basic | Predict numeric outcomes and rank candidates | ML.NET regression/ranking service |
| 6 | Evaluation Fundamentals | Basic | Choose metrics based on product risk | Metrics library, threshold report, and first AI eval habits |
| 7 | Feature Engineering for High-Density Data | Core ML | Turn messy technical data into safe features | Tested C# feature pipeline for logs/metadata/events |
| 8 | Data Pipelines and Persistence | Core ML | Build repeatable ingestion jobs | Worker Service + durable store + idempotent parsing + AI-ready ingestion notes |
| 9 | Time-Based Validation and Backtesting | Core ML | Evaluate over time without leakage | Walk-forward/event-time evaluator in C# |
| 10 | ML.NET Pipelines and Model Artifacts | Core ML | Train reproducible model artifacts | Train/save/load model pipeline with metadata |
| 11 | Model Serving in .NET | Core ML | Serve predictions through a reliable boundary | ASP.NET Core prediction API with validation and telemetry |
| 12 | Experiment Tracking and Error Analysis | Core ML | Improve models systematically | Experiment log store and slice reports |
| 13 | Explainability and Human Review | Intermediate | Make AI outputs inspectable and safe to use | Explanation DTOs and review workflow |
| 14 | LLM Foundations and Defensive Prompting | Intermediate | Build structured LLM features safely | `Microsoft.Extensions.AI` summarizer with JSON output, transformer fundamentals, and injection tests |
| 15 | Structured Outputs and Secure Tool Calling | Intermediate | Use LLMs as typed, permissioned components | Tool-calling workflow with strict validation gates |
| 16 | Enterprise RAG and Hybrid Search | Advanced | Build grounded technical document/log Q&A | Qdrant or Azure AI Search hybrid retrieval prototype with retrieval evals |
| 17 | Agents and Workflow Orchestration | Advanced | Build tool-using AI workflows with guardrails | Approval-gated research agent |
| 18 | Aspire, Deployment, Monitoring, and MLOps | Advanced | Operate AI systems after launch | Aspire app with API + worker + DB + vector store + telemetry + CI/CD notes |
| 19 | AI Safety, Security, Privacy, and Cost | Advanced | Design AI systems for real constraints | OWASP/NIST-informed threat model plus guardrail implementation |
| 20 | Capstone and AI Engineer Portfolio | Advanced | Produce portfolio-quality proof of skill | Advanced Technical Log & Metadata Intelligence Agent |

## Detailed Module Plan

### Module 1: AI Engineering Orientation

Goal: Understand what AI engineering is and how to think from product goal to AI system.

Assignment: Create an AI product map.

Assessment: Explain features, labels, predictions, decisions, feedback, and safety gates.

### Module 2: .NET AI Engineering Setup

Goal: Create the working habits and project structure used throughout the course.

Lessons:

- .NET solution structure for AI projects
- Console apps vs APIs vs Worker Services
- Configuration, logging, dependency injection
- xUnit testing basics for AI/data code
- `Microsoft.Extensions.AI` concepts: `IChatClient`, embeddings, dependency injection, telemetry/caching hooks
- .NET Aspire concepts: AppHost, service defaults, dashboard, containerized dependencies
- Reproducible local runs

Assignment:

Build a small .NET solution with:

- `AiCourse.Core`
- `AiCourse.Console`
- `AiCourse.Tests`
- Config file
- Logging
- One tested service
- A placeholder AI abstraction interface using `Microsoft.Extensions.AI` concepts

Assessment:

You can explain where data code, model code, API code, AI clients, telemetry, and tests should live.

### Module 3: Enterprise Data, Features, and Labels

Goal: Learn the data vocabulary that underpins every ML project using messier, enterprise-style data.

Lessons:

- Rows, columns, features, labels
- Supervised vs unsupervised data
- Tabular, semi-structured, and technical data
- Logs, nested JSON, CSV, XML, and metadata records
- Point-in-time availability
- Leakage and label design
- Why clean toy datasets are useful but insufficient

Assignment:

Build a C# dataset generator/parser that reads at least two messy data formats and writes a clean dataset to CSV or SQLite.

Good sources:

- Synthetic system logs
- Nested JSON event records
- XML metadata
- Stock automation journal snapshots if useful
- File metadata extracted from local test files

Assessment:

Given any dataset, identify features, label, leakage risks, parse failures, and prediction-time availability.

### Module 4: First Classifier

Goal: Train a binary classifier and understand what the model is doing.

Lessons:

- Binary classification
- Baselines
- Train/test split
- Confusion matrix
- Accuracy, precision, recall
- False positives and false negatives in operational systems

Assignment:

Train a simple ML.NET classifier. Preferred datasets:

- Log anomaly vs normal
- Support ticket urgent vs not urgent
- Trade setup successful vs not successful

Assessment:

Explain true positives, false positives, false negatives, and why accuracy alone is not enough.

### Module 5: Regression, Ranking, and Scoring

Goal: Predict numbers and use predictions for ranking.

Lessons:

- Regression
- MAE and RMSE
- Ranking vs exact prediction
- Scoring candidates
- Business thresholds
- Confidence and uncertainty language

Assignment:

Build a .NET service that predicts a numeric score and ranks items.

Assessment:

Explain when ranking is more useful than exact prediction.

### Module 6: Evaluation Fundamentals

Goal: Choose metrics that match product risk.

Lessons:

- Metrics by product decision
- Threshold tuning
- Precision/recall tradeoff
- Calibration intuition
- Cost of mistakes
- Operational risk levels
- First evaluation mindset for LLM/RAG systems: test sets, expected behavior, and regression checks

Assignment:

Create a C# metrics report that evaluates multiple thresholds and recommends a threshold for low-risk, medium-risk, and high-risk workflows.

Assessment:

Explain why the same model output can support different decisions in different product contexts.

### Module 7: Feature Engineering for High-Density Data

Goal: Turn raw technical data into useful, safe model inputs.

Lessons:

- Numeric, boolean, categorical, and text features
- Derived features from event streams
- Aggregations over time windows
- Missing values and malformed records
- Feature scaling
- Feature tests
- Feature documentation
- Avoiding future leakage in event-derived features

Assignment:

Build a feature pipeline in C# with tests that prove no future data is used.

Preferred feature sources:

- System logs
- Parsed metadata
- API event traces
- Stock automation snapshots only if useful

Assessment:

Review candidate features and classify them as safe, risky, leaky, or not useful yet.

### Module 8: Data Pipelines and Persistence

Goal: Move from one-off scripts to repeatable data jobs.

Lessons:

- Ingestion jobs
- Batch vs streaming thinking
- Idempotency
- SQLite/PostgreSQL-style persistence
- Schema evolution
- Data validation
- Logging failures
- Recovering from partial ingestion
- AI-ready ingestion concepts: chunkable content, stable IDs, metadata, and reprocessing
- Where `Microsoft.Extensions.DataIngestion` could fit in a larger .NET AI app

Assignment:

Build a .NET Worker Service that ingests messy technical data on a schedule or command, stores it durably, and records parse/validation errors.

Assessment:

Explain how the pipeline handles duplicates, bad rows, missing fields, partial failures, and reruns.

### Module 9: Time-Based Validation and Backtesting

Goal: Evaluate models where time order matters.

Lessons:

- Random split problems
- Time-based split
- Walk-forward validation
- Event-time validation
- Backtesting vs model evaluation
- Leakage in temporal data

Assignment:

Build a walk-forward evaluator in C#.

Assessment:

Explain why future data cannot influence training or features.

### Module 10: ML.NET Pipelines and Model Artifacts

Goal: Train reproducible models and save/load artifacts.

Lessons:

- ML.NET transforms
- Trainers
- Model schema
- Saving and loading models
- Version metadata
- Reproducibility
- Model artifact storage

Assignment:

Build a training pipeline that saves a model artifact and metadata file.

Assessment:

Explain what is inside a model artifact and why version metadata matters.

### Module 11: Model Serving in .NET

Goal: Put a model behind a reliable application boundary.

Lessons:

- Prediction service design
- ASP.NET Core APIs
- Dependency injection
- Validation
- Caching
- Failure behavior
- Structured logging and telemetry
- API contracts for model version, confidence, and warnings

Assignment:

Create an ASP.NET Core prediction API that loads a model and returns prediction, confidence, version, warnings, and telemetry fields.

Assessment:

Explain model loading, request validation, fallback behavior, and API contracts.

### Module 12: Experiment Tracking and Error Analysis

Goal: Improve models systematically instead of guessing.

Lessons:

- Experiment runs
- Dataset versioning
- Feature set versioning
- Slice metrics
- Error analysis
- Deployment decision notes
- Regression checks for model quality

Assignment:

Build a simple experiment tracker in SQLite and generate a markdown report.

Assessment:

Explain how to decide whether a new model is better than the old one.

### Module 13: Explainability and Human Review

Goal: Make AI outputs understandable and reviewable.

Lessons:

- Global vs local explanations
- Feature importance
- Supporting/opposing factors
- Human-in-the-loop workflows
- Decision logs
- Review queues and auditability

Assignment:

Design a typed explanation DTO and a review log in .NET.

Assessment:

Explain why explanations are not proof and how they reduce misuse.

### Module 14: LLM Foundations and Defensive Prompting

Goal: Learn how to build with LLMs as software components while introducing safety early.

Lessons:

- Tokens and context
- Embeddings, attention, and the transformer mental model
- Model limits: hallucination, stale knowledge, nondeterminism, and context loss
- Fine-tuning vs prompting vs RAG
- Prompt structure
- Structured inputs
- Structured outputs
- `Microsoft.Extensions.AI` chat abstractions
- Hallucination
- Prompt injection basics
- Refusal and constraint patterns
- Latency and cost

Assignment:

Build a .NET LLM summarizer that accepts structured JSON and returns typed JSON. Add tests for malicious or conflicting input instructions.

Assessment:

Explain why LLMs should be grounded in supplied data for product workflows and why user/content text cannot be blindly trusted.

### Module 15: Structured Outputs and Secure Tool Calling

Goal: Build reliable LLM workflows with typed boundaries and explicit permissions.

Lessons:

- Prompt templates
- Output schemas
- Retries and validation
- Function/tool calling
- Tool allowlists
- Argument validation
- Authorization gates
- Audit logs
- Test cases for prompt injection and tool misuse

Assignment:

Build a C# tool-calling workflow where the model can call only approved functions and must return a typed result. Include strict validation gates so the model cannot execute unauthorized system actions.

Assessment:

Explain how typed schemas, tool allowlists, and approval gates make LLM features safer and easier to test.

### Module 16: Enterprise RAG and Hybrid Search

Goal: Build a grounded technical Q&A system that handles enterprise-style retrieval failures.

Lessons:

- Embeddings
- Chunking
- Metadata design
- Vector search
- Keyword search
- Hybrid retrieval
- `Microsoft.Extensions.VectorData` as a .NET retrieval boundary
- Reranking concepts
- Qdrant local setup
- Azure AI Search comparison
- Citations and source filtering
- Retrieval evaluation
- Answer evaluation: groundedness, relevance, completeness, and refusal quality

Assignment:

Build a .NET RAG prototype over course docs, technical logs, or project docs using Qdrant locally or Azure AI Search if available. The system must support hybrid retrieval and cite sources.

Assessment:

Explain why pure vector search can fail in technical domains and how hybrid search helps.

### Module 17: Agents and Workflow Orchestration

Goal: Build AI workflows that can take multiple tool-backed steps safely.

Lessons:

- Agent loop
- Tools and permissions
- State
- Planning
- Approval gates
- Audit logs
- Human-in-the-loop boundaries
- Failure handling

Assignment:

Build an approval-gated research agent in .NET that can inspect data and produce a recommendation but cannot take irreversible actions.

Assessment:

Explain why agents need narrow tools, logs, and human approval.

### Module 18: Aspire, Deployment, Monitoring, and MLOps

Goal: Learn what happens after an AI system ships.

Lessons:

- .NET Aspire AppHost
- Service defaults
- API + worker + database + vector store orchestration
- Containerized dependencies
- Aspire dashboard
- OpenTelemetry traces, logs, and metrics
- Monitoring prediction volume
- Monitoring quality
- Data drift and concept drift
- Rollback
- Containers, environment promotion, and CI/CD gates
- Auth, secrets, and tenant isolation for AI services
- Cost dashboards and budgets

Assignment:

Use .NET Aspire to orchestrate an AI service with API, worker, database, and vector store. Add telemetry and a monitoring report for predictions, errors, latency, retrieval quality, and drift indicators.

Assessment:

Explain how to know when an AI system is unhealthy.

### Module 19: AI Safety, Security, Privacy, and Cost

Goal: Design AI features for real-world constraints.

Lessons:

- Prompt injection
- Tool abuse
- Data privacy
- Secrets and credentials
- PII handling
- Multi-tenant retrieval risks
- Abuse cases
- Cost controls
- Rate limits
- Threat modeling
- OWASP LLM risk categories
- NIST AI risk management language: govern, map, measure, manage
- Model, dependency, and data supply-chain risks

Assignment:

Create a safety and security review for one AI feature, then implement at least two guardrails in .NET.

Assessment:

Explain threat models and practical mitigations for ML/LLM systems.

### Module 20: Capstone and AI Engineer Portfolio

Goal: Build a portfolio-quality AI engineering project.

Preferred capstone:

## Advanced Technical Log & Metadata Intelligence Agent

What it does:

- Ingests complex logs, structured events, and/or parsed file metadata through a .NET Worker Service
- Stores normalized records durably
- Builds feature summaries and retrieval chunks
- Indexes technical content into Qdrant or Azure AI Search
- Uses hybrid retrieval for grounded answers
- Uses an LLM workflow with secure tool-calling capabilities
- Allows an examiner to ask complex diagnostic questions
- Produces cited answers, anomaly summaries, and audit logs
- Refuses unauthorized or unsafe tool actions
- Runs as an Aspire-orchestrated app with API, worker, database, vector store, and telemetry

Example questions:

```text
Which components produced anomalous timestamp patterns this week?
Which records suggest unauthorized stream creation?
What changed between these two metadata snapshots?
Which log clusters indicate repeated authentication failure?
```

Alternative capstones:

- ML-backed ranking API
- AI document assistant with enterprise RAG
- LLM workflow with secure tool calling
- Approval-gated research agent
- Stock automation AI feature, if it becomes the strongest portfolio choice

Requirements:

- Clear product problem
- Dataset or structured inputs
- Model, LLM, RAG, or agent component
- .NET service or app integration
- Evaluation metrics
- LLM/RAG/agent evaluation report when relevant
- Tests
- Monitoring or logging
- Safety constraints
- Security, privacy, cost, and tenant-boundary notes
- Documentation
- Demo script

Assessment:

Final review includes architecture walkthrough, code review, metrics review, failure-mode analysis, security review, and portfolio readiness notes.
