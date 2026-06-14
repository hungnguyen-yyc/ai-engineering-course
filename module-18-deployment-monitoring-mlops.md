# Module 18: Aspire, Deployment, Monitoring, and MLOps

## Goal

Learn what happens after an AI system ships.

By the end of this module, you should be able to explain:

- How .NET Aspire helps orchestrate multi-service AI apps
- How APIs, workers, databases, vector stores, and dashboards fit together
- Why OpenTelemetry matters for AI systems
- What to monitor for models, LLMs, RAG, and agents
- How CI/CD, containers, secrets, auth, tenant isolation, and rollback affect production readiness
- How to think about cost dashboards and budgets

## Why This Module Matters

AI engineering does not end when the demo works.

Production AI systems need:

```text
Deployment
Monitoring
Evaluation
Security
Cost control
Rollback
Feedback loops
```

The model or LLM call is only one component inside a larger software system.

## Default Implementation Stack

- C#
- .NET 8 or newer
- ASP.NET Core API
- Worker Service
- SQLite or PostgreSQL-style store
- Qdrant or Azure AI Search where RAG is used
- .NET Aspire AppHost
- OpenTelemetry concepts
- xUnit and CI checks

## Lesson 1: Aspire Composition

A realistic AI app often has several pieces:

```text
API
Worker
Database
Vector store
Cache
Telemetry dashboard
```

Aspire helps describe and run the distributed app locally.

Example:

```text
AiCourse.AppHost
  -> AiCourse.Api
  -> AiCourse.Worker
  -> Database
  -> Qdrant
```

The value is not only starting services. It is seeing logs, traces, resources, and failures in one development experience.

## Lesson 2: Telemetry

Telemetry includes:

- Logs: what happened
- Metrics: counts and measurements over time
- Traces: path of a request across services

AI-specific telemetry examples:

```text
Prediction latency
Model version
Prompt token count
Retrieval top-K count
Tool calls attempted
Guardrails triggered
Fallbacks used
```

Do not log sensitive raw prompts, documents, or secrets.

## Lesson 3: Monitoring Quality

Monitor more than uptime.

Classic ML:

- Prediction volume
- Score distribution
- Drift indicators
- Slice metrics
- Label feedback when available

RAG:

- Retrieval success
- No-answer rate
- Citation coverage
- Groundedness eval samples
- Source filter failures

Agents:

- Tool-call accuracy
- Blocked actions
- Step counts
- Approval rates
- Failed or abandoned workflows

## Lesson 4: Deployment and CI/CD

CI/CD should protect the system.

Useful gates:

- Build passes
- Unit tests pass
- Model smoke test passes
- Prompt/RAG eval sample passes
- Security checks pass
- No secrets in source
- Container starts locally

Promotion path:

```text
local
-> dev
-> staging
-> production
```

Each environment should have explicit configuration and secret handling.

## Lesson 5: Auth, Secrets, and Tenant Isolation

Production AI systems often handle sensitive data.

Auth:

```text
Who is calling this API?
```

Authorization:

```text
What are they allowed to access or do?
```

Tenant isolation:

```text
Can tenant A retrieve tenant B's documents?
```

Secrets:

```text
API keys, connection strings, signing keys.
```

Secrets should come from secure configuration, not committed files.

## Lesson 6: Cost and Rollback

AI cost can grow quickly.

Track:

- Tokens per request
- Embedding generation cost
- Reranking cost
- Agent step count
- Vector database usage
- Failed retries

Rollback plan:

```text
Return to previous model version.
Disable AI feature flag.
Switch to baseline behavior.
Reduce max context or max steps.
Turn off risky tool.
```

Every production AI feature should have a safe way to retreat.

## Worked Example: Monitored RAG App

Request:

```text
User asks a policy question.
```

Trace:

```text
API receives request
-> retrieval service runs hybrid search
-> LLM service generates answer
-> citation validator checks sources
-> response returned
```

Metrics:

```text
Latency: 1.8s
Retrieved chunks: 6
Citations: 3
Token estimate: 2400
Groundedness eval sample: pass
Tenant filter applied: true
```

This is how a demo becomes an operable system.

## Assignment: Orchestrate and Monitor an AI App

Use .NET Aspire to orchestrate a small AI system.

Required behavior:

1. Include an API service.
2. Include a worker service.
3. Include a durable store.
4. Include a vector store or vector-store placeholder if RAG is not implemented.
5. Add structured logging.
6. Add telemetry fields for model version, latency, errors, and cost estimate.
7. Add a monitoring report covering prediction quality, retrieval quality, errors, latency, drift, and cost.
8. Document rollback behavior.

## Assessment

You pass this module when you can:

- Explain the Aspire AppHost composition
- Explain what telemetry is captured
- Explain how you would detect unhealthy AI behavior
- Explain how secrets are handled
- Explain tenant isolation risk
- Explain rollback options

## Short-Answer Assessment

1. What does Aspire add to a multi-service .NET AI app?
2. What is the difference between logs, metrics, and traces?
3. What should a RAG app monitor besides uptime?
4. Why are tenant filters security controls?
5. What should a rollback plan include?
6. Why can agent step count become a cost problem?

## Pass Criteria

Minimum pass:

- Aspire app starts locally or composition is documented if dependencies are unavailable
- API and worker boundaries are clear
- Telemetry fields are logged
- Monitoring report exists
- Rollback plan exists

Strong pass:

- Dashboard shows useful traces/logs
- CI-style command list is documented
- Cost and tenant isolation are explicitly addressed

## Repetition Drill

Classify each signal as log, metric, trace, eval, or security check:

```text
Request path from API to retriever to LLM
Average prediction latency
Model version used for request 123
RAG groundedness score on nightly sample
Tenant ID filter applied
Token count per request
Blocked tool call
```
