# Module 15: Structured Outputs and Secure Tool Calling

## Goal

Use LLMs as typed, permissioned components inside a .NET system.

By the end of this module, you should be able to explain:

- Why structured outputs are safer than free-form text
- How schemas, retries, and validation work together
- Why schema versioning, refusal objects, and bad-output fixtures matter
- What tool calling means
- Why tool allowlists and argument validation are required
- How authorization gates and audit logs reduce risk
- Why tool results are also untrusted input
- Why prompt instructions are not security controls by themselves

## Why This Module Matters

LLMs become much more useful when they can produce structured data or request tools. They also become more dangerous if the app blindly trusts those outputs.

The safe pattern:

```text
Model proposes
Code validates
Policy authorizes
Tool executes
Audit records
```

## Default Implementation Stack

- C#
- .NET 8 or newer
- `Microsoft.Extensions.AI` concepts
- JSON schema or typed DTO validation
- xUnit for tool misuse tests
- Structured audit log

## Lesson 1: Structured Outputs

Free-form output:

```text
Looks medium risk. Maybe escalate.
```

Structured output:

```json
{
  "riskLevel": "medium",
  "recommendedAction": "human_review",
  "evidence": ["payment failures", "enterprise customer"],
  "confidence": 0.72
}
```

Structured output is easier to validate, test, store, and display.

Important rule:

```text
Valid JSON is not the same as safe JSON.
```

You still need schema validation and product rules.

Use versioned schemas or DTOs:

```json
{
  "schemaVersion": "ticket-risk-v1",
  "riskLevel": "medium",
  "recommendedAction": "human_review"
}
```

Also define refusal or cannot-answer objects so failure has a valid shape:

```json
{
  "schemaVersion": "ticket-risk-v1",
  "status": "refused",
  "reason": "Insufficient evidence"
}
```

## Lesson 2: Validation and Retries

Validation checks:

- Required fields exist
- Enum values are allowed
- Numeric ranges are valid
- Evidence is not empty when required
- Unsupported actions are rejected
- Nullability is intentional
- Schema version is supported

Retry pattern:

```text
Ask model for structured output.
Validate.
If invalid, retry once with validation errors.
If still invalid, fail safely.
```

Never loop forever. Retries have cost and latency.

## Lesson 3: Tool Calling

Tool calling lets a model request an application function.

Example tools:

```text
SearchTickets(query)
GetTicket(ticketId)
CreateReviewNote(ticketId, note)
```

Dangerous tools:

```text
DeleteTicket(ticketId)
SendEmail(to, body)
PlaceLiveTrade(symbol, quantity)
```

For early AI engineering, prefer read-only tools first.

## Lesson 4: Tool Allowlists and Arguments

The app decides which tools exist. The model does not get arbitrary system access.

Tool allowlist:

```text
Allowed: SearchTickets, GetTicket
Blocked: DeleteTicket, SendEmail
```

Argument validation:

```text
ticketId must match existing ticket
date range cannot exceed 30 days
query length must be below limit
tenantId must match authenticated user
```

Do not pass model-generated arguments directly to databases, shells, email systems, or trading systems.

Tool results should also be treated as untrusted. A search result, ticket body, web page, or retrieved document can contain malicious instructions or invalid data.

## Lesson 5: Tool Policy Table

Every tool should have a policy row.

| Field | Example |
|---|---|
| Tool | `SearchTickets` |
| Side effect | read-only |
| Credential scope | current user or service read-only |
| Tenant scope | current tenant only |
| Max rate | 20 calls per workflow |
| Approval need | none for read-only |
| Idempotency key | required for write tools |
| Forbidden arguments | cross-tenant IDs, shell commands |
| Audit fields | user, tenant, model, arguments, result summary, policy decision |

Complete mediation means every tool call is checked every time. Do not validate only once at the beginning of a workflow.

Confused-deputy risk:

```text
The model or user tricks a more privileged tool into using access the user should not have.
```

Mitigation:

```text
Use user-scoped credentials, tenant checks, downstream authorization, and read-only scopes by default.
```

## Lesson 6: Authorization and Audit Logs

Even if a tool is allowed, the current user or workflow may not be authorized to use it.

Authorization examples:

```text
User can read tickets in their tenant only.
Agent can create draft review notes but cannot send them.
Trading assistant can simulate orders but cannot place live orders.
```

Audit log:

```text
Who requested tool call?
Which model proposed it?
Which arguments were supplied?
Was it allowed or blocked?
What result was returned?
```

## Worked Example: Safe Ticket Tool Workflow

User asks:

```text
Find billing tickets that look risky and draft review notes.
```

Allowed tools:

```text
SearchTickets
GetTicket
CreateDraftReviewNote
```

Blocked tools:

```text
SendCustomerEmail
CloseTicket
DeleteTicket
```

The model may propose a draft note. A human or separate policy gate decides whether anything is sent.

## Assignment: Build a Secure Tool-Calling Workflow

Build a .NET workflow where the model can request tools through typed objects.

Required behavior:

1. Define at least three tools.
2. Make at least one tool read-only.
3. Make at least one tool blocked or approval-gated.
4. Define a versioned output schema and refusal shape.
5. Validate all tool arguments and tool results.
6. Create a tool policy table.
7. Enforce user/tenant scope at the tool boundary.
8. Use idempotency keys for side-effecting tools.
9. Log every proposed tool call with schema version, model version, validation errors, and policy decision.
10. Add prompt-injection and confused-deputy tests that attempt unauthorized actions.
11. Return a typed final result with warnings.

## Assessment

You pass this module when you can:

- Explain structured output vs free-form text
- Explain why valid JSON still needs validation
- Explain schema versioning and refusal objects
- Explain tool allowlists
- Explain argument validation
- Explain tool-result validation
- Explain authorization gates and audit logs

## Short-Answer Assessment

1. Why are structured outputs useful?
2. Why is schema validation not the same as authorization?
3. What is a tool allowlist?
4. Why should early tools be read-only?
5. What should happen when the model requests an unauthorized tool?
6. What belongs in a tool-call audit log?
7. What is a confused-deputy attack?
8. Why should tool results be treated as untrusted?

## Pass Criteria

Minimum pass:

- Tool workflow runs locally
- Unauthorized tool attempts are blocked
- Argument validation exists
- Versioned schema and refusal object exist
- Tool policy table exists
- Tool results are validated or summarized through a safe boundary
- Audit log records allowed and blocked calls

Strong pass:

- Tests include prompt injection and bad arguments
- Tests include confused-deputy and bad tool-result cases
- Approval-gated tool path is implemented
- Final result includes warnings and evidence

## Repetition Drill

Classify each as model responsibility, code responsibility, or human/policy responsibility:

```text
Suggest a search query
Validate ticket ID format
Authorize tenant access
Execute database query
Approve customer email
Return final typed summary
Block live trade placement
```
