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

Common regression model families:

| Family | Plain Meaning |
|---|---|
| Linear regression | Weighted numeric baseline |
| Regression tree | Rule-like splits that predict numeric values |
| Random forest regression | Many trees averaged together |
| Gradient-boosted regression | Sequential trees that improve residual errors |

Always compare against a baseline. A baseline might predict the mean value, the median value, or a simple rule-based score.


### Intuition and Failure Modes

Regression predicts a numeric value, but that value does not need to be perfect to be useful. A delivery delay model may be off by an hour and still help prioritize late shipments. A ticket resolution estimate may be noisy and still help forecast workload.

The key question is whether the error is acceptable for the decision. Predicting stock return to the cent is unrealistic. Ranking setups by relative quality may still be useful.

How it breaks: teams sometimes present regression output as exact truth. Treat the output as an estimate, track error, and avoid product language that implies certainty.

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


### Intuition and Failure Modes

MAE is easy to explain: average absolute miss. RMSE punishes large misses more because errors are squared before being averaged.

Use MAE when every unit of error hurts roughly the same. Use RMSE when large misses are especially bad. For example, being wrong by 10 hours on a delivery estimate may be much worse than being wrong by 1 hour ten times.

Common misconception: lower metric is always better for the product. A model with slightly worse MAE but much better behavior on high-risk slices may be the better engineering choice.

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


### Intuition and Failure Modes

Ranking cares about order. If the top 10 items are usually the most useful, the product can improve even when exact scores are not calibrated.

Search, recommendation, triage queues, scanner results, and incident prioritization are often ranking problems. The user usually sees a sorted list, not the raw model objective.

How it breaks: if a score is good for ordering but poorly calibrated, users may misunderstand it as a probability. Label it as a rank score unless you have calibration evidence.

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


### Intuition and Failure Modes

A scoring service is a contract, not just a function that returns a `double`. The response should include enough context to debug and safely use the score.

Include IDs, model version, score, warnings, and optional explanation fields. If a feature is missing or the model version changed, the caller should not have to guess.

How it breaks: naked scores travel through systems without context. Later, no one can tell which model produced the score, which threshold was used, or whether warnings were ignored.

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


### Intuition and Failure Modes

Product wording shapes trust. "The model predicts 0.81" is different from "this will happen." Good AI products explain uncertainty without sounding useless.

Use language like "ranked higher," "estimated risk," "based on available features," and "requires review." This is not legal padding. It is accurate engineering communication.

How it breaks: overconfident text causes users to over-automate. Underconfident text causes users to ignore the system. The goal is calibrated language that matches evidence.

### Worked Numeric Walkthrough: MAE, RMSE, and Ranking

Suppose a model predicts ticket resolution time in hours.

| Ticket | Actual | Predicted | Error | Absolute Error | Squared Error |
|---|---:|---:|---:|---:|---:|
| A | 5 | 6 | +1 | 1 | 1 |
| B | 10 | 12 | +2 | 2 | 4 |
| C | 20 | 10 | -10 | 10 | 100 |

MAE:

```text
(1 + 2 + 10) / 3 = 4.33 hours
```

RMSE:

```text
sqrt((1 + 4 + 100) / 3) = sqrt(35) = 5.92 hours
```

RMSE is larger because the 10-hour miss is expensive.

Ranking view:

| Candidate | Actual Priority | Predicted Score | Useful Rank? |
|---|---:|---:|---|
| A | 90 | 0.72 | yes, top |
| B | 50 | 0.41 | yes, middle |
| C | 20 | 0.10 | yes, bottom |

The score is not the exact priority value, but the order is useful.

C# bridge:

```csharp
public sealed record ScoreResult(
    string CandidateId,
    double Score,
    int Rank,
    string ModelVersion,
    IReadOnlyList<string> Warnings);
```

Check yourself:

```text
When would MAE be easier to explain than RMSE?
When would ranking be more useful than exact numeric prediction?
What warning should appear if a required feature was missing?
```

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

You can use `starter-data/tickets.csv` for `resolution_hours` regression or `starter-data/scanner-snapshots.csv` for `expected_return_pct` regression.

Required behavior:

1. Load a small dataset with numeric labels.
2. Implement a transparent baseline scorer.
3. Train an ML.NET regression model.
4. Split into train, validation, and locked test sets, or explain why a tiny fixture uses a simplified held-out split.
5. Choose model settings using validation data, not locked test data.
6. Compare baseline vs model using MAE and RMSE on held-out data.
7. Report final locked-test MAE/RMSE separately.
8. Return typed score results.
9. Rank candidates by score.
10. Add tests proving sorting order and warning behavior.
11. Write a short report explaining whether exact prediction or ranking is the real product need.

## Assessment

You pass this module when you can:

- Explain regression in plain language
- Explain your baseline
- Explain MAE vs RMSE
- Explain whether the model beats the baseline
- Explain which held-out data was used for evaluation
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
- Baseline scorer and ML.NET regression model are both evaluated
- MAE and RMSE are reported on held-out data, with locked-test metrics separated from validation metrics
- Tests verify ranking behavior
- Report explains whether the model beats the baseline and whether ranking is the real product need

Strong pass:

- You compare multiple regression trainers or feature sets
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
