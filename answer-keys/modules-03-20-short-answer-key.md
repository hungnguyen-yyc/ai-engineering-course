# Modules 03-20 Short-Answer Key

Use this as a reviewer aid. Learner answers do not need to match wording exactly; they should show the same concept and tradeoffs.

## Module 03

1. A feature is input available at prediction time; a label is the historical answer or target.
2. `ResolvedAt` happens after ticket creation, so it leaks future outcome information.
3. Malformed rows should be recorded with errors and not silently dropped.
4. Stable IDs allow deduplication, joining, auditing, and repeatable evaluation.
5. Point-in-time availability means the field existed when the prediction would have been made.
6. Toy datasets teach mechanics but do not capture messy formats, missing fields, leakage, governance, or parse failures.

## Module 04

1. A binary classifier predicts one of two classes.
2. A baseline proves whether the trained model improves over a simple rule.
3. A false positive is predicted positive but actually negative.
4. A false negative is predicted negative but actually positive.
5. Recall matters when missing positives is costly.
6. A score should not trigger irreversible action without validation, rules, and approval.
7. Validation data is for model/threshold choices; test data is the locked final check.
8. Class imbalance means one class is much more common than the other.

## Module 05

1. Regression predicts a numeric value.
2. RMSE squares errors before averaging, so large errors hurt more.
3. Ranking matters when order is more useful than exact value, such as prioritizing tickets.
4. Model version connects a score to the artifact and behavior that produced it.
5. "The AI knows" hides uncertainty and can lead users to overtrust probabilistic outputs.

## Module 06

1. Different workflows have different mistake costs and risk tolerances.
2. Recall usually increases when a threshold is lowered.
3. False positives usually increase when a threshold is lowered.
4. Calibration means scores behave like their probability interpretation.
5. RAG eval needs source relevance, groundedness, citation checks, and refusal cases.
6. Thresholds should be selected on validation data so the test set remains honest.
7. Sample counts show whether metrics are stable enough to trust.

## Module 07

1. A time-window feature aggregates information over an allowed time range.
2. `CountNext10Minutes` uses future data and leaks.
3. A `WasMissing` flag lets the model learn that missingness itself may matter.
4. Categorical features are labels/classes; numeric features are quantities.
5. Feature definitions prevent confusion, leakage, and training/serving mismatch.
6. Fitting a scaler on the full dataset lets validation/test statistics influence training.

## Module 08

1. Idempotent ingestion can rerun without duplicate or corrupted output.
2. Validation errors preserve evidence and make bad data reviewable.
3. Raw storage keeps original source; parsed storage keeps typed extracted records.
4. Stable IDs support deduplication and repeatable joins.
5. RAG needs document IDs, chunk IDs, source metadata, tenant/source filters, and effective dates.
6. A poison record repeatedly fails processing and should be quarantined.
7. `CancellationToken` lets workers shut down safely without corrupting progress.

## Module 09

1. Event time is when the information became available for the decision.
2. Random splits can train on future patterns and test on past rows.
3. Walk-forward validation trains on past windows and evaluates on later windows.
4. Model evaluation checks prediction quality; backtesting simulates product decisions over time.
5. A future-window count or final outcome field is temporal leakage.

## Module 10

1. A transform converts raw columns into model-ready columns.
2. A trainer is the algorithm that learns from transformed data.
3. Schema matters because serving must supply the same meaning and shape the model expects.
4. Metrics show whether the artifact is good enough and allow comparison/rollback.
5. Different feature definitions between training and serving can silently break predictions.
6. Thresholds are part of product behavior and must travel with the model artifact.

## Module 11

1. Serving wraps a model in validation, contracts, telemetry, and failure behavior.
2. Model version makes predictions auditable and debuggable.
3. Missing required input should return a clear validation error, usually `ProblemDetails`.
4. Raw prompts/tickets may contain PII, secrets, or sensitive business data.
5. Safe fallback can be 503, human review, or baseline behavior with warning.
6. Health means process alive; readiness means dependencies/model are ready to serve.
7. Integration tests catch routing, serialization, middleware, and status-code behavior.

## Module 12

1. An experiment run records one training/evaluation attempt and its context.
2. Dataset version explains what data trained or evaluated the model.
3. A slice metric measures a subset such as tenant, component, time period, or tier.
4. Individual errors reveal label, feature, data, and product-rule problems.
5. Higher precision can still hurt if recall or high-risk slices regress.
6. Reusing locked-test metrics for selection makes the test set no longer honest.

## Module 13

1. A global explanation describes broad model behavior across many examples.
2. A local explanation describes factors for one prediction.
3. Feature importance can be non-causal, unstable, or distorted by correlated features.
4. Log AI output, explanation, reviewer decision, notes, timestamp, and model version.
5. Explanations can sound plausible even when the AI is wrong.

## Module 14

1. A context window is the text the model can consider in one call.
2. An embedding is a numeric vector representation of text or data.
3. Attention helps relate tokens to other relevant tokens.
4. An LLM is not a database because it does not reliably store or retrieve exact current facts.
5. Prefer RAG when answers need private, changing, or cited source knowledge.
6. Untrusted text can contain malicious instructions and must be treated as data.
7. Detectors are imperfect; authorization and validation must be enforced by code.

## Module 15

1. Structured outputs are easier to validate, test, store, and display.
2. Schema validation checks shape; authorization checks permission.
3. A tool allowlist is the set of functions the model is allowed to request.
4. Read-only tools reduce blast radius while learning and testing.
5. Unauthorized tool requests should be blocked and audited.
6. Audit logs need user/tenant, tool, arguments, model, validation result, policy decision, and result summary.
7. A confused-deputy attack tricks a privileged component into acting for an unauthorized user.
8. Tool results can contain malicious or invalid content and must be validated.

## Module 16

1. RAG grounds model answers in retrieved source content.
2. Chunking controls what units can be retrieved and cited.
3. Pure vector search can miss exact identifiers such as error codes.
4. Recall@K asks whether expected relevant chunks appeared in the top K results.
5. Groundedness means answer claims are supported by provided sources.
6. Metadata filters are security controls and must be enforced outside prompts.
7. A forbidden-claim check ensures the answer avoids unsupported or prohibited claims.
8. Cross-tenant failures can happen in retrieval, reranking, citation, logging, or summarization.

## Module 17

1. A workflow is agentic when it can choose tools/steps under constraints.
2. Narrow tools reduce misuse and make authorization easier.
3. Excessive agency means the AI can take too many or too-powerful actions.
4. Max-step limits control cost, loops, and runaway behavior.
5. Agent logs should include steps, tools, arguments, results, approvals, and policy decisions.
6. Use tests with forbidden tools and assert they are blocked.
7. Idempotent tool calls make retries safe.
8. A replayable trace lets reviewers reconstruct the workflow.

## Module 18

1. Aspire helps compose and observe local distributed .NET apps.
2. Logs describe events, metrics measure quantities, traces connect request flow.
3. RAG should monitor retrieval, citations, groundedness, no-answer rate, latency, and filters.
4. Tenant filters prevent unauthorized data exposure.
5. Rollback should include previous artifact, feature flags, baseline behavior, and deactivation steps.
6. Agent step count drives tokens, tool calls, latency, and provider cost.
7. An incident runbook includes trigger, owner, containment, rollback/deactivation, communication, and postmortem.

## Module 19

1. Indirect prompt injection arrives through retrieved or external content.
2. Model output can be wrong, maliciously shaped, or unsafe for downstream execution.
3. Excessive agency grants too much action power or too few constraints.
4. Tenant filters enforce authorization and prevent cross-tenant leakage.
5. Cost controls include max tokens, max chunks, max retries, quotas, and circuit breakers.
6. Residual risk is risk that remains after controls.
7. Data/model poisoning corrupts training, fine-tuning, embedding, or retrieval data.
8. Vector/embedding weakness includes insecure retrieval, leakage, poisoned chunks, or cross-tenant embedding exposure.

## Module 20

1. The problem should name a real user pain and decision.
2. Data should include sources, ownership, sensitivity, and allowed use.
3. AI capability may be ML, LLM, RAG, agent, or a safe combination.
4. Evidence includes metrics, evals, tests, examples, and review notes.
5. Failure modes include data errors, hallucination, retrieval misses, tool misuse, drift, security, and cost.
6. Guardrails include validation, filters, allowlists, budgets, approvals, and refusal paths.
7. Improvements should be specific and tied to measured gaps.
