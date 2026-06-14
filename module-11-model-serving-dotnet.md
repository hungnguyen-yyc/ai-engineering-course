# Module 11: Model Serving in .NET

## Goal

Put a trained model behind a reliable .NET application boundary.

By the end of this module, you should be able to explain:

- Why serving is different from training
- How to design a prediction API contract
- How validation, versioning, and warnings protect the product
- How to log prediction behavior without leaking sensitive data
- How status codes, `ProblemDetails`, health checks, and request IDs shape a production API
- How fallback behavior should work when the model cannot respond

## Why This Module Matters

A model is not useful until software can call it safely.

Serving means:

```text
Request
-> validation
-> feature mapping
-> model prediction
-> response with version, score, warnings, and logs
```

Do not let random app code call model internals directly. Use a service boundary.

## Default Implementation Stack

- C#
- .NET 8 or newer
- ASP.NET Core minimal API or Web API
- ML.NET model artifact
- Microsoft.Extensions.Logging
- xUnit and `WebApplicationFactory` for service and integration behavior

## Lesson 1: Prediction Contract

Example request:

```json
{
  "ticketId": "T-100",
  "customerTier": "Enterprise",
  "productArea": "Billing",
  "bodyLength": 720,
  "hasErrorCode": true
}
```

Example response:

```json
{
  "ticketId": "T-100",
  "score": 0.82,
  "predictedLabel": true,
  "modelVersion": "ticket-urgency-v1",
  "warnings": []
}
```

The response should tell the caller enough to use the result responsibly.

Document status codes:

| Status | Meaning |
|---:|---|
| 200 | Prediction succeeded |
| 400 | Request validation failed |
| 401/403 | Caller is unauthenticated or unauthorized when auth is enabled |
| 429 | Rate limit exceeded |
| 503 | Model or dependency unavailable |

Use `ProblemDetails` for error responses so clients receive consistent machine-readable errors.

## Lesson 2: Validation

Validate before prediction.

Examples:

- Required IDs are present
- Numeric values are in expected range
- Category values are recognized or mapped safely
- Text length limits are enforced
- Request does not include fields the model should not use
- Tenant/user authorization is enforced, even if the lab uses a fake local auth handler

Bad inputs should produce clear errors or warnings, not mysterious model behavior.

Production-shaped validation should include:

- Request size limits
- Required fields
- Numeric ranges
- Known category handling
- Tenant/user authorization using a fake local auth handler if no real identity provider is available
- `CancellationToken` propagation

## Lesson 3: Model Loading

Serving code should load the model artifact and metadata deliberately.

Common pattern:

```text
App starts
-> load model.zip
-> load metadata.json
-> register prediction service
```

For ML.NET, be careful with prediction engine lifetime and threading. Learn the recommended serving pattern for the version you use, and hide that detail behind your own service interface.

The serving service should be concurrency-safe and warmed up before readiness returns healthy.

## Lesson 4: Telemetry and Logging

Prediction logs should answer:

- Which model version ran?
- How long did prediction take?
- Was input valid?
- Were warnings returned?
- Was a fallback used?

Avoid logging sensitive raw text or secrets. Prefer IDs, counts, categories, and safe summaries.

Every request should have a request or correlation ID. Include the ID in logs and response metadata when appropriate.

Example structured log:

```csharp
logger.LogInformation(
    "Prediction completed for {RequestId} with {ModelVersion} in {ElapsedMs}ms",
    requestId,
    modelVersion,
    elapsedMs);
```

## Lesson 5: Fallback Behavior

If the model fails, the system still needs safe behavior.

Examples:

```text
Return 503 and ask caller to retry.
Return baseline score with warning.
Route item to human review.
Disable AI ranking temporarily.
```

Do not silently return a confident-looking fake prediction.

## Lesson 6: Health, Readiness, Auth, and Rate Limits

Health endpoint:

```text
Is the process alive?
```

Readiness endpoint:

```text
Can the app serve predictions right now?
```

Readiness should fail if the model artifact or required metadata cannot load.

Even if the first lab uses no real login system, implement fake local auth and rate-limit stubs:

```text
Who can call this endpoint?
How many requests are allowed?
Which tenant or user owns the request?
```

The test suite should prove unauthorized requests fail and cross-tenant requests cannot access another tenant's prediction context or artifact metadata.

## Worked Example: Ticket Prediction Endpoint

Endpoint:

```text
POST /predict/ticket-urgency
```

Product rule:

```text
If score >= 0.70, place ticket in review queue.
If model unavailable, do not auto-close or down-rank the ticket.
```

This keeps failure behavior conservative.

## Assignment: Serve a Prediction API

Create an ASP.NET Core API that loads a model artifact.

Capstone checkpoint: save the API contract, DTOs, OpenAPI output, `ProblemDetails` behavior, health/readiness checks, integration tests, and request-ID logging as Milestone 3 in [Capstone Milestones](milestones/capstone-milestones.md).

Required behavior:

1. Load model and metadata at startup.
2. Expose a typed prediction endpoint.
3. Validate request inputs.
4. Return score, predicted label, model version, warnings, and request ID.
5. Return `ProblemDetails` for validation and dependency failures.
6. Document response codes with OpenAPI.
7. Add health and readiness endpoints.
8. Pass `CancellationToken` through the request path.
9. Add fake local auth and rate-limit stubs if no real identity provider is available.
10. Enforce tenant/user authorization at the API boundary.
11. Log structured prediction events with request ID, model version, elapsed time, and safe fields only.
12. Add unit tests and `WebApplicationFactory` integration tests for valid input, invalid input, unauthorized input, cross-tenant rejection, rate-limit behavior, and model unavailable behavior.

## Assessment

You pass this module when you can:

- Explain the request and response contract
- Explain where validation happens
- Explain how model version is returned
- Explain what gets logged
- Explain status codes and `ProblemDetails`
- Explain health vs readiness
- Explain how fake local auth and tenant enforcement work
- Explain fallback behavior

## Short-Answer Assessment

1. Why is serving different from training?
2. Why should the API return model version?
3. What should happen when required input is missing?
4. Why is logging raw prompt text or raw ticket text risky?
5. What is a safe fallback for a failed model call?
6. What is the difference between health and readiness?
7. Why should API tests include integration tests?
8. Why should fake auth still enforce tenant boundaries?

## Pass Criteria

Minimum pass:

- API runs locally
- Endpoint returns typed prediction result
- Invalid inputs are handled
- `ProblemDetails` is used for errors
- OpenAPI or markdown API contract documents response codes
- Health/readiness endpoints exist
- Request IDs are included in logs
- Logs include model version
- Fake local auth or real auth is wired
- Tenant/user authorization is enforced
- Integration tests cover valid input, invalid input, unauthorized input, cross-tenant rejection, rate-limit behavior, and unavailable model behavior

Strong pass:

- Tests cover fallback behavior
- Response includes warnings
- Auth/rate-limit behavior is covered by integration tests
- Cancellation is propagated through the prediction path

## Repetition Drill

For each item, decide whether it belongs in request, response, log, or internal service:

```text
CustomerTier
Score
ModelVersion
ElapsedMs
Raw model object
Warnings
RequestId
Validation error
```
