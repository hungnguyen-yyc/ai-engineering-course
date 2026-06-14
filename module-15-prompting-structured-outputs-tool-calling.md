# Module 15: Structured Outputs and Secure Tool Calling

## Goal

Use LLMs as typed, permissioned components inside a .NET system.

By the end of this module, you should be able to explain:

- Why structured outputs are safer than free-form text
- How schemas, retries, and validation work together
- What tool calling means
- Why tool allowlists and argument validation are required
- How authorization gates and audit logs reduce risk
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

## Lesson 2: Validation and Retries

Validation checks:

- Required fields exist
- Enum values are allowed
- Numeric ranges are valid
- Evidence is not empty when required
- Unsupported actions are rejected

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

## Lesson 5: Authorization and Audit Logs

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
4. Validate all tool arguments.
5. Log every proposed tool call.
6. Add prompt-injection tests that attempt unauthorized actions.
7. Return a typed final result with warnings.

## Assessment

You pass this module when you can:

- Explain structured output vs free-form text
- Explain why valid JSON still needs validation
- Explain tool allowlists
- Explain argument validation
- Explain authorization gates and audit logs

## Short-Answer Assessment

1. Why are structured outputs useful?
2. Why is schema validation not the same as authorization?
3. What is a tool allowlist?
4. Why should early tools be read-only?
5. What should happen when the model requests an unauthorized tool?
6. What belongs in a tool-call audit log?

## Pass Criteria

Minimum pass:

- Tool workflow runs locally
- Unauthorized tool attempts are blocked
- Argument validation exists
- Audit log records allowed and blocked calls

Strong pass:

- Tests include prompt injection and bad arguments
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
