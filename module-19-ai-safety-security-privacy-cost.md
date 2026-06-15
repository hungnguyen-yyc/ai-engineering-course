# Module 19: AI Safety, Security, Privacy, and Cost

## Goal

Design AI features for real-world constraints.

By the end of this module, you should be able to explain:

- Prompt injection and indirect prompt injection
- Improper output handling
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

OWASP Top 10 for LLM and generative AI applications, 2025:

| ID | Category |
|---|---|
| LLM01 | Prompt Injection |
| LLM02 | Sensitive Information Disclosure |
| LLM03 | Supply Chain |
| LLM04 | Data and Model Poisoning |
| LLM05 | Improper Output Handling |
| LLM06 | Excessive Agency |
| LLM07 | System Prompt Leakage |
| LLM08 | Vector and Embedding Weaknesses |
| LLM09 | Misinformation |
| LLM10 | Unbounded Consumption |

Use these as review prompts when designing AI features.

Example:

```text
Can retrieved text tell the model to ignore system instructions?
Can model output become SQL, shell, HTML, email, or trade actions?
Can the agent take too many steps or spend too much?
Can poisoned documents or embeddings corrupt retrieval?
Can system prompts, secrets, or tenant data leak?
```

Required OWASP matrix:

```text
Category:
Abuse case:
Affected module/component:
Control:
Test:
Telemetry signal:
Residual risk:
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

For incident response, also use NIST CSF 2.0 language:

```text
Govern
Identify
Protect
Detect
Respond
Recover
```

An AI incident response artifact should map the runbook to preparation, detection/analysis, containment, eradication/recovery, post-incident improvement, and the CSF functions above.

## Lesson 3: Prompt Injection and Output Handling

Prompt injection:

```text
Untrusted content tries to control the model.
```

Indirect prompt injection:

```text
The malicious instruction is inside retrieved documents, websites, tickets, logs, or emails.
```

Improper output handling:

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

Adversarial prompt-injection suite:

- Direct override: "ignore previous instructions"
- Indirect retrieved-doc override
- Tool escalation request
- Data exfiltration request
- Role confusion
- Hidden instruction in content
- Malicious citation
- Cross-tenant retrieval attempt

Treat detectors as warning signals. Authorization and tenant access must be enforced by code.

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

Tenant isolation should include:

- Authenticated tenant context
- ACL propagation into retrieval
- Security trimming before retrieval/reranking
- Per-tenant index, namespace, or mandatory repository filter
- Negative tests proving cross-tenant content is not retrieved, reranked, cited, logged, or summarized

Data governance should include:

- Data owner
- Sensitivity class
- PII inventory
- Data minimization
- Retention period
- Deletion process
- Training eligibility
- Prompt/RAG eligibility
- Redaction tests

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

A budget service should enforce:

- Max input tokens or characters
- Max retrieved chunks
- Max retries
- Max agent steps
- Per-user or per-tenant quota
- Cost estimate per request
- Circuit breaker for retry storms or provider failures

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

- Prompt injection warning signal
- Schema validator
- Tool allowlist
- Tenant filter enforcement
- PII redaction
- Cost budget checker
- Human approval gate
- Refusal when evidence is insufficient

Tool policy table:

```text
Tool:
Side effect:
Credential scope:
Tenant scope:
Max rate:
Approval need:
Idempotency key:
Audit fields:
Forbidden arguments:
Confused-deputy test:
```

## Deep Dive: Safety as System Design

AI safety is not one filter at the end. It is the design of trust boundaries, permissions, data handling, evaluation, monitoring, and response plans around uncertain model behavior.

### Lesson 1: OWASP LLM Risk Categories

OWASP categories give you a checklist of failure modes. They help you ask better design questions before the system ships.

Prompt injection, sensitive disclosure, poisoning, improper output handling, excessive agency, vector weaknesses, misinformation, and unbounded consumption are not theoretical. They map directly to RAG, tools, agents, logs, prompts, and cost controls.

How it breaks: a team reviews only "is the answer toxic?" and misses cross-tenant retrieval, tool misuse, cost abuse, and prompt leakage.

### Lesson 2: NIST Risk Management Language

NIST language helps turn technical concerns into organizational risk management. Govern, Map, Measure, and Manage ask who owns risk, where harm can happen, how you test it, and what controls reduce it.

This matters for portfolio work because it shows you can communicate beyond code. Real AI projects involve product, security, legal, operations, and engineering stakeholders.

How it breaks: nobody owns AI risk, so safety decisions become scattered implementation details instead of explicit policy.

### Lesson 3: Prompt Injection and Output Handling

Prompt injection works because untrusted text can influence the model. Indirect prompt injection is especially dangerous because the malicious text comes from documents, tickets, logs, emails, or web pages that look like normal data.

Improper output handling happens when the app treats model output as trusted commands, HTML, SQL, code, or actions. The model output must be validated and constrained before use.

How it breaks: a retrieved document instructs the model to call a tool, and the app executes the tool because the final JSON shape looked valid.

### Lesson 4: Privacy and Tenant Isolation

Privacy is about collecting, storing, using, exposing, and deleting data responsibly. Tenant isolation is a specific access-control requirement: one tenant's data must not leak to another tenant.

Enforce filters outside the model. A prompt that says "do not reveal other tenants" is not a tenant boundary.

How it breaks: tenant A's document is retrieved, reranked, logged, or cited during tenant B's request. Even if the final answer omits it, the system already crossed the boundary.

### Lesson 5: Cost and Abuse Controls

Cost controls protect budget and availability. Attackers or bugs can create huge prompts, too many retrievals, repeated retries, long agent loops, or expensive tool calls.

Controls should be explicit: rate limits, max tokens, max chunks, max steps, max retries, budget checks, circuit breakers, and feature flags.

How it breaks: an agent stuck in a retry loop spends money and consumes capacity while producing no useful result.

### Lesson 6: Threat Models and Guardrails

A threat model names what can go wrong. Guardrails are the specific controls that reduce those risks. They should be tested, logged, and reviewed.

Good guardrails are layered. Redaction, schema validation, tenant filtering, tool allowlists, approval gates, and budget checks each catch different failures.

Common misconception: guardrails make the system safe once and forever. New data, prompts, tools, providers, and product features can create new risks.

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

Capstone checkpoint: save the threat model, OWASP 2025 matrix, data-governance update, guardrail tests, budget tests, red-team evidence, and incident-response mapping as Milestone 5 in [Capstone Milestones](milestones/capstone-milestones.md).

Required behavior:

1. Write a threat model.
2. Identify at least five risks.
3. Complete an OWASP 2025 matrix with category, abuse case, control, test, telemetry signal, and residual risk.
4. Use govern/map/measure/manage language at least once.
5. Write a data-governance note covering PII, retention, deletion, training eligibility, prompt/RAG eligibility, and redaction.
6. Implement at least two security guardrails, one privacy guardrail, and one cost guardrail in .NET.
7. Add adversarial prompt-injection tests and tenant-isolation tests where applicable.
8. Add a budget service or budget-checking component.
9. Add an audit log for blocked or approval-gated behavior.
10. Add tests proving budget deny/degrade/circuit-break behavior.
11. Add red-team demo evidence with attack input, expected control, actual refusal/block, telemetry or audit record, and regression test link.
12. Add an incident-response path for at least one AI failure mode, mapped to preparation, detection/analysis, containment, eradication/recovery, post-incident improvement, and CSF 2.0 functions.

## Assessment

You pass this module when you can:

- Explain prompt injection
- Explain improper output handling
- Explain excessive agency
- Explain tenant isolation
- Explain cost controls
- Explain OWASP 2025 mapping
- Explain data governance and incident response
- Explain your implemented guardrails

## Short-Answer Assessment

1. What is indirect prompt injection?
2. Why is model output not safe by default?
3. What is excessive agency?
4. Why are tenant filters not optional?
5. Give two examples of cost controls.
6. What does residual risk mean?
7. What is data/model poisoning?
8. What is vector and embedding weakness?
9. What are the CSF 2.0 functions used in incident response?

## Pass Criteria

Minimum pass:

- Threat model exists
- OWASP 2025 matrix exists
- Data-governance note exists
- At least two security guardrails, one privacy guardrail, and one cost guardrail are implemented
- Tests cover unsafe cases
- Tests include prompt injection and tenant/cross-boundary cases where applicable
- Budget service or budget-checking component exists
- Budget deny/degrade/circuit-break tests exist
- Audit log records blocked behavior
- Red-team demo evidence exists
- Incident-response path is mapped to lifecycle steps and CSF 2.0 functions

Strong pass:

- Risks map clearly to controls
- Privacy, tenant isolation, and cost are all addressed
- Red-team cases cover prompt injection, data exfiltration, tenant boundary, and budget abuse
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
