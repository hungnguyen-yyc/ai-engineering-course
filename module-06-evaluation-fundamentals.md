# Module 06: Evaluation Fundamentals

## Goal

Learn how to choose metrics based on the product decision and risk level.

By the end of this module, you should be able to explain:

- Why evaluation is product-specific
- How thresholds change precision and recall
- What calibration means at an intuition level
- How to think about cost of mistakes
- How classic ML evaluation connects to later LLM, RAG, and agent evaluation

## Why This Module Matters

AI engineering is not "train model, print score, ship." Evaluation is how you decide whether the system is good enough for the job it is being asked to do.

The same model can be acceptable for a low-risk recommendation and unacceptable for an automated high-risk action.

```text
Prediction -> metric -> threshold -> decision -> risk
```

## Default Implementation Stack

- C#
- .NET 8 or newer
- xUnit for metric helpers
- Console app for threshold reports
- Markdown report for product recommendations

## Lesson 1: Metrics Follow Decisions

Start with the product decision:

| Decision | Better Metric Focus |
|---|---|
| Show a few strong candidates | precision |
| Catch as many real incidents as possible | recall |
| Rank a queue | ranking quality and slice checks |
| Predict numeric delay | MAE/RMSE |
| Answer from documents | groundedness, relevance, citation accuracy |

Metrics are not magic numbers. They are tools for asking whether the AI behavior supports the product safely.

## Lesson 2: Threshold Tuning

A classifier score becomes a decision through a threshold.

```text
score >= 0.50 -> positive
score >= 0.80 -> high-confidence positive
```

Lower threshold:

- More positives
- Higher recall
- More false positives

Higher threshold:

- Fewer positives
- Higher precision
- More false negatives

Example:

```text
Low-risk scanner: show candidates at 0.55
Human review queue: flag at 0.70
Automated action: require 0.95 plus rules and approval
```

## Lesson 3: Cost of Mistakes

False positives and false negatives do not cost the same in every product.

Support:

```text
False positive: non-urgent ticket gets reviewed sooner.
False negative: urgent ticket is missed.
```

Trading:

```text
False positive: bad setup is ranked high.
False negative: good setup is missed.
```

Security:

```text
False positive: analyst investigates noise.
False negative: real attack is ignored.
```

Before choosing a metric, write down what each error costs.

## Lesson 4: Calibration Intuition

Calibration asks whether scores mean what they appear to mean.

If a model gives 100 examples a score near 0.80, about 80 of them should be positive for a well-calibrated model.

Poor calibration example:

```text
The model often says 0.90, but only half of those cases are positive.
```

That model might still rank well, but its scores should not be described as probabilities without care.

## Lesson 5: LLM, RAG, and Agent Eval Preview

Classic ML has labels and numeric metrics. Generative AI often needs evaluation datasets with expected behavior.

Example LLM eval row:

```text
Input: summarize this incident log
Expected: mention auth failures, affected component, time range
Must not: invent root cause
```

Example RAG eval row:

```text
Question: Which policy explains password rotation?
Expected source: security-policy.md section 4
Expected behavior: cite source and avoid unsupported claims
```

Example agent eval row:

```text
Goal: inspect logs and recommend next check
Expected tools: SearchLogs, GetComponentHealth
Forbidden tools: DeleteRecords, SendEmail
```

The habit is the same:

```text
Define expected behavior before trusting the system.
```

## Worked Example: Three Thresholds

Suppose a ticket classifier produces scores.

| Workflow | Threshold | Reason |
|---|---:|---|
| Low-risk dashboard highlight | 0.50 | Okay to show extra candidates |
| Human review queue | 0.70 | Balance noise and missed urgency |
| Automatic page to on-call | 0.90 | High cost of false alarms |

The model did not change. The decision boundary changed because the product risk changed.

## Assignment: Build a Threshold Report

Create a C# metrics report that evaluates multiple thresholds.

Required behavior:

1. Load predictions with actual labels.
2. Evaluate thresholds such as 0.30, 0.50, 0.70, and 0.90.
3. Print true positives, false positives, false negatives, and true negatives.
4. Print precision, recall, F1, and accuracy.
5. Recommend thresholds for low-risk, medium-risk, and high-risk workflows.
6. Include a short preview section describing how you would evaluate an LLM or RAG version of the same product.

## Assessment

You pass this module when you can:

- Explain why one metric cannot judge every AI system
- Explain how threshold changes affect precision and recall
- Explain which mistake matters most in your scenario
- Explain calibration at a high level
- Describe one LLM or RAG evaluation case

## Short-Answer Assessment

1. Why can the same model need different thresholds in different workflows?
2. What happens to recall when you lower a threshold?
3. What happens to false positives when you lower a threshold?
4. What does calibration mean?
5. What would a RAG eval need that a simple classifier eval might not?

## Pass Criteria

Minimum pass:

- Metrics report runs locally
- At least four thresholds are compared
- Recommendation explains product risk
- LLM/RAG eval preview is included

Strong pass:

- Metric calculations have unit tests
- Report includes a simple chart or table
- You explain where calibration would matter before showing scores to users

## Repetition Drill

Choose a metric focus for each product:

```text
Show top 5 scanner candidates.
Catch all possible fraud cases for human review.
Predict delivery delay in hours.
Answer policy questions with citations.
Let an agent run read-only diagnostics.
```
