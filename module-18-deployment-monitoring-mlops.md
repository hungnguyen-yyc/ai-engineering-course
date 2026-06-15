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
- How incident response and deactivation plans fit AI operations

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

Minimum OpenTelemetry-style fields:

- Service name
- Service version
- Environment
- Trace ID
- Request ID
- Model or prompt version
- Tenant/user-safe identifier when applicable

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

Instrument spans across important boundaries:

```text
API request
-> validation
-> retrieval
-> model/LLM call
-> tool call
-> response validation
```

Use meters for latency, errors, token estimates, cost estimates, retrieval counts, and blocked actions.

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
- Integration tests pass
- Format/analyzer checks pass
- Package vulnerability audit passes
- Secret scan passes
- Model smoke test passes
- Prompt/RAG eval sample passes
- Security checks pass
- No secrets in source
- Container starts locally
- Artifact is published or uploaded

Promotion path:

```text
local
-> dev
-> staging
-> production
```

Each environment should have explicit configuration and secret handling.

The assignment should produce a minimal CI/CD artifact such as GitHub Actions or Azure DevOps YAML, even if it only runs locally in the learning repo.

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

Use:

- Environment variables or `dotnet user-secrets` locally
- Managed secret stores in production
- Startup validation for required options
- Rotation/expiry notes for API keys
- Tests or checks proving unsafe defaults fail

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

## Lesson 7: AI Incident Runbook

Monitoring is incomplete without response.

An AI incident runbook should include:

- Preparation
- Detection and analysis
- Containment
- Eradication and recovery
- Post-incident improvement
- CSF 2.0 mapping: Govern, Identify, Protect, Detect, Respond, Recover
- Alert trigger
- Severity
- Owner
- Containment action
- Feature flag or disable switch
- Key revocation path
- Vector-index quarantine path
- Privacy review trigger
- User notification criteria
- Rollback or deactivation steps
- Postmortem questions

Examples:

```text
RAG cites another tenant's document -> disable RAG endpoint, quarantine index, rotate affected keys if needed, review logs, notify owner.
Agent attempts forbidden tool repeatedly -> disable tool, inspect prompt/tool traces, add regression test.
Cost spike from retry storm -> trip circuit breaker, lower max retries, review provider status.
```

## Deep Dive: Operating AI Systems After the Demo

Deployment turns AI from a controlled lab into a living system. The core question changes from "does it work once?" to "can we run, observe, secure, update, roll back, and explain it over time?"

### Lesson 1: Aspire Composition

Aspire is useful because AI apps are often multi-service systems. The API, worker, database, vector store, telemetry, and configuration all need to run together.

The local composition should resemble the real architecture enough to catch integration problems early. It does not need every production detail, but it should show service boundaries and dependencies.

How it breaks: every developer starts services manually in a different order with different settings. Bugs become "works on my machine" infrastructure mysteries.

### Lesson 2: Telemetry

Telemetry is how you see the system. Logs tell what happened. Metrics show patterns over time. Traces show how one request moved across services.

AI telemetry needs model-specific fields: model version, prompt version, token estimate, retrieval count, tool calls, guardrail decision, fallback status, and cost estimate.

How it breaks: the API is up, but RAG quality is failing. Uptime monitoring says green while answer quality is red.

### Lesson 3: Monitoring Quality

AI monitoring must include behavior, not just infrastructure. Prediction distributions, drift indicators, no-answer rates, citation coverage, blocked actions, and approval rates all tell you whether the AI feature is still healthy.

Monitoring should connect to evaluation. Production samples can become future eval cases when labels, human review, or incident findings arrive.

How it breaks: latency and error rate look fine, but retrieval quietly starts returning stale documents after an index update.

### Lesson 4: Deployment and CI/CD

CI/CD protects the release path. For AI systems, it should check code, tests, secrets, artifacts, prompts, retrieval samples, and model smoke behavior.

Promotion should be deliberate: local, dev, staging, production. Each environment needs explicit configuration and secret handling.

How it breaks: a prompt or model artifact changes outside CI, so production behavior changes without a traceable release.

### Lesson 5: Auth, Secrets, and Tenant Isolation

Auth answers who is calling. Authorization answers what they can access. Tenant isolation ensures one tenant's data cannot influence another tenant's retrieval, logs, citations, or tool results.

Secrets should fail closed. If required keys or connection strings are missing, startup should fail or the feature should disable itself safely.

How it breaks: a RAG system filters final citations by tenant but retrieves from a shared index without enforcing tenant filters first.

