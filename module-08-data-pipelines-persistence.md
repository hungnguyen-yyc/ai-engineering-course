# Module 08: Data Pipelines and Persistence

## Goal

Move from one-off scripts to repeatable data ingestion jobs.

By the end of this module, you should be able to explain:

- Batch vs streaming thinking
- Idempotent ingestion
- Durable storage for raw, parsed, and processed records
- Run IDs, checkpoints, retries, and poison-record handling
- Schema evolution and validation
- Retention, redaction, and access-control notes for raw data
- How AI-ready ingestion prepares data for ML, RAG, and monitoring
- Where `Microsoft.Extensions.DataIngestion` could fit in a larger .NET AI app

## Why This Module Matters

One successful local script is not a data pipeline.

A pipeline can run again tomorrow, handle duplicates, report bad records, recover from partial failures, and leave evidence of what happened.

AI systems need this because models and retrieval systems are only as trustworthy as the data flow that feeds them.

## Default Implementation Stack

- C#
- .NET 8 or newer
- Worker Service for background ingestion
- SQLite for the first durable store
- xUnit for idempotency and validation tests
- Structured logging

## Lesson 1: Batch vs Streaming Thinking

Batch:

```text
Read a folder of files once per run.
```

Streaming:

```text
Process events continuously as they arrive.
```

Most course assignments can start as batch jobs. The key is to design them so they can be rerun safely.

## Lesson 2: Idempotency

Idempotency means rerunning the same job does not create duplicate or corrupt output.

Bad:

```text
Every run inserts the same records again.
```

Good:

```text
Each source record has a stable ID.
If the ID already exists, update or skip according to a clear rule.
```

Common stable IDs:

- Event ID from source system
- Hash of file path plus line number plus timestamp
- Composite key such as `Symbol + ScanTimestamp`

## Lesson 3: Storage Layers

Useful pipeline storage often separates:

| Layer | Purpose |
|---|---|
| Raw input | Keep original source evidence |
| Parsed records | Typed records extracted from raw input |
| Validation errors | Bad records and reasons |
| Feature rows | Model-ready input |
| Run log | What the job did |

You do not need a huge architecture. Even a small SQLite database can teach the pattern.

Raw input storage needs governance. If raw data may contain PII, secrets, or private customer content, document:

- Who can access it
- How long it is retained
- How deletion works
- What fields must be redacted from logs
- Whether it is allowed for model training, prompts, or RAG indexing

## Lesson 4: Schema Evolution

Data shapes change.

Examples:

```text
New field added to JSON
CSV column renamed
XML attribute removed
Scanner adds a new indicator
```

The pipeline should fail clearly or tolerate optional fields deliberately. Silent schema drift is dangerous because the model may receive different data than expected.

## Lesson 5: AI-Ready Ingestion

For classic ML, ingestion prepares rows and labels.

For RAG, ingestion prepares chunks, metadata, and stable document IDs.

AI-ready ingestion often needs:

- Stable source IDs
- Source timestamps
- Content text
- Metadata filters
- Chunk boundaries
- Reprocessing status
- Versioned transformations

`Microsoft.Extensions.DataIngestion` is a .NET ecosystem concept for structuring ingestion, chunking, and enrichment in larger AI apps. In this course, you can hand-build the first version so the mental model is clear.

## Lesson 6: Worker Reliability

A production-shaped Worker Service should be cancellation-aware and recoverable.

Important pieces:

| Piece | Why It Matters |
|---|---|
| `BackgroundService` | Standard .NET worker pattern |
| Run ID | Groups logs, records, and errors for one run |
| Checkpoint | Records progress so reruns know where to resume |
| Unique constraint/upsert | Prevents duplicate records |
| Retry policy | Handles temporary failures |
| Poison-record quarantine | Keeps one bad record from stopping the whole job forever |
| Graceful shutdown | Stops cleanly when cancellation is requested |

Example:

```text
Run starts with runId=ingest-2026-06-14-001.
File A rows 1-500 are processed.
App stops at row 501.
Next run resumes or safely skips already-ingested rows using checkpoints and unique keys.
```

## Worked Example: Ingesting Log Files

Source:

```text
logs/auth-2026-06-14.txt
```

Pipeline:

```text
Read file
-> parse each line
-> store parsed event by stable key
-> store parse errors
-> write run summary
```

Run summary:

```text
Input files: 1
Rows read: 1000
Rows inserted: 980
Rows skipped as duplicates: 15
Rows failed validation: 5
```

That summary is production thinking in miniature.

## Assignment: Build an Ingestion Worker

Build a .NET Worker Service. A command-driven runner is acceptable only as a local helper around the same ingestion service.

Use the files in `starter-data/` as the default raw input folder for the first implementation.

Capstone checkpoint: save the worker, run IDs, checkpoint design, idempotency tests, failed-record quarantine, and retention/redaction note as Milestone 2 in [Capstone Milestones](milestones/capstone-milestones.md).

Required behavior:

1. Read raw files from a configured input folder.
2. Parse records into typed objects.
3. Store valid records durably.
4. Store parse or validation errors.
5. Use stable IDs to avoid duplicates.
6. Assign a run ID to each ingestion run.
7. Store checkpoint/progress information.
8. Use unique constraints or upsert behavior to enforce idempotency.
9. Quarantine poison records that fail repeatedly.
10. Implement bounded retry with backoff for transient failures.
11. Move records that exceed retry limits to a dead-letter or quarantine store.
12. Respect `CancellationToken` in the worker loop.
13. Log a structured run summary.
14. Write a retention/redaction note for raw and parsed data.
15. Add tests for duplicate handling, validation failures, retry/backoff behavior, dead-letter behavior, and interrupted reruns.

Optional stretch:

- Add a reprocessing mode
- Store raw file hashes
- Prepare chunk records for future RAG modules

## Assessment

You pass this module when you can:

- Explain how reruns avoid duplicates
- Explain where bad records go
- Explain what happens if a run fails halfway
- Explain how checkpoints and run IDs work
- Explain how poison records are quarantined
- Explain bounded retry, backoff, and dead-letter behavior
- Explain how the schema can evolve safely
- Explain raw data retention and redaction rules
- Explain what extra fields RAG ingestion will need later

## Short-Answer Assessment

1. What does idempotent ingestion mean?
2. Why should validation errors be stored?
3. What is the difference between raw and parsed storage?
4. Why do stable IDs matter?
5. What metadata would a future RAG system need?
6. What is a poison record?
7. Why should worker loops respect `CancellationToken`?
8. Why should retries be bounded?

## Pass Criteria

Minimum pass:

- Worker Service runs locally, with a command-driven helper optional
- Valid records and error records are stored
- Duplicate records are not inserted twice
- Run IDs and checkpoints are recorded
- Interrupted reruns are handled safely
- Poison records or repeated failures are quarantined
- Bounded retry/backoff and dead-letter behavior are implemented and tested
- Run summary is logged
- Raw data retention/redaction note exists

Strong pass:

- Tests prove idempotency
- Tests prove partial-run recovery
- Schema changes are documented
- Reprocessing behavior is explicit

## Repetition Drill

For each situation, choose skip, update, fail clearly, or store error:

```text
Same event ID appears in a rerun.
JSON record is missing required timestamp.
CSV has an unexpected optional column.
XML record has an invalid integer field.
A source file is processed halfway before the app stops.
```
