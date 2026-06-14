# Module 04: First Classifier

## Goal

Train and evaluate your first binary classifier in .NET.

By the end of this module, you should be able to explain:

- What binary classification means
- Why a baseline matters
- How train/test splits work
- How to read a confusion matrix
- Why accuracy alone can be misleading
- How false positives and false negatives create product risk

## Why This Module Matters

A classifier answers a category question.

```text
Is this ticket urgent?
Is this log anomalous?
Is this setup likely to hit Target1 before StopLoss?
```

The beginner trap is to celebrate a high accuracy score without asking what the model got wrong. In AI engineering, the errors are often more important than the headline score.

## Default Implementation Stack

- C#
- .NET 8 or newer
- ML.NET for the classifier
- xUnit for deterministic data and metric helpers
- CSV or SQLite dataset from Module 3

## Lesson 1: Binary Classification

Binary classification predicts one of two classes.

Examples:

| Problem | Positive Class | Negative Class |
|---|---|---|
| Support ticket urgency | urgent | not urgent |
| Log anomaly | anomalous | normal |
| Trading setup | target hit first | stop hit first |

The model usually outputs a score or probability-like value. The product then chooses a threshold.

```text
score >= 0.70 -> urgent
score < 0.70 -> not urgent
```

The threshold is a product decision, not just a model detail.

## Lesson 2: Baselines

A baseline is the simplest useful comparison.

Examples:

```text
Always predict not urgent.
Predict urgent when customer tier is Enterprise.
Predict anomalous when level is error.
```

If your trained model cannot beat a simple baseline, you have learned something important. Either the features are weak, the label is noisy, the model choice is poor, or the evaluation setup is wrong.

## Lesson 3: Train/Test Split

Training data teaches the model. Test data checks whether the learned pattern generalizes.

```text
All examples
-> training set: model learns
-> test set: model is evaluated on examples it did not train on
```

For ordinary non-time-based data, a random split can be acceptable. For time-dependent data, use Module 9's time-based validation instead.

Do not tune your model repeatedly on the same test set and then pretend it is still an honest final exam.

## Lesson 4: Confusion Matrix

For binary classification, predictions fall into four groups:

| Result | Meaning |
|---|---|
| True positive | Predicted urgent, actually urgent |
| False positive | Predicted urgent, actually not urgent |
| True negative | Predicted not urgent, actually not urgent |
| False negative | Predicted not urgent, actually urgent |

Example:

```text
100 tickets
20 actually urgent
Model flags 25 urgent
15 are true positives
10 are false positives
5 are false negatives
70 are true negatives
```

Accuracy:

```text
(15 + 70) / 100 = 85%
```

But the 5 false negatives might be painful if missed urgent tickets break customer trust.

## Lesson 5: Precision and Recall

Precision asks:

```text
When the model says positive, how often is it right?
```

Recall asks:

```text
Of all true positives, how many did the model catch?
```

Support example:

- High precision: fewer false alarms
- High recall: fewer missed urgent tickets

Trading example:

- High precision may matter more for showing fewer but stronger candidates
- High recall may matter more for research so you do not miss many possible setups

There is no universal best metric. The product risk chooses the metric.

## Worked Example: Urgent Ticket Classifier

Input row:

```text
CustomerTier=Enterprise
ProductArea=Billing
SubjectLength=42
BodyLength=720
HasErrorCode=true
```

Label:

```text
EscalatedWithin24h=true
```

Baseline:

```text
Predict urgent when CustomerTier is Enterprise.
```

Classifier:

```text
Use multiple features to estimate urgency score.
```

Product decision:

```text
If score >= 0.75, place in urgent review queue.
```

Safety rule:

```text
Never auto-close a ticket because the model says it is not urgent.
```

## Assignment: Train a Binary Classifier

Build a .NET classifier using ML.NET.

Recommended datasets:

- Support ticket urgent vs not urgent
- Log anomalous vs normal
- Trading setup Target1 hit before StopLoss

Required behavior:

1. Load a clean dataset.
2. Create a simple baseline.
3. Train an ML.NET binary classifier.
4. Evaluate on held-out data.
5. Print confusion matrix values.
6. Print accuracy, precision, recall, and F1.
7. Write a short markdown report explaining false positives and false negatives.

## Assessment

You pass this module when you can:

- Explain what the positive class is
- Explain what baseline you used
- Read a confusion matrix without guessing
- Explain why accuracy is not enough
- Explain which error is more costly for your product scenario

## Short-Answer Assessment

1. What is a binary classifier?
2. Why should you build a baseline?
3. What is a false positive in your chosen dataset?
4. What is a false negative in your chosen dataset?
5. When might recall matter more than precision?
6. Why should an AI score not directly become an irreversible action?

## Pass Criteria

Minimum pass:

- Classifier runs locally
- Baseline and trained model are both evaluated
- Confusion matrix is printed
- Report explains at least one false positive and one false negative

Strong pass:

- You compare multiple thresholds
- You explain the product consequence of each threshold
- You include tests for metric calculations

## Repetition Drill

Given this result:

```text
True positives: 30
False positives: 10
False negatives: 20
True negatives: 140
```

Answer:

1. How many examples were actually positive?
2. How many examples did the model predict positive?
3. Is recall perfect?
4. Which error type would hurt more in a medical triage app?
5. Which error type might hurt more in a low-risk notification app?