### Lesson 6: Cost and Rollback

AI cost is a production reliability concern. Token limits, chunk counts, retries, reranking, and agent steps can all multiply cost.

Rollback is not only "deploy old code." It can mean disabling an AI feature, switching to a baseline, reducing context, blocking a tool, or returning to a previous model version.

How it breaks: a provider outage triggers retries, agents repeat failed calls, and cost spikes before anyone notices.

### Lesson 7: AI Incident Runbook

An incident runbook turns monitoring into action. It should name severity, owner, detection signal, containment step, rollback path, privacy review, and postmortem questions.

AI incidents often involve quality, safety, privacy, or cost rather than total outage. The response plan needs to handle those categories.

How it breaks: a cross-tenant citation appears, but the team only has a generic "restart the service" runbook. The right response is containment, index quarantine, log review, notification decision, and regression tests.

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

Capstone checkpoint: save telemetry evidence, CI/CD workflow, secrets validation, budget controls, incident runbook, and rollback/deactivation notes as Milestone 5 in [Capstone Milestones](milestones/capstone-milestones.md).

Required behavior:

1. Include an API service.
2. Include a worker service.
3. Include a durable store.
4. Include a vector store or vector-store placeholder if RAG is not implemented.
5. Add structured logging.
6. Add telemetry fields for service name/version/environment, trace ID, request ID, model version, latency, errors, and cost estimate.
7. Add spans or trace notes across API, worker, retrieval, LLM/model, and tool boundaries where applicable.
8. Add meters for latency, errors, cost estimates, retrieval counts, and blocked actions.
9. Verify actual telemetry in Aspire dashboard or an OTLP-compatible local collector. A screenshot or copied trace/log/metric evidence is acceptable.
10. Add a minimal executable CI/CD workflow or pipeline spec with restore, build, test, package audit, secret scan, eval gate, and publish/smoke-test steps.
11. Add a monitoring report covering prediction quality, retrieval quality, errors, latency, drift, and cost.
12. Bind configuration from environment variables or `dotnet user-secrets` locally.
13. Add fail-fast `IOptions<T>` validation for required settings.
14. Add a test proving missing required secrets or unsafe defaults fail startup.
15. Add log/trace/audit redaction tests proving raw prompts, retrieved documents, PII, and secrets are not emitted.
16. Add enforceable budget behavior: deny, degrade, or circuit-break when token, retrieval, retry, step, or quota limits are exceeded.
17. Add tests for budget deny/degrade/circuit-break behavior.
18. Document secrets handling and rotation/expiry notes.
19. Document rollback and deactivation behavior.
20. Write an AI incident runbook with preparation, detection/analysis, containment, eradication/recovery, post-incident improvement, and CSF 2.0 mapping.

## Assessment

You pass this module when you can:

- Explain the Aspire AppHost composition
- Explain what telemetry is captured
- Explain how you would detect unhealthy AI behavior
- Explain how secrets are handled
- Explain tenant isolation risk
- Explain rollback options
- Explain incident response and deactivation options

## Short-Answer Assessment

1. What does Aspire add to a multi-service .NET AI app?
2. What is the difference between logs, metrics, and traces?
3. What should a RAG app monitor besides uptime?
4. Why are tenant filters security controls?
5. What should a rollback plan include?
6. Why can agent step count become a cost problem?
7. What should an AI incident runbook include?
8. Why should missing secrets fail startup?
9. What should a log-redaction test prove?

## Pass Criteria

Minimum pass:

- Aspire app starts locally with AppHost/service defaults, or an explicit dependency waiver explains why a local substitute is used
- API and worker boundaries are clear
- Telemetry fields include service identity, trace/request IDs, model version, latency, error, and cost estimate
- Actual trace/log/metric evidence is captured from Aspire dashboard or an OTLP-compatible local collector
- Executable CI/CD workflow or pipeline spec includes restore, build, test, audit, secret scan, eval gate, and smoke/publish step
- Monitoring report exists
- Configuration provider binding exists
- Required options fail fast when missing or unsafe
- Log/trace/audit redaction tests exist
- Enforceable budget deny/degrade/circuit-break behavior exists and is tested
- Secrets handling and rotation/expiry notes exist
- Rollback plan exists
- Incident runbook includes preparation, detection/analysis, containment, eradication/recovery, post-incident improvement, and CSF 2.0 mapping

Strong pass:

- Dashboard shows useful traces/logs
- CI workflow runs in the chosen platform or locally through documented commands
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
