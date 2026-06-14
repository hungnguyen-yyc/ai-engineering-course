# Module 08: Data Pipelines and Persistence

## Goal

Move from one-off scripts to repeatable data ingestion jobs.

By the end of this module, you should be able to explain:

- Batch vs streaming thinking
- Idempotent ingestion
- Durable storage for raw, parsed, and processed records
- Schema evolution and validation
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

Build a .NET Worker Service or command-driven ingestion app.

Required behavior:

1. Read raw files from a configured input folder.
2. Parse records into typed objects.
3. Store valid records durably.
4. Store parse or validation errors.
5. Use stable IDs to avoid duplicates.
6. Log a structured run summary.
7. Add tests for duplicate handling and validation failures.

Optional stretch:

- Add a reprocessing mode
- Store raw file hashes
- Prepare chunk records for future RAG modules

## Assessment

You pass this module when you can:

- Explain how reruns avoid duplicates
- Explain where bad records go
- Explain what happens if a run fails halfway
- Explain how the schema can evolve safely
- Explain what extra fields RAG ingestion will need later

## Short-Answer Assessment

1. What does idempotent ingestion mean?
2. Why should validation errors be stored?
3. What is the difference between raw and parsed storage?
4. Why do stable IDs matter?
5. What metadata would a future RAG system need?

## Pass Criteria

Minimum pass:

- Worker or command app runs locally
- Valid records and error records are stored
- Duplicate records are not inserted twice
- Run summary is logged

Strong pass:

- Tests prove idempotency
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
