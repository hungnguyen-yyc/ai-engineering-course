# Module 07: Feature Engineering for High-Density Data

## Goal

Turn raw technical records into useful, safe, documented model inputs.

By the end of this module, you should be able to explain:

- Numeric, boolean, categorical, text, and time-window features
- How event aggregations become model inputs
- Why missing values and malformed records need explicit handling
- How feature scaling and encoding fit into ML pipelines
- Why preprocessing state must be fit only on training data
- How to test that features do not use future information

## Why This Module Matters

Feature engineering is where domain knowledge becomes model input.

Raw data:

```text
events, logs, tickets, snapshots, traces
```

Features:

```text
counts, rates, flags, categories, rolling windows, text signals
```

A strong model with weak or leaky features is still unsafe. A simple model with thoughtful features can be surprisingly useful.

## Default Implementation Stack

- C#
- .NET 8 or newer
- Class library for feature builders
- xUnit for feature tests
- ML.NET transforms where appropriate

## Lesson 1: Feature Types

Common feature types:

| Type | Example |
|---|---|
| Numeric | `FailedLoginCount10m = 7` |
| Boolean | `HasErrorCode = true` |
| Categorical | `Component = auth` |
| Text | `TicketSubject = "Cannot access billing"` |
| Time-derived | `HourOfDay = 14` |
| Aggregated | `ErrorRateLast15m = 0.12` |

Feature engineering decides how raw facts become stable columns.

## Lesson 2: Time-Window Features

High-density operational data often needs windows.

Example:

```text
For each event at time T:
  Count failed logins from T minus 10 minutes through T.
  Count auth warnings from T minus 1 hour through T.
  Do not use records after T.
```

Safe window:

```text
[T - 10 minutes, T]
```

Leaky window:

```text
[T, T + 10 minutes]
```

The feature builder should make the allowed time window explicit.

## Lesson 3: Missing and Malformed Values

Missing values are information.

Examples:

```text
Option data unavailable
User agent missing
Component name malformed
Ticket body empty
```

Strategies:

- Use default value plus a `WasMissing` flag
- Exclude the row if the field is required
- Route malformed records to an error table
- Keep a warning in the prediction result later

Do not silently turn every missing value into zero. Zero can mean a real value.

## Lesson 4: Categorical and Text Features

Categorical fields need encoding.

Examples:

```text
Component = auth
CustomerTier = enterprise
MarketRegime = risk-off
```

ML.NET can encode categories inside a pipeline. For early learning, document the category and let the ML pipeline handle encoding where possible.

Text features can be simple at first:

```text
SubjectLength
ContainsErrorCode
WordCount
```

Later, text may become embeddings for LLM/RAG workflows. Do not jump to embeddings before you understand the simpler signals.

## Lesson 5: Train-Only Preprocessing State

Some feature transformations learn state from data.

Examples:

- Mean value for imputation
- Standard deviation for scaling
- Category vocabulary
- Text vocabulary
- Target encoding tables
- Outlier thresholds

Fit this state on training data only.

```text
Training data: fit imputer, scaler, encoder, vocabulary
Validation/test data: transform using already-fit state
Serving data: transform using saved state
```

Leaky:

```text
Compute normalization statistics using the full dataset before splitting.
```

Safe:

```text
Split first, fit preprocessing on training data, then apply to validation/test.
```

This also prevents online/offline skew, where training features are computed one way and production features another way.

## Lesson 6: Feature Documentation

Every feature should have a small note.

```text
Feature: FailedLoginCount10m
Definition: Count auth failure events for same user in previous 10 minutes.
Available at prediction time: yes
Missing behavior: default 0
Preprocessing state: none
Leakage risk: window must not include future events
```

Feature docs make code review and model debugging much easier.

## Deep Dive: Turning Domain Knowledge Into Columns

Feature engineering is not just data cleanup. It is the act of deciding what evidence the model is allowed to see and how that evidence should be represented.

### Lesson 1: Feature Types

Different feature types carry different modeling risks. Numeric values may need scaling. Categories may need encoding. Text may need featurization. Time values usually need to become meaningful parts such as hour, day, recency, or rolling counts.

For a C# developer, think of features as a strongly typed contract. A feature builder should make the same input facts produce the same output columns every time.

How it breaks: if one pipeline writes `Component = auth` and another writes `Component = authentication`, the model sees two categories that may mean the same thing. Consistent transformation matters.

### Lesson 2: Time-Window Features

Time-window features summarize what happened before a prediction. They are powerful because high-density data often has too many events to use one by one.

A safe feature window has a clear anchor time. For each prediction at time `T`, the builder should only read records with timestamps less than or equal to `T`.

How it breaks: using a database query like "count events for the same day" can accidentally include future events later in the day. The query must use the prediction timestamp, not just the calendar date.

### Lesson 3: Missing and Malformed Values

Missingness can be predictive. A missing optional data feed may indicate a system outage, account type, market condition, or integration problem.

Use explicit strategies. If you default to zero, add a `WasMissing` flag when zero could be a real value. If a required field is malformed, route the row to validation errors instead of pretending it is normal.

Common misconception: cleaning data means hiding messiness. In AI engineering, cleaning means making messiness explicit and testable.

### Lesson 4: Categorical and Text Features

Categorical values need stable vocabularies or encoding. Text needs a deliberate representation. Early models can often get value from simple text-derived features like length, word count, presence of an error code, or known keyword flags.

Embeddings are useful later, but they are not a shortcut around understanding the data. A simple `ContainsErrorCode` feature can outperform a vague embedding when the product cares about exact identifiers.

How it breaks: free-form categories can explode into thousands of values because of casing, typos, IDs, or version suffixes. Normalize categories before training.

### Lesson 5: Train-Only Preprocessing State

Any transform that learns from data can leak information if it is fit on the full dataset. Scalers, imputers, encoders, vocabularies, and outlier thresholds must be fit on training data only.

The fitted preprocessing state is part of the model artifact. Serving must use the same state, or production features will not match training features.

How it breaks: if validation data influences normalization statistics, the validation score is no longer honest. If serving recomputes category vocabularies differently, predictions can shift without a code error.

### Lesson 6: Feature Documentation

Feature documentation is how you review and debug model behavior. It should explain definition, source, prediction-time availability, missing behavior, preprocessing state, and leakage risk.

A useful feature note is short but precise. It should let another engineer decide whether the feature is safe without reverse-engineering the code.

How it breaks: undocumented features become folklore. Later, no one knows whether `RecentFailureCount` means 5 minutes, 10 minutes, current user, same tenant, or whole system.

## Worked Example: Auth Event Features

Raw events:

```text
10:00 failed login user=42
10:03 failed login user=42
10:05 failed login user=42
10:06 successful login user=42
```

Prediction time:

```text
10:06
```

Safe features:

```text
FailedLoginCount10m = 3
HasSuccessfulLoginAfterFailures = true
MinutesSinceFirstFailure = 6
```

Unsafe feature:

```text
AccountLockedAt10:12 = true
```

The unsafe field happens after prediction time.

## Assignment: Build a Tested Feature Pipeline

Build a C# feature pipeline over logs, tickets, metadata, or scanner snapshots.

Use `starter-data/tickets.csv`, `starter-data/events.jsonl`, or `starter-data/scanner-snapshots.csv` unless you deliberately choose another domain.

Required behavior:

1. Convert parsed records into feature rows.
2. Include at least one numeric, boolean, categorical, and time-window feature.
3. Handle missing or malformed values explicitly.
4. If you use imputation, scaling, encoding, vocabularies, or target encodings, fit them on training data only.
5. Write feature documentation, including preprocessing state.
6. Add tests proving no future data is used.
7. Add tests for missing values and malformed records.
8. Add at least one test or explanation proving preprocessing state is not fit on validation/test data.

## Assessment

You pass this module when you can:

- Explain each feature in your pipeline
- Identify whether each feature is safe, risky, leaky, or not useful yet
- Explain how missing values are handled
- Explain which preprocessing state is saved and where it was fit
- Prove with a test that future records are not used

## Short-Answer Assessment

1. What is a time-window feature?
2. Why is `CountNext10Minutes` usually leaky?
3. Why might a `WasMissing` flag be useful?
4. What is the difference between categorical and numeric features?
5. Why should feature definitions be documented?
6. Why is fitting a scaler on the full dataset a leakage risk?

## Pass Criteria

Minimum pass:

- Feature builder runs locally
- At least four feature types are used
- Feature docs exist
- Tests cover future leakage and missing values
- Preprocessing state is fit on training data only or explicitly marked as not applicable

Strong pass:

- Feature builder is deterministic
- Tests use clear event-time examples
- You test online/offline feature skew for at least one feature
- You can explain how the features would behave in production

## Repetition Drill

Mark each feature as safe, leaky, or needs clarification:

```text
FailedLoginCountPrevious10m
FailedLoginCountNext10m
CustomerTierAtTicketCreation
FinalResolutionCategory
MomentumQualityAtScan
MaxPriceNext10Days
OptionDataMissingAtScan
```
