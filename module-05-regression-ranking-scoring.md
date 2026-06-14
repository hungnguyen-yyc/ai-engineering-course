# Module 05: Regression, Ranking, and Scoring

## Goal

Learn how to predict numeric values and turn model scores into ranked decisions.

By the end of this module, you should be able to explain:

- What regression predicts
- Why ranking can be more useful than exact prediction
- What MAE and RMSE measure
- How score thresholds differ from rank ordering
- How to describe uncertainty without pretending the model is certain

## Why This Module Matters

Many useful AI systems do not need a yes/no answer. They need a score.

```text
Estimated delivery delay in hours
Expected customer churn risk
Predicted ticket resolution time
Estimated setup quality score
```

In products, the score often becomes a ranking:

```text
Show the top 10 most urgent tickets.
Rank scanner candidates by follow-through probability.
Prioritize logs most likely to indicate a real incident.
```

## Default Implementation Stack

- C#
- .NET 8 or newer
- ML.NET regression where appropriate
- ASP.NET Core or class library for a scoring service
- xUnit for ranking and threshold behavior

## Lesson 1: Regression

Regression predicts a number.

Examples:

| Problem | Predicted Value |
|---|---:|
| Delivery | delay in hours |
| Support | time to resolution |
| Trading | expected return or risk-adjusted score |
| Operations | incident severity score |

The exact number may be imperfect, but it can still be useful if it orders candidates well.

## Lesson 2: MAE and RMSE

MAE means mean absolute error.

```text
Average size of the mistake.
```

RMSE means root mean squared error.

```text
A mistake metric that penalizes large errors more strongly.
```

Example:

```text
Actual:    5, 10, 20
Predicted: 6, 12, 10
Errors:    1,  2, 10
```

MAE treats the errors as 1, 2, and 10. RMSE makes the error of 10 hurt more.

Use MAE when you want an easy-to-explain average error. Use RMSE when large misses are especially costly.

## Lesson 3: Ranking

Ranking asks:

```text
Which items should come first?
```

A model can be bad at predicting the exact value but still good at ranking.

Example:

| Candidate | Actual Quality | Predicted Score |
|---|---:|---:|
| A | 90 | 0.72 |
| B | 50 | 0.41 |
| C | 20 | 0.10 |

The scores are not exact quality values, but the order is useful.

For many AI products, ranking is the real output:

- Queue order
- Search results
- Recommended candidates
- Investigation priority
- Scanner sorting

## Lesson 4: Scoring Services

A scoring service should produce a typed result.

Example:

```csharp
public sealed record CandidateScore(
    string CandidateId,
    double Score,
    string ModelVersion,
    IReadOnlyList<string> Warnings);
```

Good score responses include:

- Candidate ID
- Score
- Model or rules version
- Warnings
- Optional explanation fields

Avoid returning only a naked number. A naked number loses context.

## Lesson 5: Uncertainty Language

Do not write product text like:

```text
This setup will succeed.
```

Prefer:

```text
This setup is ranked higher than similar candidates based on the current model.
```

Or:

```text
The model estimates elevated risk. Human review is still required.
```

AI engineering requires honest language because model outputs are probabilistic and context-dependent.

## Worked Example: Ranking Scanner Candidates

Input:

```text
Symbol=AAPL
MomentumQuality=0.82
RiskRewardRatio=2.1
WeeklyAligned=true
EarningsRisk=false
```

Model output:

```text
Score=0.78
```

Product behavior:

```text
Sort candidates by score descending.
Show warning if earnings risk is true.
Do not place orders.
```

This is safer than using the score as an automatic trading decision.

## Assignment: Build a Scoring and Ranking Service

Build a .NET service that predicts a numeric score and ranks items.

Required behavior:

1. Load a small dataset with numeric labels or hand-built scores.
2. Train a regression model or implement a transparent scoring baseline.
3. Return typed score results.
4. Rank candidates by score.
5. Report MAE and RMSE if using regression.
6. Add tests proving sorting order and warning behavior.
7. Write a short report explaining whether exact prediction or ranking is the real product need.

## Assessment

You pass this module when you can:

- Explain regression in plain language
- Explain MAE vs RMSE
- Explain why ranking can be enough
- Explain how your service handles warnings
- Explain why score text should avoid certainty

## Short-Answer Assessment

1. What does regression predict?
2. Why does RMSE punish large errors more than MAE?
3. Give one example where ranking matters more than exact prediction.
4. Why should a score response include model version?
5. What is dangerous about saying "the AI knows this is correct"?

## Pass Criteria

Minimum pass:

- Scoring service runs locally
- Candidates are sorted by score
- Tests verify ranking behavior
- Report explains MAE/RMSE or explains the transparent scoring baseline

Strong pass:

- You compare a baseline scorer against an ML.NET model
- You include warnings and version metadata
- You explain how the score would be used safely in a product

## Repetition Drill

For each scenario, choose classification, regression, or ranking:

```text
Predict whether a ticket is urgent.
Predict expected delay in hours.
Sort support tickets by likely severity.
Predict whether Target1 hits before StopLoss.
Rank scanner candidates by estimated opportunity quality.
Predict expected hold duration in days.
```
