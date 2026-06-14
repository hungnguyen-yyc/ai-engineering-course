# Module 09: Time-Based Validation and Backtesting

## Goal

Evaluate models honestly when time order matters.

By the end of this module, you should be able to explain:

- Why random train/test splits can be dangerous for time-dependent data
- What event-time validation means
- How walk-forward validation works
- The difference between model evaluation and backtesting
- How leakage appears in temporal features, labels, and splits

## Why This Module Matters

Time changes everything.

If you train on future records and test on past records, your evaluation is dishonest. This matters for trading, monitoring, operations, customer behavior, fraud, and any workflow where patterns shift over time.

The central rule:

```text
Training data must come before evaluation data.
```

## Default Implementation Stack

- C#
- .NET 8 or newer
- xUnit for split and leakage tests
- Console app for walk-forward reports
- ML.NET model from prior modules when useful

## Lesson 1: Why Random Splits Fail

Random split:

```text
Mix all rows randomly.
Train on 80%.
Test on 20%.
```

This can be fine for stable, non-temporal examples. It is risky when future patterns leak into training.

Trading example:

```text
Training includes 2026 market behavior.
Testing includes 2024 examples.
```

That does not simulate reality. In reality, 2026 was not known in 2024.

## Lesson 2: Event Time

Event time is the timestamp that determines when the information became available.

Examples:

| Domain | Event Time |
|---|---|
| Support | ticket creation time |
| Logs | event observed time |
| Trading | scan timestamp |
| RAG | document effective date or ingestion time |

Do not rely blindly on file modified time or database insert time. Use the timestamp that matches the product decision.

## Lesson 3: Walk-Forward Validation

Walk-forward validation repeatedly trains on the past and evaluates on the future.

Example:

```text
Train: Jan-Feb
Test:  Mar

Train: Jan-Mar
Test:  Apr

Train: Jan-Apr
Test:  May
```

This is closer to how the model would be used after deployment.

## Lesson 4: Backtesting vs Model Evaluation

Model evaluation asks:

```text
Were predictions accurate?
```

Backtesting asks:

```text
If the product made decisions using those predictions, what would have happened?
```

Trading example:

Model evaluation:

```text
Precision for Target1HitBeforeStopWithin10Days.
```

Backtest:

```text
Simulated entries, exits, slippage, position sizing, drawdown, and rules.
```

Do not call a classifier metric a full trading backtest. It is only one piece.

## Lesson 5: Temporal Leakage

Temporal leakage can happen through:

- Features computed using future records
- Labels that overlap with training windows
- Normalization using future statistics
- Random splits across time
- Selecting thresholds after looking at future test periods

Example:

```text
Feature: average error rate for the full day
Prediction time: 9:30 AM
Problem: the full day includes future events
```

Safe replacement:

```text
Average error rate from midnight through 9:30 AM.
```

## Worked Example: Walk-Forward Ticket Evaluation

Dataset:

```text
January tickets
February tickets
March tickets
April tickets
```

Evaluation:

```text
Train January, test February.
Train January-February, test March.
Train January-March, test April.
```

Report:

```text
February precision: 0.71
March precision: 0.65
April precision: 0.52
```

The April drop may signal drift, seasonality, or a product change.

## Assignment: Build a Walk-Forward Evaluator

Create a C# evaluator for time-ordered data.

Use `starter-data/scanner-snapshots.csv` or timestamped rows derived from `starter-data/tickets.csv` for the first tiny evaluator.

Required behavior:

1. Load records with event timestamps.
2. Sort by event time.
3. Create at least three train/test windows.
4. Train or simulate a model for each window.
5. Report metrics per window.
6. Detect and fail if a training row occurs after a test row.
7. Write a short analysis of metric changes over time.

## Assessment

You pass this module when you can:

- Explain why random splits are unsafe for temporal data
- Explain the event time used in your dataset
- Explain each walk-forward window
- Identify temporal leakage in a proposed feature
- Explain the difference between evaluation and backtesting

## Short-Answer Assessment

1. What is event time?
2. Why can random splitting leak future information?
3. What is walk-forward validation?
4. How is backtesting different from model evaluation?
5. Give one example of a temporal feature that leaks.

## Pass Criteria

Minimum pass:

- Evaluator creates multiple time windows
- Metrics are reported per window
- Tests prove train rows occur before test rows
- Report explains one metric change over time

Strong pass:

- Evaluator supports configurable window sizes
- Leakage checks fail clearly
- You connect metric changes to possible data drift

## Repetition Drill

For each feature, mark safe or leaky for a prediction at time T:

```text
Count of events from T-30m to T
Count of events from T to T+30m
Daily total computed at midnight after the day ends
Customer tier at ticket creation
Final ticket resolution time
Rolling average based only on previous records
```
