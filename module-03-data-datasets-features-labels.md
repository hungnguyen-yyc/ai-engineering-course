# Module 03: Enterprise Data, Features, and Labels

## Goal

Learn how raw operational data becomes a dataset that an AI system can safely use.

By the end of this module, you should be able to explain:

- What rows, records, features, labels, and prediction-time availability mean
- Why messy enterprise data needs parsing, validation, and error records
- How leakage happens before model training ever begins
- How to design a clean dataset from logs, JSON, CSV, XML, metadata, or stock automation snapshots
- Why stable IDs and timestamps matter for future evaluation and monitoring

## Why This Module Matters

Most beginner AI examples start with a clean CSV. Real AI engineering usually starts with data that is incomplete, nested, duplicated, malformed, or spread across systems.

The model cannot fix a bad dataset. If the features are leaky, the labels are ambiguous, or the parser silently drops important records, the AI system can look impressive in a demo and fail in production.

The habit for this module is:

```text
Raw records
-> Parsed records
-> Validated records
-> Feature candidates
-> Label definition
-> Clean dataset
-> Dataset notes and known risks
```

## Default Implementation Stack

- C#
- .NET 8 or newer
- Class library for parsers and DTOs
- Console app for one-shot dataset generation
- xUnit for parser and leakage tests
- CSV or SQLite for the first clean dataset

Python literacy note: many AI examples use pandas for this stage. You do not need pandas for the assignment, but you should be able to read simple Python examples and translate the idea into C#.

Starter fixtures are available in [starter-data](starter-data/README.md). Use them unless you deliberately choose a different domain.

Capstone checkpoint: save your dataset contract, data-governance note, raw fixture data, parsed clean dataset, parse-error examples, and leakage-risk notes as Milestone 1 in [Capstone Milestones](milestones/capstone-milestones.md).

## Lesson 1: Records, Features, and Labels

A dataset is a collection of examples.

For supervised ML, each example normally has:

| Part | Meaning | Example |
|---|---|---|
| Record ID | Stable identifier for one example | `ticket-1042` |
| Timestamp | When the example became known | `2026-06-14T09:35:00Z` |
| Features | Inputs the model can use | priority, component, message length |
| Label | Historical answer to learn from | escalated within 24 hours |

Feature:

```text
Information available when the prediction is made.
```

Label:

```text
The answer observed later or assigned by a trusted process.
```

Tiny example:

| TicketId | CreatedAt | CustomerTier | ProductArea | MessageLength | EscalatedWithin24h |
|---|---|---|---|---:|---|
| T-100 | 2026-06-01 09:00 | Enterprise | Billing | 480 | true |
| T-101 | 2026-06-01 09:05 | Free | Login | 90 | false |

Features:

```text
CustomerTier
ProductArea
MessageLength
```

Label:

```text
EscalatedWithin24h
```

## Lesson 2: Messy Enterprise Data

Enterprise data often arrives in shapes like:

- Application logs
- Nested JSON events
- CSV exports
- XML metadata
- API traces
- Support tickets
- Stock scanner snapshots
- User review logs

Example raw log:

```text
2026-06-14T10:01:44Z level=warn component=auth user=42 message="Repeated failed login" attempts=5
```

Clean parsed record:

| Field | Value |
|---|---|
| Timestamp | `2026-06-14T10:01:44Z` |
| Level | `warn` |
| Component | `auth` |
| UserId | `42` |
| Message | `Repeated failed login` |
| Attempts | `5` |

A parser should not just return good rows. It should also report bad rows.

Example parse error:

```text
Line 87: missing timestamp
Line 121: invalid attempts value "five"
```

Bad data is not an exception to AI engineering. Bad data is normal input.

## Lesson 3: Point-in-Time Availability

A feature is safe only if it is available at prediction time.

Safe feature:

```text
Number of failed logins in the previous 10 minutes.
```

Leaky feature:

```text
Whether the account was locked in the next 10 minutes.
```

The leaky feature may produce amazing training scores because it contains future information. In production, that information does not exist yet.

Trading example:

Safe:

```text
RSI, ATR, volume, market regime, and option sentiment known at scan time.
```

Leaky:

```text
Highest price over the next 10 trading days.
```

If a field answers the question you are trying to predict, it is probably a label or a future-derived evaluation field, not a feature.

## Lesson 4: Label Design

Labels should be specific enough to evaluate.

Weak label:

```text
Good setup.
```

Better label:

```text
Target1HitBeforeStopWithin10TradingDays.
```

Weak label:

```text
Bad ticket.
```

Better label:

```text
EscalatedWithin24Hours.
```

Good labels have:

- A clear event
- A clear time window
- A reliable source
- A known delay between prediction and outcome
- A documented meaning

## Lesson 5: Dataset Contracts

A clean dataset needs a contract. The contract says what every row means.

Minimum dataset contract:

```text
Dataset name:
Owner:
Sensitivity class:
One row means:
Prediction time:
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
```

Example:

```text
Dataset name: support-ticket-urgency-v1
Owner: learning project
Sensitivity class: synthetic
One row means: one support ticket at creation time
Prediction time: ticket creation
Feature columns: customer tier, product area, subject length, body length
Label column: escalated within 24 hours
Fields excluded: final resolution, assigned engineer, escalation timestamp
Known risks: customer tier changes over time; export must preserve original tier
PII fields: none in synthetic fixture
Retention period: course duration
Training eligibility: yes, synthetic only
Prompt/RAG eligibility: yes, synthetic only
```

This kind of note protects future you from training on a dataset you no longer understand.

## Lesson 6: Data Governance

Data governance answers:

```text
What data is this?
Who owns it?
How sensitive is it?
What can it be used for?
When should it be deleted?
```

For this course, prefer synthetic or scrubbed data. Do not use real customer data, secrets, private account details, or production logs unless you have permission and a clear redaction process.

Every dataset should identify:

- PII fields
- Sensitive fields
- Fields allowed for training
- Fields allowed in prompts
- Fields allowed for RAG indexing
- Fields that must be redacted from logs
- Retention and deletion expectations

Example:

```text
Raw ticket body may contain PII.
Do not log raw body text.
Do not send raw body text to an LLM unless the feature is approved for that use.
Store redacted text or derived features when possible.
```

## Worked Example: From JSON Events to Dataset Rows

Raw JSON:

```json
{
  "eventId": "evt-91",
  "observedAt": "2026-06-14T14:00:00Z",
  "component": "auth",
  "level": "warning",
  "details": {
    "failedLoginCount10m": 7,
    "ipReputation": "unknown"
  },
  "outcome": {
    "accountLockedWithin30m": true
  }
}
```

Feature candidates:

```text
component
level
failedLoginCount10m
ipReputation
```

Label:

```text
accountLockedWithin30m
```

Do not include `outcome.accountLockedWithin30m` as an input feature. It is the thing we want to predict.

## Assignment: Build a Dataset Generator

Create a Module 3 lab that reads at least two messy input formats and writes a clean dataset.

Recommended sources:

- `starter-data/tickets.csv`
- `starter-data/events.jsonl`
- `starter-data/metadata.xml`
- `starter-data/scanner-snapshots.csv` if you want a trading example

Required behavior:

1. Parse at least two input formats.
2. Produce typed C# records.
3. Validate required fields.
4. Record parse errors instead of silently ignoring bad rows.
5. Write a clean CSV or SQLite table.
6. Write a dataset contract markdown file.
7. Write a data-governance note covering sensitivity, PII, retention, deletion, and training/prompt/RAG eligibility.
8. Add tests for at least three parser cases, one leakage check, and one redaction or "do not log raw sensitive data" rule.

Suggested project shape:

```text
module-03/
  src/
    AiCourse.Data/
    AiCourse.DatasetBuilder/
  tests/
    AiCourse.Data.Tests/
  data/
    raw/
    processed/
```

## Assessment

You pass this module when you can:

- Identify the feature columns and label column in a dataset
- Explain why prediction-time availability matters
- Find at least two leakage risks in a proposed dataset
- Explain how bad rows are handled
- Explain what one row in your dataset means
- Run your parser tests successfully

## Short-Answer Assessment

1. What is the difference between a feature and a label?
2. Why is `ResolvedAt` usually unsafe as a feature for predicting ticket urgency at creation time?
3. What should a parser do with malformed rows?
4. Why does every dataset need a stable row ID?
5. What does point-in-time availability mean?
6. Why are clean toy datasets useful but insufficient?

## Pass Criteria

Minimum pass:

- Dataset generator runs locally
- At least two input formats are parsed
- Bad rows are reported
- Dataset contract exists
- Data-governance note exists
- Tests cover parser success, parser failure, and one leakage risk
- Tests cover at least one privacy/redaction rule

Strong pass:

- Dataset contract is clear enough for another person to use
- Tests include edge cases for missing fields and invalid timestamps
- You can explain why each field is or is not allowed for training, prompting, or RAG
- You can explain which fields were excluded and why

## Repetition Drill

For each field, mark it as safe feature, label, leaky field, or metadata.

```text
Ticket.CreatedAt
Ticket.CustomerTierAtCreation
Ticket.ResolvedAt
Ticket.EscalatedWithin24h
Ticket.AssignedEngineerAfterEscalation
Ticket.ProductArea
Ticket.Id
```

For a trading scanner, classify these fields:

```text
ScanTimestamp
MomentumQualityAtScan
Target1HitBeforeStopWithin10Days
HighestPriceNext10Days
WeeklyAlignedAtScan
TradeClosedPnl
Symbol
```
