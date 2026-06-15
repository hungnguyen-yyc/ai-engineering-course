# Module 12: Experiment Tracking and Error Analysis

## Goal

Improve models systematically instead of guessing.

By the end of this module, you should be able to explain:

- What an experiment run is
- Why dataset and feature versions matter
- How slice metrics reveal hidden failures
- How error analysis guides the next change
- How regression checks protect model quality over time
- Why final test data should be locked after model/threshold choices

## Why This Module Matters

Without experiment tracking, you end up with folder names like:

```text
model-final.zip
model-final-real.zip
model-final-v2-better.zip
```

That is not engineering.

Experiment tracking lets you answer:

```text
What changed?
Did it help?
Where did it hurt?
Should we ship it?
```

## Default Implementation Stack

- C#
- .NET 8 or newer
- SQLite experiment store
- Markdown reports
- xUnit for report and metric helpers

## Lesson 1: Experiment Runs

An experiment run records one training or evaluation attempt.

Minimum fields:

```text
RunId
StartedAtUtc
DatasetVersion
FeatureSetVersion
SchemaVersionOrHash
PreprocessingPipelineVersion
SplitVersion
ModelVersion
Trainer
Parameters
RandomSeed
CodeVersionOrCommit
Metrics
Notes
```

The goal is not to build a giant platform. The goal is to stop losing the evidence behind model decisions.

## Lesson 2: Dataset and Feature Versions

Model quality depends on:

- Data used
- Features used
- Training code
- Algorithm settings
- Evaluation split

If any of these change, the result may change.

Example:

```text
Run A: dataset-v1, features-v1, precision 0.72
Run B: dataset-v1, features-v2, precision 0.78
Run C: dataset-v2, features-v2, precision 0.69
```

Run C may look worse because the dataset became harder or cleaner. The version notes explain the story.

Track which split each metric came from:

```text
Training: used to fit the model
Validation: used to choose features, threshold, and settings
Locked test: used once for final reporting
```

If you use the locked test set repeatedly to make decisions, it stops being an honest final check.

## Lesson 3: Slice Metrics

Overall metrics can hide failures.

Example:

```text
Overall precision: 0.80
Enterprise customers: 0.91
Free customers: 0.52
Billing tickets: 0.88
Login tickets: 0.49
```

Slice metrics evaluate subsets of data.

Common slices:

- Customer tier
- Product area
- Component
- Time period
- Missing data flag
- Market regime
- Document source

## Lesson 4: Error Analysis

Error analysis means reading mistakes on purpose.

For each error, ask:

- Is the label correct?
- Was a feature missing?
- Was the input malformed?
- Is this a rare category?
- Did the model overreact to one feature?
- Would a rule or human review gate help?

Error analysis often produces better features, better labels, or safer product rules.

## Lesson 5: Regression Checks

A new model is not better just because one metric improved.

Regression checks ask:

```text
Did any critical slice get worse?
Did false negatives increase in a high-risk workflow?
Did latency or cost change?
Did known examples break?
```

Later, the same habit applies to LLM prompts, RAG retrieval, and agent tools.

## Deep Dive: Improving Without Guessing

Experiment tracking turns model improvement into evidence instead of memory. Every run should tell a small story: what changed, what improved, what got worse, and whether the change is worth keeping.

### Lesson 1: Experiment Runs

An experiment run is a recorded attempt, not just a model file. It captures data, features, split, trainer, parameters, code version, metrics, and notes.

The point is not bureaucracy. The point is being able to compare runs honestly later.

How it breaks: "final-v3-better.zip" tells you nothing about why it was better, which data it used, or whether it is safe to serve.

### Lesson 2: Dataset and Feature Versions

Data changes can change metrics even when the model code does not. Feature changes can improve one group and hurt another. Split changes can make old results incomparable.

Versioning lets you separate "the model improved" from "the evaluation changed." Both can be true, but they mean different things.

How it breaks: a model looks worse after adding harder examples. Without dataset notes, someone may revert a genuinely better, more honest dataset.

### Lesson 3: Slice Metrics

Overall metrics are averages. Averages can hide harm. Slice metrics ask whether the model works across important groups, categories, time periods, and missing-data cases.

Choose slices based on product risk and data meaning, not just convenience. Customer tier, component, market regime, tenant, source type, and missing flags are common starting points.

How it breaks: the overall model improves while a high-value or high-risk slice gets worse. The product impact may be negative even though the headline metric increased.

### Lesson 4: Error Analysis

Error analysis is reading mistakes with intent. Metrics tell you where to look; examples tell you what to change.

Mistakes can reveal bad labels, missing features, malformed inputs, weak thresholds, rare categories, or cases that should be routed to human review.

Common misconception: error analysis is manual and therefore unscientific. It is actually how you generate better hypotheses for the next experiment.

### Lesson 5: Regression Checks

Regression checks protect known-good behavior. They ask whether a new model, prompt, retriever, or workflow broke something important.

A change can be better on average and still unacceptable if it violates a required gate, increases false negatives in a critical slice, or worsens latency and cost too much.

How it breaks: a model is shipped because one validation metric improved, then support discovers it broke known hard examples.

## Worked Example: Model Comparison

```text
Run 12:
  Dataset: ticket-v1
  Features: features-v1
  Precision: 0.72
  Recall: 0.66

Run 13:
  Dataset: ticket-v1
  Features: features-v2
  Precision: 0.76
  Recall: 0.61
```

Run 13 has higher precision but lower recall. Whether that is better depends on the product decision.

## Assignment: Build a Simple Experiment Tracker

Build a SQLite-backed experiment tracker.

Use Module 4/5 outputs derived from `starter-data/tickets.csv` or `starter-data/scanner-snapshots.csv` as the first experiment runs.

Required behavior:

1. Store experiment run metadata.
2. Store overall metrics.
3. Store slice metrics.
4. Store notes and ship/no-ship decision.
5. Generate a markdown comparison report.
6. Mark each metric as training, validation, or locked-test.
7. Store schema version/hash, preprocessing pipeline version, split version, random seed, and code version/commit.
8. Include at least five reviewed errors with notes.

## Assessment

You pass this module when you can:

- Explain what changed between two runs
- Explain whether the new run is better for the product
- Explain which data was used for model selection and which was locked test
- Explain at least one slice failure
- Explain one error-analysis insight
- Explain what regression check would block deployment

## Short-Answer Assessment

1. What is an experiment run?
2. Why is dataset version important?
3. What is a slice metric?
4. Why should you inspect individual errors?
5. Why can a model with higher precision still be worse for a product?
6. Why should locked-test metrics not be used repeatedly for model selection?

## Pass Criteria

Minimum pass:

- Experiment runs are stored
- Overall and slice metrics are recorded
- Metric split names are recorded
- Schema version/hash, preprocessing pipeline version, split version, random seed, and code version/commit are recorded
- Markdown report compares at least two runs
- Error notes are included

Strong pass:

- Report includes a ship/no-ship recommendation
- Regression checks are explicit
- You can explain the next experiment you would run

## Repetition Drill

For each metric change, decide ship, reject, or investigate:

```text
Overall precision improves, high-risk slice recall drops.
Overall accuracy improves, false negatives double.
RAG groundedness improves, latency triples.
Tool-call accuracy improves, unauthorized tool attempts increase.
```
