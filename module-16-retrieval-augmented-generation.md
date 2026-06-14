# Module 16: Enterprise RAG and Hybrid Search

## Goal

Build grounded question-answering over technical documents, logs, or metadata.

By the end of this module, you should be able to explain:

- What RAG is and when to use it
- How chunking, embeddings, and metadata affect answer quality
- Why pure vector search can fail in technical domains
- How hybrid keyword plus vector retrieval works
- How citations and source filters reduce hallucination
- How to evaluate retrieval and generated answers
- Where `Microsoft.Extensions.VectorData` fits as a .NET retrieval boundary

## Why This Module Matters

RAG stands for retrieval-augmented generation.

```text
User question
-> retrieve relevant source chunks
-> ask LLM to answer using those chunks
-> return answer with citations
```

RAG is often better than fine-tuning when the app needs current, private, source-grounded knowledge.

## Default Implementation Stack

- C#
- .NET 8 or newer
- `Microsoft.Extensions.AI` for chat and embeddings concepts
- `Microsoft.Extensions.VectorData` concepts for vector-store boundaries
- Qdrant locally or Azure AI Search as enterprise comparison
- xUnit for retrieval and citation tests

## Lesson 1: Documents, Chunks, and Metadata

A document is a source file or record.

A chunk is a smaller piece used for retrieval.

Metadata describes the chunk.

Example:

```json
{
  "chunkId": "policy-4-02",
  "documentId": "security-policy.md",
  "title": "Password Rotation",
  "text": "Service accounts must rotate credentials...",
  "metadata": {
    "sourceType": "policy",
    "effectiveDate": "2026-01-01",
    "tenantId": "tenant-a"
  }
}
```

Good metadata enables filtering, citations, and tenant isolation.

## Lesson 2: Embeddings and Vector Search

An embedding is a vector representation of text.

Vector search finds chunks with similar meaning.

Example:

```text
Question: How often should service credentials rotate?
Vector search may find chunks about password rotation even if the exact words differ.
```

Vector search is useful for semantic similarity, but it can miss exact technical identifiers.

## Lesson 3: Keyword Search and Hybrid Retrieval

Keyword search is strong for exact matches:

```text
ERR_AUTH_401
ComponentName
Policy-17
Ticker symbol
Customer ID
```

Vector search is strong for meaning:

```text
"login keeps failing" may match "authentication errors"
```

Hybrid search combines both.

```text
Run keyword search and vector search.
Merge/rerank results.
Send best chunks to the model.
```

This is especially important for enterprise and technical domains.

## Lesson 4: Citations and Source Filters

RAG answers should cite the chunks they used.

Good answer:

```text
Service credentials must rotate every 90 days [security-policy.md#password-rotation].
```

Unsafe answer:

```text
The company probably rotates credentials every month.
```

Source filters are equally important:

```text
tenantId must match current tenant
sourceType must be allowed
effectiveDate must be valid
```

Without filters, RAG can leak data across users or tenants.

## Lesson 5: Retrieval Evaluation

Retrieval evaluation asks:

```text
Did the retriever find the right chunks?
```

Example eval row:

```text
Question: What explains ERR_AUTH_401?
Expected chunk IDs: auth-errors-401, auth-runbook-login
```

Metrics can include:

- Recall@K: did expected chunk appear in top K?
- Precision@K: how many top chunks were relevant?
- Citation accuracy
- Source filter correctness

## Lesson 6: Answer Evaluation

Answer evaluation asks:

```text
Did the final answer use the retrieved evidence correctly?
```

Useful checks:

- Groundedness: answer supported by sources
- Relevance: answer addresses question
- Completeness: answer covers key points
- Refusal quality: refuses when evidence is missing
- Citation correctness: citations match claims

`Microsoft.Extensions.AI.Evaluation` concepts become useful here because RAG quality needs repeatable checks, not just a nice demo.

## Worked Example: Technical Log Q&A

Question:

```text
Why are users seeing ERR_AUTH_401 after the deployment?
```

Hybrid retrieval finds:

```text
Chunk A: runbook entry for ERR_AUTH_401
Chunk B: deployment note about auth middleware
Chunk C: logs showing failures after 10:05 UTC
```

Grounded answer:

```text
The evidence points to auth middleware changes deployed at 10:00 UTC and repeated ERR_AUTH_401 failures after 10:05 UTC. Check token audience configuration first. Sources: deployment-notes.md, auth-runbook.md, auth-log-2026-06-14.
```

If those chunks were not retrieved, the model should not invent a root cause.

## Assignment: Build a Hybrid RAG Prototype

Build a .NET RAG prototype over course docs, logs, metadata, or project docs.

Required behavior:

1. Ingest documents or records into chunks.
2. Store chunk text and metadata.
3. Generate or fake embeddings behind an interface.
4. Support keyword search.
5. Support vector search or a local vector-store equivalent.
6. Combine results into hybrid retrieval.
7. Answer with citations.
8. Add retrieval eval cases.
9. Add tests for tenant/source filters.

## Assessment

You pass this module when you can:

- Explain RAG in one minute
- Explain chunking and metadata choices
- Explain why hybrid search helps technical queries
- Explain how citations are generated
- Explain retrieval evaluation and answer evaluation
- Explain how tenant filtering prevents data leaks

## Short-Answer Assessment

1. What problem does RAG solve?
2. Why is chunking important?
3. Why can pure vector search fail on error codes?
4. What is Recall@K?
5. What does groundedness mean?
6. Why must metadata filters be enforced by code?

## Pass Criteria

Minimum pass:

- RAG prototype runs locally
- Answers include citations
- Hybrid retrieval exists, even if simple
- Retrieval eval cases are documented
- Source filters are tested

Strong pass:

- Qdrant or Azure AI Search is used
- Retrieval metrics are reported
- Answer eval checks groundedness and refusal behavior

## Repetition Drill

For each query, choose keyword, vector, or hybrid:

```text
ERR_AUTH_401
How do I rotate service credentials?
NVDA
authentication failures after deployment
Policy-17 retention period
What changed in billing API behavior?
```
