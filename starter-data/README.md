# Starter Data Fixtures

These tiny fixtures exist so early modules can focus on AI engineering concepts instead of data hunting.

Use them as canonical inputs unless a module explicitly asks you to bring your own domain.

## Files

| File | Purpose |
|---|---|
| `tickets.csv` | Support-ticket classification, regression, feature engineering, and evaluation |
| `events.jsonl` | Nested/semi-structured event parsing and anomaly examples |
| `metadata.xml` | XML metadata parsing and schema-evolution exercises |
| `scanner-snapshots.csv` | Optional trading/scanner examples for ranking and temporal leakage |
| `expected-processed.md` | Expected parsing notes and known bad rows |

## Safety

The fixtures are synthetic. Do not add real customer data, secrets, account IDs, access tokens, private trading account details, or production logs.

If you replace these with your own data, create a data-governance note that includes:

- Owner
- Sensitivity class
- PII fields
- Retention period
- Deletion process
- Training eligibility
- Prompt/RAG eligibility
- Redaction rules
