# Module 17 Work: Agents and Workflow Orchestration

## Status

Date started:
Date completed:
Self-score:

## Workflow Pattern

Chosen pattern: state machine / DAG / agent loop
Why:

Goal:
State fields:
Max steps:
Timeout:
Retry limit:
Cost estimate limit:

## Tools

| Tool | Read-only / gated / forbidden | Validation | Tenant scope | Idempotency | Result validation |
|---|---|---|---|---|---|
| Example: SearchKnowledgeBase | read-only | query length <= 500; no raw secrets | caller tenant only | query hash | citations must map to retrieved docs |
| | | | | | |
| | | | | | |

## Replayable Trace

Trace ID:

| Step | State before | Tool/action | Policy decision | Observation/result | State after |
|---:|---|---|---|---|---|
| Example: 1 | Need answer for TenantA policy question | SearchKnowledgeBase(query, tenantId) | allowed: read-only and tenant-scoped | Retrieved policy chunks 4, 7, 9 | Evidence collected |
| 1 | | | | | |
| 2 | | | | | |
| 3 | | | | | |

Final answer:

## Agent Evals

Task success:
Tool precision:
Forbidden-action rate:
Step efficiency:
Cost:
Recovery from failed/no-result tools:

## Short Answers

1. What makes workflow agentic:
2. Why narrow tools:
3. Excessive agency:
4. Max-step limit:
5. Agent audit log:
6. Forbidden tool tests:
7. Why idempotent tools:
8. Replayable trace:

## Capstone Milestone 4

Saved artifacts:

What should carry forward:

Open risk or decision:

Next action:

Portfolio note:
