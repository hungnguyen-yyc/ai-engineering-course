# Course Assessment Rubric

Use this rubric with every module. Module-specific pass criteria still matter, but this file keeps grading consistent across the course.

## Standard Review Pattern

Every implementation module should produce:

- A working artifact
- A short report or README
- Tests for deterministic behavior
- Evidence of evaluation
- Failure-mode notes
- Safety or production notes when relevant

Use the course scale:

| Score | Meaning |
|---|---|
| 0 | Not attempted |
| 1 | Can repeat definitions but cannot apply yet |
| 2 | Can follow guided examples |
| 3 | Can complete assignment with hints |
| 4 | Can complete independently and explain tradeoffs |
| 5 | Can teach it back and apply it to a new problem |

## Objective Checks

For each module, ask:

1. Does the artifact run using documented commands?
2. Do tests pass?
3. Does the learner explain the core concept without reading the lesson aloud?
4. Does the report mention at least one failure mode?
5. Are unsafe shortcuts documented or removed?
6. Are generated files separated from source files?
7. Is there enough evidence for a reviewer to reproduce the result?

## Common Failure Modes

These should normally prevent a score above 3:

- Code only works from terminal history, not documented commands
- Tests require a paid external AI call
- Dataset meaning is unclear
- Labels or features leak future information
- Model metrics are reported only on training data
- Validation data and locked test data are not separated when the module requires them
- Locked test data is repeatedly used for model or threshold selection
- Preprocessing state is fit on the full dataset instead of training data
- Required schema/version metadata is missing
- LLM/RAG/agent evals lack deterministic fixtures or pass/fail criteria
- Metrics are reported without explaining product risk
- Prompt output is trusted without validation
- Tool calls skip allowlists or authorization
- RAG answers do not cite sources
- API, RAG, or tool boundaries skip authorization or tenant enforcement
- Logs include secrets, PII, raw private prompts, or raw private documents
- CI/CD, telemetry, or incident-response evidence is only described when the module requires executable or observable evidence
- Capstone claims are broader than the evidence supports

## Module Acceptance Summary

| Module | Required Evidence |
|---:|---|
| 1 | Product map with features, labels/output, decision, feedback, and safety gate |
| 2 | .NET skeleton builds and tests; config, DI, logging, fake AI boundary |
| 3 | Dataset generator, parser tests, dataset contract, governance note |
| 4 | Baseline and classifier evaluated on held-out data |
| 5 | Baseline and regression model compared; ranking service tested |
| 6 | Threshold report using validation data and locked test summary |
| 7 | Feature builder with train-only preprocessing notes and leakage tests |
| 8 | Worker or ingestion app with run IDs, checkpoints, idempotency, and error quarantine |
| 9 | Walk-forward evaluator with train-before-test checks |
| 10 | Saved model artifact plus complete metadata, schema mismatch test, and smoke prediction |
| 11 | Prediction API with OpenAPI, `ProblemDetails`, health/readiness, request IDs, auth/tenant enforcement, and integration tests |
| 12 | Experiment store, slice metrics, reviewed errors, ship/no-ship note |
| 13 | Explanation DTOs, review log, high-risk review rule |
| 14 | Structured LLM summarizer with fake client, output validation, injection tests, and threat-model draft |
| 15 | Tool workflow with versioned schema, allowlists, policy table, audit log, and misuse tests |
| 16 | Hybrid RAG with real local retrieval or vector store, retrieval eval, answer eval, and tenant tests |
| 17 | Approval-gated workflow with state, step limits, replayable trace, and agent evals |
| 18 | Aspire/ops report with telemetry evidence, executable CI/CD gates, secrets validation, log-redaction tests, enforceable budget controls, and incident runbook |
| 19 | Threat model, OWASP 2025 matrix, guardrails, privacy control, cost control, and tests |
| 20 | End-to-end portfolio project with evaluation, safety, monitoring, budget enforcement, incident path, red-team evidence, and demo script |

## Strong Answer Standard

A strong answer:

- Names the product decision, not only the model output
- Explains why each metric was chosen
- Identifies at least one data or security risk
- Shows how the code would fail safely
- States what is not solved yet
- Uses specific evidence from the artifact

## Review Questions

Use these after each module:

1. What did you build?
2. What command proves it works?
3. What test would fail if the most important rule broke?
4. What data should not be used by this system?
5. What would make this unsafe in production?
6. What would you improve next?
