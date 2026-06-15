# Module 12 Work: Experiment Tracking and Error Analysis

## Status

Date started:
Date completed:
Self-score:

## Experiment Runs

| Run ID | Dataset | Features | Schema hash | Split version | Pipeline version | Seed | Code version | Metrics | Decision |
|---|---|---|---|---|---|---:|---|---|---|
| Example: run-2026-06-15-001 | tickets-v3 | text+metadata-v2 | a13f... | temporal-2026Q2 | lgbm-v4 | 42 | git abc123 | F1=0.74; AUROC=0.86 | keep as baseline |
| | | | | | | | | | |
| | | | | | | | | | |

## Slice Metrics

| Slice | Run | Metric | Value | Notes |
|---|---|---|---:|---|
| Example: enterprise customers | run-2026-06-15-001 | recall | 0.68 | lower than SMB; inspect false negatives |
| | | | | |
| | | | | |
| | | | | |

## Reviewed Errors

| Example ID | Error Type | What happened? | Suspected cause | Next action |
|---|---|---|---|---|
| Example: ticket-1042 | false negative | urgent ticket scored low | missing outage keyword feature | add outage term feature or RAG context |
| | | | | |
| | | | | |

## Ship / No-Ship Decision

Decision:
Reason:
Regression checks:

## Short Answers

1. Experiment run:
2. Dataset version:
3. Slice metric:
4. Why inspect errors:
5. Higher precision but worse product:
6. Why not repeatedly use locked test:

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
