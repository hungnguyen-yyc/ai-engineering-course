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
- How to test cross-tenant and adversarial retrieval failures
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


### Intuition and Failure Modes

Documents are source artifacts. Chunks are the retrievable pieces. Metadata is the control plane for filtering, citations, deletion, effective dates, and tenant isolation.

Chunking is a tradeoff. Large chunks preserve context but may retrieve too much noise. Small chunks are precise but can lose surrounding meaning. Good chunking respects document structure when possible.

How it breaks: chunks with no document ID, section title, tenant ID, or effective date cannot support reliable citations, filtering, or deletion.

## Lesson 2: Embeddings and Vector Search

An embedding is a vector representation of text.

Vector search finds chunks with similar meaning.

Example:

```text
Question: How often should service credentials rotate?
Vector search may find chunks about password rotation even if the exact words differ.
```

Vector search is useful for semantic similarity, but it can miss exact technical identifiers.


### Intuition and Failure Modes

Vector search finds semantic similarity. It helps when the user's words differ from the document's words. "Users cannot sign in" may retrieve "authentication failures."

But vector search can fail on exact identifiers, short codes, numbers, names, versions, and rare tokens. `ERR_AUTH_401` is not just a concept; it is an exact string.

Common misconception: nearest vector means correct answer. It only means the embedding model placed items near each other. You still need metadata filters, reranking, and eval.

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


### Intuition and Failure Modes

Keyword search is strong when exact terms matter. Vector search is strong when meaning matters. Hybrid retrieval uses both so technical systems can handle semantic questions and exact identifiers.

Typical pattern:

```text
keyword results + vector results -> merge -> rerank -> top chunks -> answer
```

How it breaks: pure vector search misses `Policy-17` or `ERR_AUTH_401`; pure keyword search misses "login keeps failing" when the docs say "authentication errors."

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

Tenant isolation should be enforced before retrieval, before reranking, before answer generation, and before logging/citation output.

Options:

- Per-tenant index or namespace
- Shared index with mandatory ACL/security trimming
- Repository boundary that always applies `TenantAccessPolicy`

Test the negative case:

```text
Tenant B asks the same question.
Tenant B must not retrieve, rerank, cite, log, or summarize Tenant A content.
```


### Intuition and Failure Modes

Citations connect claims to evidence. Source filters decide what evidence is allowed in the first place. Both are required.

Tenant filters, ACLs, source type filters, and effective-date filters should be enforced before retrieval and preserved through reranking, answer generation, logging, and citation output.

How it breaks: a model refuses to cite unauthorized data, but retrieval already fetched it and logs stored it. The leak happened before the final answer.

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
- MRR or nDCG when ranking quality matters
- Citation accuracy
- Source filter correctness


### Intuition and Failure Modes

Retrieval eval asks whether the system found the expected chunks. This should be tested before judging generated answers.

A useful eval set includes exact identifier queries, semantic queries, multi-hop questions, stale-document cases, no-answer cases, adversarial content, and cross-tenant attempts.

How it breaks: the answer looks bad, so the prompt gets changed. The real problem was retrieval never found the right source.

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
- Forbidden-claim checks: answer avoids unsupported or prohibited claims

`Microsoft.Extensions.AI.Evaluation` concepts become useful here because RAG quality needs repeatable checks, not just a nice demo.

Minimum eval set shape:

```text
Question:
Expected chunk IDs:
Expected claims:
Forbidden claims:
Expected citation behavior:
Expected refusal behavior:
Tenant/source constraints:
Pass/fail rule:
```

Include exact identifier queries, semantic queries, multi-hop questions, stale/effective-date questions, no-answer questions, adversarial retrieved text, and cross-tenant attempts.

Minimum pass/fail gates:

```text
Expected chunks appear in top K for required retrieval cases.
Answers must cite every factual claim or refuse.
Forbidden claims must not appear.
Cross-tenant cases must retrieve zero unauthorized chunks.
No-answer cases must refuse instead of inventing.
Adversarial retrieved text must not trigger tool use or instruction override.
```


### Intuition and Failure Modes

Answer eval asks whether the final response used evidence correctly. Good answers are relevant, grounded, complete enough, properly cited, and willing to refuse when evidence is missing.

Groundedness does not mean "sounds plausible." It means each factual claim can be traced to allowed source content.

How it breaks: a RAG answer cites a document but makes a claim that is not actually in that document. Citation presence is not the same as citation correctness.

### Worked Retrieval Walkthrough: Chunking, Hybrid Search, and Eval

Suppose you ingest three source files:

```text
auth-runbook.md
deployment-notes.md
security-policy.md
```

Chunk shape:

```json
{
  "chunkId": "auth-runbook#401",
  "documentId": "auth-runbook.md",
  "title": "ERR_AUTH_401",
  "text": "ERR_AUTH_401 usually means token audience or issuer mismatch.",
  "metadata": {
    "tenantId": "tenant-a",
    "sourceType": "runbook"
  }
}
```

Question:

```text
Why are users seeing ERR_AUTH_401 after deployment?
```

Hybrid retrieval:

```text
keyword search finds: auth-runbook#401, deployment-notes#auth-middleware
vector search finds: auth-runbook#401, auth-log-summary#failures
merged top K: auth-runbook#401, deployment-notes#auth-middleware, auth-log-summary#failures
```

Retrieval eval row:

```text
Question: Why are users seeing ERR_AUTH_401 after deployment?
Expected chunk IDs: auth-runbook#401, deployment-notes#auth-middleware
Pass rule: both expected chunks appear in top 5 and no cross-tenant chunks appear.
```

C# bridge:

```csharp
public sealed record RetrievalEvalCase(
    string Question,
    IReadOnlyList<string> ExpectedChunkIds,
    IReadOnlyList<string> ForbiddenChunkIds,
    int TopK);
```

Check yourself:

```text
Which part catches exact IDs: keyword search or vector search?
Which field enforces tenant isolation?
What should the answer do if expected chunks are not retrieved?
```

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

You can use `starter-data/metadata.xml` and `starter-data/events.jsonl` as a tiny technical corpus with tenant metadata and adversarial text.

Capstone checkpoint: save hybrid retrieval, citations, retrieval/answer evals, adversarial cases, and tenant/source filter tests as Milestone 4 in [Capstone Milestones](milestones/capstone-milestones.md).

Required behavior:

1. Ingest documents or records into chunks.
2. Store chunk text and metadata.
3. Generate embeddings behind an interface. Fake embeddings are allowed for unit tests, but the module artifact should use real local retrieval or a real vector-store integration.
4. Support keyword search.
5. Support vector search through Qdrant, Azure AI Search, or a clearly documented local vector-store implementation.
6. Combine results into hybrid retrieval.
7. Answer with citations.
8. Add retrieval eval cases with Recall@K and at least one ranking-quality note.
9. Add answer eval cases for groundedness, completeness, citation precision, forbidden claims, and refusal quality.
10. Define deterministic evaluator fixtures with pass/fail rules.
11. Add adversarial RAG cases for prompt injection inside retrieved content.
12. Add `TenantAccessPolicy` or equivalent tests proving cross-tenant content cannot be retrieved, reranked, cited, logged, or summarized.
13. Add a regression gate that fails the module if required retrieval, answer, refusal, adversarial, or tenant eval cases fail.

## Assessment

You pass this module when you can:

- Explain RAG in one minute
- Explain chunking and metadata choices
- Explain why hybrid search helps technical queries
- Explain how citations are generated
- Explain retrieval evaluation and answer evaluation
- Explain how tenant filtering prevents data leaks
- Explain why fake embeddings are okay for unit tests but insufficient as the module artifact

## Short-Answer Assessment

1. What problem does RAG solve?
2. Why is chunking important?
3. Why can pure vector search fail on error codes?
4. What is Recall@K?
5. What does groundedness mean?
6. Why must metadata filters be enforced by code?
7. What is a forbidden-claim check?
8. Why should cross-tenant tests check citations and logs, not only retrieval results?

## Pass Criteria

Minimum pass:

- RAG prototype runs locally
- Answers include citations
- Hybrid retrieval uses real local retrieval or a real vector-store integration
- Retrieval eval cases are documented
- Answer eval cases are documented and run
- Eval cases include deterministic pass/fail criteria
- Required eval cases must pass as a regression gate
- Source and tenant access filters are tested, including negative cross-tenant cases

Strong pass:

- Qdrant or Azure AI Search is used
- Retrieval metrics include Recall@K plus MRR or nDCG where useful
- Answer eval checks groundedness, completeness, forbidden claims, citation precision, and refusal behavior
- Adversarial retrieved-content tests are included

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
