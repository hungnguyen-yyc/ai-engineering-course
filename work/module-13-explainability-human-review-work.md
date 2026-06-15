# Module 13 Work: Explainability and Human Review

## Status

Date started:
Date completed:
Self-score:

## Explanation DTO

Prediction ID / entity ID:

Model version:

Score or decision being explained:

Top supporting factors:

Top opposing factors:

Uncertainty or confidence note:

Warnings shown to the user:

Review-required flag and reason:

What this explanation would NOT tell you:

## Review Workflow

When review is required:

Review log fields:

High-risk rule:

## Sample Explanation

```json
{
  "predictionId": "ticket-1042",
  "modelVersion": "classifier-2026-06-01",
  "score": 0.82,
  "decisionSupported": "route to urgent queue",
  "supportingFactors": [
    { "name": "customerTier", "value": "Enterprise", "direction": "supports urgent", "strength": "high" },
    { "name": "ticketAgeMinutes", "value": 92, "direction": "supports urgent", "strength": "medium" }
  ],
  "opposingFactors": [
    { "name": "sentimentScore", "value": "neutral", "direction": "weakens urgent", "strength": "low" }
  ],
  "warnings": [
    "Explanation is not a causal proof.",
    "Human review required for high-impact routing."
  ],
  "reviewRequired": true
}
```

## Explanation Limitations

Misleading explanation risk:

What a human reviewer still needs to check:

What data or feature could make this explanation unfair:

What telemetry/review log proves the explanation was shown:

## Tests

- [ ] DTO mapping
- [ ] High-risk output requires review
- [ ] Review log records model version
- [ ] Warning included for unsafe/uncertain output

## Short Answers

1. A support-ticket model says a ticket is urgent because `CustomerTier=Enterprise` and `TicketAge=92 minutes`. Is that a global or local explanation, and what decision can it support?
2. A feature-importance report says `CustomerTier` is the strongest feature overall. Why might that still be misleading for one specific ticket?
3. A reviewer sees an explanation and disagrees with the model. What should the review log capture so you can improve the system later?
4. A model gives a confident score and a clean explanation. Name one reason that still does not make the decision safe to automate.
5. Your explanation shows only supporting factors. What opposing factor or warning would you add before showing it to a user?

## Evidence

Resource, artifact, or report path:

Commands run (if any):

```powershell

```

Important output or notes:

```text

```

What this proves:

Follow-up:
