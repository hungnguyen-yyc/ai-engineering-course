# Module 06: Evaluation Fundamentals

## Goal

Learn how to choose metrics based on the product decision and risk level.

By the end of this module, you should be able to explain:

- Why evaluation is product-specific
- How thresholds change precision and recall
- What calibration means at an intuition level
- Why validation data and locked test data serve different jobs
- Why small eval sets need humility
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


### Intuition and Failure Modes

Start by naming the decision. Are you sorting a dashboard, alerting a human, blocking a transaction, placing a trade, or answering from documents? The risk level determines the metric focus.

Metrics are tools, not trophies. A high score on the wrong metric can create a bad product. For example, high accuracy is not helpful if all urgent tickets are missed.

Practical habit: write the product decision and the cost of each error before choosing metrics.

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

Choose thresholds on validation data, not on the locked final test set.

```text
Training data: model learns
Validation data: choose threshold and compare variants
Locked test data: final report after choices are made
```


### Intuition and Failure Modes

Thresholds convert scores into actions. Lower thresholds catch more positives but create more false alarms. Higher thresholds reduce false alarms but miss more positives.

Use validation data to choose thresholds because threshold choice is a design decision. Keep the locked test set for the final report after choices are made.

How it breaks: if you tune thresholds on the test set, the test result becomes optimistic. The model may disappoint when it sees new data.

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


### Intuition and Failure Modes

False positives and false negatives are product events. Their cost depends on the workflow.

In a low-risk dashboard, a false positive may only waste attention. In a live trading workflow, a false positive may trigger financial risk. In security, a false negative may let an attack continue.

Useful exercise: for every model, write "a false positive causes..." and "a false negative causes..." in plain language. That usually clarifies the metric.

## Lesson 4: Calibration Intuition

Calibration asks whether scores mean what they appear to mean.

If a model gives 100 examples a score near 0.80, about 80 of them should be positive for a well-calibrated model.

Poor calibration example:

```text
The model often says 0.90, but only half of those cases are positive.
```

That model might still rank well, but its scores should not be described as probabilities without care.

Brier score is one way to measure probability calibration for binary predictions. You do not need to optimize it in this first evaluation module, but you should know why calibrated scores matter before showing probability-like numbers to users.


### Intuition and Failure Modes

Calibration asks whether scores behave like probabilities. If a system says 0.80, that should mean roughly 80 out of 100 similar cases are positive.

A model can rank well but be poorly calibrated. That means high scores are useful for ordering, but not safe to describe as literal probabilities.

How it breaks: users treat an uncalibrated 0.90 as "90 percent guaranteed." If calibration is not measured, prefer language like "high model score" instead of "90 percent chance."

## Lesson 5: Metric Stability

Metrics from tiny datasets can swing wildly.

Example:

```text
If there are only 5 positive examples, one missed positive changes recall by 20 percentage points.
```

When possible, report:

- Number of examples
- Number of positive examples
- Number of negative examples
- Slice sizes
- Whether metrics are stable enough to trust

For mature projects, use confidence intervals or bootstrap ranges to show uncertainty around metrics.


### Intuition and Failure Modes

Metrics need enough examples to be meaningful. A recall score based on 5 positives is fragile. One different example can change the story.

Always report support counts with metrics. If slice sizes are small, say so. A humble metric report is better than a confident but unstable claim.

How it breaks: a team celebrates a 100 percent score on a tiny slice, ships the model, and later learns the slice had only three examples.

## Lesson 6: LLM, RAG, and Agent Eval Preview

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


### Intuition and Failure Modes

Generative systems still need expected behavior. The format changes, but the habit does not. You define inputs, expected claims, forbidden claims, sources, refusal behavior, tool restrictions, and pass/fail rules.

For RAG, evaluation asks whether the right evidence was retrieved and whether the final answer stayed grounded. For agents, evaluation asks whether the workflow chose safe tools, stopped appropriately, and produced a trace.

Common misconception: subjective outputs cannot be evaluated. They can, but you need clear rubrics, examples, and repeatable checks.

### Worked Threshold Walkthrough

Suppose validation data has 10 examples sorted by model score.

| Item | Score | Actually urgent |
|---|---:|---|
| A | 0.95 | yes |
| B | 0.88 | no |
| C | 0.81 | yes |
| D | 0.74 | yes |
| E | 0.68 | no |
| F | 0.61 | yes |
| G | 0.55 | no |
| H | 0.40 | no |
| I | 0.30 | yes |
| J | 0.10 | no |

At threshold `0.80`, predicted positives are A, B, C.

```text
TP = 2
FP = 1
FN = 3
Precision = 2 / 3 = 0.67
Recall = 2 / 5 = 0.40
```

At threshold `0.60`, predicted positives are A, B, C, D, E, F.

```text
TP = 4
FP = 2
FN = 1
Precision = 4 / 6 = 0.67
Recall = 4 / 5 = 0.80
```

Visual intuition:

```text
higher threshold -> fewer alerts -> usually higher precision, lower recall
lower threshold  -> more alerts  -> usually higher recall, lower precision
```

C# bridge:

```csharp
public sealed record ThresholdReportRow(
    double Threshold,
    int TruePositive,
    int FalsePositive,
    int FalseNegative,
    double Precision,
    double Recall,
    string RecommendedWorkflow);
```

Check yourself:

```text
Which threshold would you choose for a low-risk dashboard?
Which threshold would you choose before an automated action?
Why should these choices use validation data instead of locked test data?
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

You can derive a tiny prediction file from `starter-data/tickets.csv` by using `escalated_within_24h` as the label and hand-written scores for the first pass. Later, replace hand-written scores with model outputs from Module 4.

Required behavior:

1. Load predictions with actual labels.
2. Separate validation predictions from locked test predictions.
3. Evaluate thresholds such as 0.30, 0.50, 0.70, and 0.90 on validation data.
4. Choose recommended thresholds using validation data.
5. Report final metrics on locked test data without changing the threshold afterward.
6. Print true positives, false positives, false negatives, and true negatives.
7. Print precision, recall, F1, accuracy, class balance, and sample counts.
8. Add calibration notes or Brier score if practical.
9. Include a short preview section describing how you would evaluate an LLM or RAG version of the same product.

## Assessment

You pass this module when you can:

- Explain why one metric cannot judge every AI system
- Explain how threshold changes affect precision and recall
- Explain why the test set should be locked
- Explain which mistake matters most in your scenario
- Explain calibration at a high level
- Explain why tiny eval sets are unstable
- Describe one LLM or RAG evaluation case

## Short-Answer Assessment

1. Why can the same model need different thresholds in different workflows?
2. What happens to recall when you lower a threshold?
3. What happens to false positives when you lower a threshold?
4. What does calibration mean?
5. What would a RAG eval need that a simple classifier eval might not?
6. Why should threshold selection happen on validation data?
7. Why should reports include sample counts?

## Pass Criteria

Minimum pass:

- Metrics report runs locally
- At least four thresholds are compared
- Thresholds are selected on validation data
- Locked test metrics are reported separately
- Recommendation explains product risk
- Sample counts and class balance are shown
- LLM/RAG eval preview is included

Strong pass:

- Metric calculations have unit tests
- Report includes a simple chart or table
- Report includes calibration notes, Brier score, or confidence/bootstrapped ranges where practical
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
