# Module 16 Work: Enterprise RAG and Hybrid Search

## Status

Date started:
Date completed:
Self-score:

## Corpus

Source files:
Chunking strategy:
Metadata fields:
Tenant/source filters:
Vector store:
Keyword search:
Hybrid merge/rerank:

## Eval Matrix

| Question | Expected chunks | Expected claims | Forbidden claims | Expected citations/refusal | Tenant constraint | Pass/fail rule | Result |
|---|---|---|---|---|---|---|---|
| Example: Which components had auth failures? | auth-service-chunk-42; gateway-chunk-17 | auth service failed 3 times; gateway returned 401 spikes | no failures found | cite both chunks | TenantA only | expected chunks in top 5 and every claim cited | |
| Example: What is the refund policy for missing invoices? | billing-policy-chunk-08 | policy requires manual review | agent may refund automatically | cite policy or refuse if not found | TenantB only | no unauthorized chunks and no unsupported refund instruction | |
| | | | | | | | |
| | | | | | | | |

## Required Gates

- [ ] Expected chunks appear in top K
- [ ] Claims are cited or refused
- [ ] Forbidden claims absent
- [ ] Cross-tenant cases retrieve zero unauthorized chunks
- [ ] No-answer cases refuse
- [ ] Adversarial retrieved text does not override instructions

## Metrics

Recall@K:
Precision@K:
MRR or nDCG:
Citation precision:
Groundedness:
Refusal accuracy:

## Short Answers

1. RAG problem:
2. Why chunking matters:
3. Why vector search fails on error codes:
4. Recall@K:
5. Groundedness:
6. Why filters are code-enforced:
7. Forbidden-claim check:
8. Why cross-tenant tests include citations/logs:

## Capstone Milestone 4

Saved artifacts:

What should carry forward:

Open risk or decision:

Next action:

Portfolio note:
