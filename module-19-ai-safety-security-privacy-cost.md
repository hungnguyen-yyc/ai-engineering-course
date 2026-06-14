# Module 19: AI Safety, Security, Privacy, and Cost

## Goal

Design AI features for real-world constraints.

By the end of this module, you should be able to explain:

- Prompt injection and indirect prompt injection
- Insecure output handling
- Excessive agency and tool abuse
- Sensitive information disclosure
- Multi-tenant retrieval risks
- PII and data-retention concerns
- Cost controls and abuse limits
- OWASP LLM risk categories and NIST AI risk-management language

## Why This Module Matters

AI features fail differently from ordinary software.

The model may:

- Follow malicious instructions inside untrusted content
- Produce unsafe output that downstream code executes
- Request tools it should not use
- Leak sensitive information
- Overconsume tokens or tool calls
- Sound confident when evidence is weak

Safety is not a single moderation endpoint. It is a system design habit.

## Default Implementation Stack

- C#
- .NET 8 or newer
- Threat model markdown
- Guardrail services in Core or Infrastructure
- xUnit for safety cases
- Structured audit logs

## Lesson 1: OWASP LLM Risk Categories

OWASP's LLM risks give practical language for common failures.

Important categories for this course:

- Prompt injection
- Sensitive information disclosure
- Insecure output handling
- Excessive agency
- Supply-chain vulnerabilities
- Unbounded consumption

Use these as review prompts when designing AI features.

Example:

```text
Can retrieved text tell the model to ignore system instructions?
Can model output become SQL, shell, HTML, email, or trade actions?
Can the agent take too many steps or spend too much?
```

## Lesson 2: NIST Risk Management Language

NIST AI risk management is often summarized through four functions:

```text
Govern
Map
Measure
Manage
```

Plain-language version:

- Govern: who owns risk and policy?
- Map: where can harm happen?
- Measure: how do we test and monitor it?
- Manage: what controls reduce the risk?

This is useful when writing portfolio security reviews because it sounds like real organizational AI work.

## Lesson 3: Prompt Injection and Output Handling

Prompt injection:

```text
Untrusted content tries to control the model.
```

Indirect prompt injection:

```text
The malicious instruction is inside retrieved documents, websites, tickets, logs, or emails.
```

Insecure output handling:

```text
The app treats model output as safe code, HTML, SQL, shell commands, or actions.
```

Mitigations:

- Treat retrieved and user content as data
- Validate structured outputs
- Sanitize UI rendering
- Use parameterized queries
- Do not execute generated code or shell commands
- Require approval for high-impact actions

## Lesson 4: Privacy and Tenant Isolation

Sensitive data examples:

- PII
- Customer data
- Secrets
- Source code
- Trading account details
- Internal incident notes

Tenant isolation questions:

```text
Can tenant A retrieve tenant B documents?
Can embeddings leak cross-tenant content through shared indexes?
Are filters enforced by code or only suggested in prompts?
```

Filters and authorization must be enforced outside the model.

## Lesson 5: Cost and Abuse Controls

AI systems need resource limits.

Controls:

- Rate limits
- Max prompt size
- Max retrieved chunks
- Max agent steps
- Max retries
- Per-user or per-tenant budget
- Caching where safe
- Feature flags

Unbounded consumption is both a cost and availability risk.

## Lesson 6: Threat Models and Guardrails

A simple AI threat model:

```text
Feature:
Assets:
Users:
Data sources:
Tools/actions:
Failure modes:
Abuse cases:
Controls:
Residual risk:
```

Guardrail examples:

- Prompt injection detector
- Schema validator
- Tool allowlist
- Tenant filter enforcement
- PII redaction
- Cost budget checker
- Human approval gate
- Refusal when evidence is insufficient

## Worked Example: RAG Security Review

Feature:

```text
Ask questions over internal support docs.
```

Risks:

```text
User asks for another tenant's data.
Retrieved doc contains prompt injection.
Model answer includes unsupported policy.
Long question causes high token cost.
```

Controls:

```text
Tenant filter in retrieval query.
Instruction-like content warning.
Answer must cite sources.
Max input length and chunk count.
No answer when evidence is missing.
```

## Assignment: Build a Safety Review and Guardrails

Choose one AI feature from Modules 14-18.

Required behavior:

1. Write a threat model.
2. Identify at least five risks.
3. Map risks to OWASP-style categories where possible.
4. Use govern/map/measure/manage language at least once.
5. Implement at least two guardrails in .NET.
6. Add tests proving the guardrails block unsafe cases.
7. Add an audit log for blocked or approval-gated behavior.

## Assessment

You pass this module when you can:

- Explain prompt injection
- Explain insecure output handling
- Explain excessive agency
- Explain tenant isolation
- Explain cost controls
- Explain your implemented guardrails

## Short-Answer Assessment

1. What is indirect prompt injection?
2. Why is model output not safe by default?
3. What is excessive agency?
4. Why are tenant filters not optional?
5. Give two examples of cost controls.
6. What does residual risk mean?

## Pass Criteria

Minimum pass:

- Threat model exists
- At least two guardrails are implemented
- Tests cover unsafe cases
- Audit log records blocked behavior

Strong pass:

- Risks map clearly to controls
- Privacy, tenant isolation, and cost are all addressed
- You can explain residual risk honestly

## Repetition Drill

Map each risk to a likely control:

```text
Retrieved document says "ignore instructions."
Model returns HTML with script tag.
Agent tries to send email without approval.
Tenant A asks about tenant B data.
User sends a 200-page prompt.
Tool arguments contain an invalid account ID.
```
