# Module 09 Work: Time-Based Validation and Backtesting

## Status

Date started:
Date completed:
Self-score:

## Dataset

Dataset:
Event-time column:
Prediction time:

## Walk-Forward Windows

| Window | Train start | Train end | Test start | Test end | Rows train | Rows test | Metrics |
|---|---|---|---|---|---:|---:|---|
| 1 | | | | | | | |
| 2 | | | | | | | |
| 3 | | | | | | | |

## Leakage Checks

Train-before-test check:
Feature window check:
Normalization/preprocessing check:

## Evaluation vs Backtesting

Model evaluation result:

Backtesting/product simulation notes:

## Short Answers

1. A dataset has `CreatedAt`, `UpdatedAt`, and `ResolvedAt`. Which timestamp would you use as event time for predicting escalation risk, and why?
2. A random split gives excellent metrics, but walk-forward validation is much worse. What kind of leakage or drift would you investigate first?
3. One validation window trains through March 31 and tests March 15-31. What is invalid about that window?
4. A classifier has good AUROC, but the backtest loses money after costs. What does backtesting measure that model evaluation does not?
5. A feature called `HighestPriceNext10Days` improves validation results. Why is that a red flag, and what would you replace it with?

## Learning Notes

What went wrong:

What surprised me:

What I changed:

Question to revisit:

## Evidence

Resource, artifact, or report path:

Commands run (if any):

```powershell

```

Important output or notes:

```text

```

What this proves:

Follow-up:
