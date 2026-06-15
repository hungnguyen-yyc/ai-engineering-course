# Module 07 Work: Feature Engineering

## Status

Date started:
Date completed:
Self-score:

## Source Data

Fixture or dataset:
Prediction time:

## Feature List

| Feature | Type | Definition | Available at prediction time? | Missing behavior | Preprocessing state | Leakage risk |
|---|---|---|---|---|---|---|
| Example: TicketAgeMinutes | numeric | Minutes between ticket creation and prediction time | yes | default 0 if missing created time; add WasCreatedAtMissing | no fitted state | low if computed only from prediction timestamp |
| | | | | | | |
| | | | | | | |
| | | | | | | |
| | | | | | | |
| | | | | | | |
| | | | | | | |

## Train-Only Preprocessing

State fit on training data:

Validation/test transform behavior:

Serving behavior:

Online/offline skew risk:

## Tests

- [ ] Future leakage
- [ ] Missing values
- [ ] Malformed records
- [ ] Train-only preprocessing
- [ ] Online/offline skew

## Short Answers

1. Time-window feature:
2. Why `CountNext10Minutes` leaks:
3. Why `WasMissing` helps:
4. Categorical vs numeric:
5. Why feature docs matter:
6. Why full-dataset scaler fitting leaks:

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
