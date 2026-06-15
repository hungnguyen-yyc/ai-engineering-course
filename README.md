# AI Engineering Course

This course is a hands-on path from AI basics to advanced AI engineering, with the goal of becoming qualified for industry-standard AI engineering work through a high-rigor enterprise .NET profile.

The goal is not just to understand AI terms. The goal is to build the knowledge and portfolio-level practice expected of an AI engineer: data pipelines, ML models, evaluation, LLM applications, retrieval systems, agents, monitoring, deployment thinking, and product integration.

## Guiding Principle

The purpose of this course is to prepare for industry-standard AI engineering work.

Future module development should prioritize transferable AI engineering skills over any single project domain. The stock automation project, existing ML code, and any future projects are optional learning labs. Use them when they make a concept concrete, useful, or portfolio-worthy. Skip them when another example teaches the industry concept better.

When developing lessons, assignments, and assessments, optimize for:

- Clear mental models
- Repetition through examples
- Hands-on implementation
- Industry-relevant workflows, especially secure enterprise .NET AI systems
- Evaluation and safety thinking
- LLM and retrieval evaluation, including regression tests for prompts, tools, and RAG answers
- Production readiness
- Portfolio-quality evidence of skill

Do not force every module through stock automation. Do not preserve existing ML code just because it exists. Rebuild, replace, reference, or ignore project code based on what best teaches the AI engineering skill.

## Coding Default

Coding assignments are .NET-first.

Default stack:

- C#
- .NET 8 or newer
- ASP.NET Core Web API or minimal APIs
- Worker Services for background jobs
- `Microsoft.Extensions.AI` for modern .NET AI abstractions
- `Microsoft.Extensions.AI.Evaluation` concepts for LLM, RAG, and agent quality checks
- `Microsoft.Extensions.DataIngestion` and `Microsoft.Extensions.VectorData` concepts where useful for AI-ready data and retrieval
- ML.NET for classic ML when appropriate
- Semantic Kernel or direct OpenAI-compatible SDK patterns for LLM workflows when appropriate
- Qdrant locally and Azure AI Search as the enterprise comparison for vector/hybrid search
- .NET Aspire for orchestration, containers, telemetry, and capstone work
- SQLite/PostgreSQL-style persistence depending on assignment size
- OpenTelemetry concepts for traces, metrics, and logs
- xUnit for tests
- Optional Python literacy for reading industry examples, notebooks, and research-oriented tooling

Python may appear as optional comparison material, but it is not the main implementation language unless a specific industry tool is much clearer in Python.

## Learning Style

This course assumes learning by examples and repetition.

Each module follows the same loop:

1. Learn the core idea in plain language.
2. Read the intuition and failure-mode notes inside each lesson.
3. Walk through examples.
4. Build a small implementation when appropriate.
5. Repeat the same idea in a slightly different shape.
6. Assess understanding with questions, code review, and a mini project.

Before starting, use [Module 00: Prerequisite Diagnostic](module-00-prerequisite-diagnostic.md) to identify .NET, data, testing, statistics, vector, and security basics that may need review.

Use [Course Assessment Rubric](rubrics/assessment-rubric.md) to keep module scoring consistent. For data-heavy modules, use the synthetic fixtures in [Starter Data](starter-data/README.md) unless a module asks for a different domain.

Use [Module Starter Shapes and Expected Outputs](starter-guides/module-starter-shapes.md) when an assignment feels too open-ended or you need a concrete artifact target.

Use [Modules 03-20 Short-Answer Key](answer-keys/modules-03-20-short-answer-key.md) as a reviewer aid after attempting the assessments.

Production readiness is a course-long thread, not only a Module 18 topic. Implementation modules should include safe configuration, logging, tests, failure behavior, and enough operational evidence to review.

## Project Labs and Examples

The foundation is AI engineering skill. Projects are learning labs.

We can use stock automation when it helps make a concept concrete:

- Scanner results can become ML datasets.
- VPA, options flow, sector RS, volume profile, momentum quality, and trade plans can become features.
- Consensus, confluence, actionability, exits, and P&L can become labels and evaluation targets.
- AutoTrader and DayTrader journals can become feedback loops.
- The Blazor dashboard can become a UI for AI explanations, experiments, monitoring, and agent workflows.

We can also use non-trading examples when they teach better:

- Support ticket classification
- Customer churn prediction
- Document Q&A
- Structured extraction from text
- AI code review workflows
- Monitoring and drift examples

Existing ML code can be referenced, but it is not the curriculum's starting point or constraint. We will rebuild concepts from scratch whenever that produces better learning, even if similar code already exists.

## Course Roadmap

The course has 20 modules from basic to advanced, plus optional Module 00 as a prerequisite diagnostic.

See [Course Map](course-map.md) for the full module list, time estimates, assignments, and assessments.

| Level | Modules | Outcome |
|---|---:|---|
| Basic | 1-6 | Understand AI/ML foundations and build first .NET ML apps |
| Core ML Engineering | 7-12 | Build reliable ML/data pipelines, validation, serving, and experiment tracking |
| LLM and AI Apps | 13-17 | Build explainable AI, secure LLM workflows, enterprise RAG, and agents |
| Production and Portfolio | 18-20 | Build Aspire-orchestrated, monitored, safer, portfolio-quality AI systems |

Capstone work should accumulate over time. Use [Capstone Milestones](milestones/capstone-milestones.md) to turn Modules 3, 8, 11, 16/17, and 18/19 into portfolio checkpoints before Module 20.

## Module List

| Module | Status | Primary Doc |
|---|---|---|
| 0. Prerequisite Diagnostic | Optional review | [Module 0](module-00-prerequisite-diagnostic.md) |
| 1. AI Engineering Orientation | Not started | [Module 1](module-01-orientation.md) |
| 2. .NET AI Engineering Setup | Not started | [Module 2](module-02-dotnet-ai-engineering-setup.md) |
| 3. Enterprise Data, Features, and Labels | Not started | [Module 3](module-03-data-datasets-features-labels.md) |
| 4. First Classifier | Not started | [Module 4](module-04-first-classifier.md) |
| 5. Regression, Ranking, and Scoring | Not started | [Module 5](module-05-regression-ranking-scoring.md) |
| 6. Evaluation Fundamentals | Not started | [Module 6](module-06-evaluation-fundamentals.md) |
| 7. Feature Engineering for High-Density Data | Not started | [Module 7](module-07-feature-engineering.md) |
| 8. Data Pipelines and Persistence | Not started | [Module 8](module-08-data-pipelines-persistence.md) |
| 9. Time-Based Validation and Backtesting | Not started | [Module 9](module-09-time-based-validation-backtesting.md) |
| 10. ML.NET Pipelines and Model Artifacts | Not started | [Module 10](module-10-mlnet-pipelines-model-artifacts.md) |
| 11. Model Serving in .NET | Not started | [Module 11](module-11-model-serving-dotnet.md) |
| 12. Experiment Tracking and Error Analysis | Not started | [Module 12](module-12-experiment-tracking-error-analysis.md) |
| 13. Explainability and Human Review | Not started | [Module 13](module-13-explainability-human-review.md) |
| 14. LLM Foundations and Defensive Prompting | Not started | [Module 14](module-14-llm-foundations-engineers.md) |
| 15. Structured Outputs and Secure Tool Calling | Not started | [Module 15](module-15-prompting-structured-outputs-tool-calling.md) |
| 16. Enterprise RAG and Hybrid Search | Not started | [Module 16](module-16-retrieval-augmented-generation.md) |
| 17. Agents and Workflow Orchestration | Not started | [Module 17](module-17-agents-workflow-orchestration.md) |
| 18. Aspire, Deployment, Monitoring, and MLOps | Not started | [Module 18](module-18-deployment-monitoring-mlops.md) |
| 19. AI Safety, Security, Privacy, and Cost | Not started | [Module 19](module-19-ai-safety-security-privacy-cost.md) |
| 20. Capstone and AI Engineer Portfolio | Not started | [Module 20](module-20-capstone-ai-engineer-portfolio.md) |

## Progress

Use [Progress Tracker](progress.md) as the running learning journal.

Update it after each module with:

- Completed assignment links
- Assessment result
- Notes about weak spots to revisit

## Assessment Scale

| Score | Meaning |
|---|---|
| 0 | Not attempted |
| 1 | Can repeat definitions but cannot apply yet |
| 2 | Can follow guided examples |
| 3 | Can complete assignment with hints |
| 4 | Can complete independently and explain tradeoffs |
| 5 | Can teach it back and apply it to a new problem |

Aim for 4 before moving on. A 5 is excellent, but not required every time.

