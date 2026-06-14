# Course Hardening Review

This file records the review themes that should stay visible as the course evolves.

## What Reviewers Agreed On

The course direction is strong: .NET-first AI engineering, typed boundaries, evaluation, RAG, tool calling, agents, observability, and safety.

The main hardening need is to turn responsible concepts into required artifacts and tests.

## High-Priority Hardening Themes

1. Keep Module 1 learner answers intact, but do not use filled answers as future blank templates.
2. Add shared rubrics and objective acceptance criteria across modules.
3. Provide starter datasets and expected-processing notes.
4. Require baseline plus model comparisons for classic ML modules.
5. Add train/validation/test discipline and locked-test reporting.
6. Require production .NET behaviors earlier: configuration validation, logging, failure behavior, integration tests, `ProblemDetails`, health checks, request IDs, and cancellation.
7. Make RAG answer evaluation mandatory, not just retrieval evaluation.
8. Strengthen agent design with deterministic workflow patterns, replayable traces, idempotency, and tool-result validation.
9. Require OWASP 2025 and NIST-style risk artifacts.
10. Add data governance, tenant isolation, budget controls, incident response, and capstone milestones.

## Follow-Up Review Standard

After significant course edits, run a focused review for:

- Curriculum progression
- .NET production requirements
- ML/LLM/RAG technical rigor
- Safety, security, privacy, and cost artifacts
