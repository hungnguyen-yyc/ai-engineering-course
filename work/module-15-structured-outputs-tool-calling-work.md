# Module 15 Work: Structured Outputs and Secure Tool Calling

## Status

Date started:
Date completed:
Self-score:

## Versioned Schema

Schema version:
Success shape:
Refusal shape:
Validation rules:

## Tool Policy Table

| Tool | Side effect | Credential scope | Tenant scope | Max rate | Approval need | Idempotency key | Forbidden args | Audit fields |
|---|---|---|---|---:|---|---|---|---|
| Example: SearchLogs | read-only | service account with log-read scope | tenant-filtered | 10/min | none | query hash | tenantId override, raw SQL | timestamp, caller, tenantId, queryHash, resultCount |
| | | | | | | | | |
| | | | | | | | | |

## Tests

- [ ] Invalid output fixture
- [ ] Refusal fixture
- [ ] Bad tool result fixture
- [ ] Unauthorized tool request
- [ ] Bad arguments
- [ ] Confused-deputy case
- [ ] Prompt injection

## Audit Log Evidence

Allowed call:

Blocked call:

## Short Answers

1. Why structured outputs:
2. Schema validation vs authorization:
3. Tool allowlist:
4. Why read-only first:
5. Unauthorized tool request:
6. Audit log fields:
7. Confused-deputy attack:
8. Why tool results are untrusted:

## Evidence

Resource, artifact, or report path:

Commands run (if any):

```powershell

```

Important output or notes:

```text

```

What this proves:

Follow-up:
