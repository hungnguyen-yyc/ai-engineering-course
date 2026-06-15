# Module 13: Explainability and Human Review

## Goal

Make AI outputs inspectable, reviewable, and safer to use.

By the end of this module, you should be able to explain:

- Global vs local explanations
- Feature importance and its limits
- Supporting and opposing factors
- Human-in-the-loop review workflows
- Decision logs and auditability
- Why explanations are not proof

## Why This Module Matters

AI systems influence decisions. Users need to understand what the system considered, what it did not consider, and when they should distrust it.

An explanation should help a human review the output. It should not pretend the model is always correct.

## Default Implementation Stack

- C#
- .NET 8 or newer
- Explanation DTOs in a core library
- SQLite or JSON review log
- xUnit for DTO mapping and review rules
- ML.NET feature importance where appropriate

## Lesson 1: Global vs Local Explanations

Global explanation:

```text
Across many predictions, which features tend to matter?
```

Local explanation:

```text
For this specific prediction, what factors supported or opposed the result?
```

Example:

```text
Global: failed login count is usually important.
Local: this event was flagged because failed login count was high and IP reputation was unknown.
```

## Lesson 2: Feature Importance

Feature importance can help answer:

```text
Which inputs influenced model behavior?
```

But it has limits:

- It may not explain causality
- Correlated features can confuse interpretation
- Importance can change by data slice
- It does not prove the prediction is correct

Use feature importance as a debugging tool, not a truth certificate.

## Lesson 3: Explanation DTOs

Design explanations as structured data.

Example:

```csharp
public sealed record AiExplanation(
    string Summary,
    IReadOnlyList<string> SupportingFactors,
    IReadOnlyList<string> OpposingFactors,
    IReadOnlyList<string> Warnings,
    string ModelVersion);
```

This is better than returning an unstructured paragraph because the UI and audit log can use each field separately.

## Lesson 4: Human Review

Human review is useful when:

- The decision has real cost
- Confidence is low
- Inputs are missing
- The user needs accountability
- The AI wants to use a powerful tool

Human review should log:

```text
AI output
Explanation
Reviewer decision
Reviewer notes
Timestamp
Model version
```

## Lesson 5: Explanations Are Not Proof

A model can provide a plausible explanation for a wrong answer. An LLM can produce an explanation that sounds confident but is ungrounded.

Use explanations with:

- Source data
- Metrics
- Review workflows
- Safety gates
- Monitoring

Do not let an explanation replace evaluation.

## Deep Dive: Making AI Reviewable Without Over-Trusting It

Explainability is about helping humans inspect model behavior. It is not a guarantee that the model is right, fair, causal, or safe.

### Lesson 1: Global vs Local Explanations

Global explanations summarize behavior across many predictions. They help you understand broad model tendencies. Local explanations describe one prediction. They help a reviewer inspect a specific case.

Both are useful, but they answer different questions. Global importance might say failed login count usually matters. Local explanation might say this specific alert was flagged because failed login count was high and IP reputation was unknown.

How it breaks: using a global explanation to justify a specific decision can mislead users. The specific case may depend on different factors.

### Lesson 2: Feature Importance

Feature importance is a debugging clue, not causal proof. A feature can be important because it correlates with something else, because of data bias, or because it captures a proxy.

Importance can also change by slice. A feature that matters for enterprise customers may matter less for free customers.

Common misconception: "important" means "should be used for decisions." Some important features may be sensitive, unstable, leaky, or inappropriate.

### Lesson 3: Explanation DTOs

Structured explanations make the UI, audit log, and tests cleaner. Supporting factors, opposing factors, warnings, model version, and source references should be separate fields.

This also prevents the explanation from becoming a persuasive paragraph that hides uncertainty. A structured DTO can show warnings and opposing evidence next to supporting evidence.

How it breaks: unstructured explanation text is hard to test, hard to filter, and easy for users to over-read.

### Lesson 4: Human Review

Human review is a workflow, not just a person looking at a screen. The workflow needs inputs, explanation, evidence, reviewer decision, notes, timestamp, and model version.

Review is most valuable when the system knows when to ask for it: low confidence, missing data, high impact, safety concern, or requested tool action.

How it breaks: if the AI output is shown without enough evidence or logging, the human becomes a rubber stamp instead of a reviewer.

### Lesson 5: Explanations Are Not Proof

An explanation can be plausible and wrong. An LLM can explain a hallucination. A feature-importance chart can make a biased model look scientific.

Use explanations together with evaluation, source evidence, review logs, safety gates, and monitoring. They support trust, but they do not replace proof.

How it breaks: a user accepts a bad prediction because the explanation sounded confident. Explanations should increase inspectability, not remove skepticism.

## Worked Example: Scanner Candidate Explanation

Prediction:

```text
AAPL score: 0.78
```

Explanation:

```text
Supporting factors:
  - Momentum quality is high
  - Weekly trend is aligned
  - Risk/reward is above threshold

Opposing factors:
  - Earnings are within 8 days
  - Option data was partially missing

Warnings:
  - Ranking only; not an order recommendation
```

The warning keeps the product behavior honest.

## Assignment: Build Explanation and Review DTOs

Design a typed explanation and review workflow.

Required behavior:

1. Create DTOs for prediction, explanation, and review.
2. Include supporting factors, opposing factors, warnings, and model version.
3. Store review decisions.
4. Add tests for mapping predictions to explanation DTOs.
5. Add tests proving high-risk outputs require review.
6. Write a sample review log.

## Assessment

You pass this module when you can:

- Explain global vs local explanation
- Explain why explanation is not proof
- Explain your review workflow
- Explain what gets audited
- Explain how warnings reduce misuse

## Short-Answer Assessment

1. What is a global explanation?
2. What is a local explanation?
3. Why can feature importance be misleading?
4. What should be logged during human review?
5. Why should high-risk decisions not rely only on an AI explanation?

## Pass Criteria

Minimum pass:

- Explanation DTO exists
- Review log exists
- Tests cover at least one review rule
- Sample output includes warnings

Strong pass:

- Explanation fields are UI-ready
- Review decisions are auditable
- You can explain how this design applies to both ML and LLM outputs

## Repetition Drill

Classify each item as explanation, evaluation, review, or safety gate:

```text
Precision on test set
Supporting factor: high failed login count
Reviewer approved escalation
Block live trade placement
Grounded answer cites policy
Model version in audit log
```
