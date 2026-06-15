# Module 03 Work: Enterprise Data, Features, and Labels

## Status

Date started:
Date completed:
Self-score:

## Dataset Choice

Input files:

Prediction task:

One row means:

Prediction time:

## Dataset Contract

Dataset name:
Owner:
Sensitivity class:
Feature columns:
Label column:
Fields intentionally excluded:
Known leakage risks:
Known parse limitations:
PII fields:
Retention period:
Deletion process:
Training eligibility:
Prompt/RAG eligibility:
Redaction rules:

## Parser Evidence

Commands:

```powershell

```

Valid rows:
Invalid rows:
Parse errors:

## Tests

- [ ] Parser success
- [ ] Parser malformed row
- [ ] Missing field
- [ ] Invalid timestamp
- [ ] Leakage check
- [ ] Redaction / no raw sensitive logging

## Short Answers

1. Feature vs label:
2. Why `ResolvedAt` is unsafe:
3. What to do with malformed rows:
4. Why stable row ID matters:
5. Point-in-time availability:
6. Why toy datasets are insufficient:

## Repetition Drill

Ticket fields:

```text
Ticket.CreatedAt:
Ticket.CustomerTierAtCreation:
Ticket.ResolvedAt:
Ticket.EscalatedWithin24h:
Ticket.AssignedEngineerAfterEscalation:
Ticket.ProductArea:
Ticket.Id:
```

Trading fields:

```text
ScanTimestamp:
MomentumQualityAtScan:
Target1HitBeforeStopWithin10Days:
HighestPriceNext10Days:
WeeklyAlignedAtScan:
TradeClosedPnl:
Symbol:
```

## Capstone Milestone 1

Saved artifacts:

What should carry forward:

Open risk or decision:

Next action:

Portfolio note:
