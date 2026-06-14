# Module 11: Model Serving in .NET

## Goal

Put a trained model behind a reliable .NET application boundary.

By the end of this module, you should be able to explain:

- Why serving is different from training
- How to design a prediction API contract
- How validation, versioning, and warnings protect the product
- How to log prediction behavior without leaking sensitive data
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
- xUnit for service behavior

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

## Lesson 2: Validation

Validate before prediction.

Examples:

- Required IDs are present
- Numeric values are in expected range
- Category values are recognized or mapped safely
- Text length limits are enforced
- Request does not include fields the model should not use

Bad inputs should produce clear errors or warnings, not mysterious model behavior.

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

## Lesson 4: Telemetry and Logging

Prediction logs should answer:

- Which model version ran?
- How long did prediction take?
- Was input valid?
- Were warnings returned?
- Was a fallback used?

Avoid logging sensitive raw text or secrets. Prefer IDs, counts, categories, and safe summaries.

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

Required behavior:

1. Load model and metadata at startup.
2. Expose a typed prediction endpoint.
3. Validate request inputs.
4. Return score, predicted label, model version, and warnings.
5. Log structured prediction events.
6. Add tests for valid input, invalid input, and model unavailable behavior.

## Assessment

You pass this module when you can:

- Explain the request and response contract
- Explain where validation happens
- Explain how model version is returned
- Explain what gets logged
- Explain fallback behavior

## Short-Answer Assessment

1. Why is serving different from training?
2. Why should the API return model version?
3. What should happen when required input is missing?
4. Why is logging raw prompt text or raw ticket text risky?
5. What is a safe fallback for a failed model call?

## Pass Criteria

Minimum pass:

- API runs locally
- Endpoint returns typed prediction result
- Invalid inputs are handled
- Logs include model version

Strong pass:

- Tests cover fallback behavior
- Response includes warnings
- API contract is documented in markdown or OpenAPI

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
