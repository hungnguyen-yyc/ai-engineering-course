# Module 04: First Classifier

## Goal

Train and evaluate your first binary classifier in .NET.

By the end of this module, you should be able to explain:

- What binary classification means
- Why a baseline matters
- How train/validation/test splits work
- How to read a confusion matrix
- Why accuracy alone can be misleading
- What overfitting, underfitting, class imbalance, and model selection mean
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


### Intuition and Failure Modes

Binary classification is useful when the product needs to separate cases into two groups: urgent or not urgent, anomalous or normal, target hit first or stop hit first.

The model usually learns a score, not a moral truth. A score near 0.80 means "this looks more like positive examples than negative examples under the learned pattern." The product still decides what threshold is safe.

How it breaks: if you treat the predicted class as certain, you will over-trust borderline cases. Always keep the underlying score available for evaluation and product logic.

## Lesson 2: Baselines

A baseline is the simplest useful comparison.

Examples:

```text
Always predict not urgent.
Predict urgent when customer tier is Enterprise.
Predict anomalous when level is error.
```

If your trained model cannot beat a simple baseline, you have learned something important. Either the features are weak, the label is noisy, the model choice is poor, or the evaluation setup is wrong.


### Intuition and Failure Modes

A baseline keeps you honest. It answers: "What would happen if we did the simplest thing?" If your model cannot beat that, the model is not yet adding value.

For imbalanced data, the baseline can be surprisingly strong by accuracy. If only 2 percent of tickets are urgent, "always not urgent" is 98 percent accurate but useless for finding urgent tickets.

Useful baselines include always-majority-class, simple business rules, or one strong feature threshold. Your model should beat the baseline on the metric that matches the product decision.

## Lesson 3: Model Families and Failure Modes

You do not need to master every algorithm now, but you should know the basic families.

| Family | Plain Meaning | Common Use |
|---|---|---|
| Logistic regression | Learns a weighted boundary for classification | Strong baseline for tabular data |
| Linear regression | Learns a weighted numeric prediction | Numeric prediction baseline |
| Decision trees | Splits data by feature rules | Explainable baseline, can overfit |
| Random forests | Many trees averaged together | Robust tabular baseline |
| Gradient-boosted trees | Trees built sequentially to fix errors | Strong tabular performance |

Loss function:

```text
The training objective the algorithm tries to minimize.
```

Overfitting:

```text
The model memorizes training patterns that do not generalize.
```

Underfitting:

```text
The model is too simple or poorly trained to capture useful patterns.
```

Regularization:

```text
A constraint that discourages overly complex models.
```

Class imbalance:

```text
One class is much more common than the other.
```

Example:

```text
If only 2% of tickets are urgent, a model can be 98% accurate by predicting "not urgent" for everything.
```

That is why accuracy alone can be a trap.


### Intuition and Failure Modes

Model families make different assumptions. Linear models are often strong, simple baselines. Tree-based models can capture feature interactions. Boosted trees can be powerful on tabular data but still need careful evaluation.

The loss function is the training target. It is not always the same as the business target. A model can optimize its training objective and still be wrong for the product if the metric or threshold is poorly chosen.

How it breaks: overfitting looks like excellent training performance and weak validation performance. Underfitting looks weak everywhere. Class imbalance can hide both because a lazy model may still get high accuracy.

## Lesson 4: Train, Validation, and Test Split

Training data teaches the model. Validation data helps choose thresholds, hyperparameters, and model versions. Test data is the locked final check.

```text
All examples
-> training set: model learns
-> validation set: choose threshold/model settings
-> test set: final honest report
```

For ordinary non-time-based data, a random split can be acceptable. For time-dependent data, use Module 9's time-based validation instead.

Do not tune your model repeatedly on the same test set and then pretend it is still an honest final exam.

Minimum discipline:

```text
Use validation data for choices.
Use test data once for final reporting.
```


### Intuition and Failure Modes

The split protects the evaluation from self-deception. Training data teaches the model. Validation data helps make choices. Test data is the locked final check.

The validation set is where you are allowed to compare models, tune thresholds, and adjust features. Every time you use the test set to make a choice, it becomes less like a final exam and more like another training signal.

How it breaks: if you repeatedly tune based on test results, the final score becomes optimistic. In real deployment, the model may perform worse because you accidentally optimized for that one test set.

## Lesson 5: Confusion Matrix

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


### Intuition and Failure Modes

The confusion matrix turns abstract accuracy into concrete mistakes. It asks exactly what happened to positives and negatives.

False positives and false negatives usually have different costs. A false positive urgent ticket may create extra work. A false negative urgent ticket may violate an SLA. In trading, a false positive can cost money, while a false negative can mean missed opportunity.

Practical habit: after every classifier run, inspect at least a few false positives and false negatives. Metrics tell you how many. Examples tell you why.

## Lesson 6: Precision, Recall, AUROC, and PR-AUC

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

AUROC is a threshold-independent ranking metric. It can be useful, but it can look optimistic when the positive class is rare.

PR-AUC focuses on precision and recall across thresholds. It is often more informative for imbalanced problems such as fraud, incident detection, or rare urgent tickets.

For this first classifier, report precision and recall clearly. Add AUROC or PR-AUC when your ML.NET trainer and dataset make that practical.


### Intuition and Failure Modes

Precision asks whether positive predictions are trustworthy. Recall asks whether real positives are being caught. You often trade one for the other by moving the threshold.

AUROC measures ranking quality across thresholds. It is useful, but it can look better than the product experience when positives are rare. PR-AUC focuses more directly on the positive class, which is often what you care about in rare-event problems.

Common misconception: there is no universally best metric. The right metric depends on what the product does with the prediction and which mistake is more expensive.

### Worked Numeric Walkthrough: Confusion Matrix to Metrics

Suppose the locked test set has 100 tickets.

```text
Actual urgent tickets:      20
Actual non-urgent tickets:  80
Model predicted urgent:     25
Correct urgent predictions: 15
```

That gives:

| Metric Piece | Count | Meaning |
|---|---:|---|
| TP | 15 | predicted urgent and actually urgent |
| FP | 10 | predicted urgent but actually not urgent |
| FN | 5 | predicted not urgent but actually urgent |
| TN | 70 | predicted not urgent and actually not urgent |

Visual layout:

```text
                    Actual urgent   Actual not urgent
Predicted urgent          TP=15             FP=10
Predicted not urgent      FN=5              TN=70
```

Now calculate:

```text
Accuracy  = (TP + TN) / total = (15 + 70) / 100 = 0.85
Precision = TP / (TP + FP)    = 15 / 25       = 0.60
Recall    = TP / (TP + FN)    = 15 / 20       = 0.75
F1        = 2PR / (P + R)     = 2*.60*.75 / 1.35 = 0.67
```

C# bridge:

```csharp
public sealed record BinaryMetrics(
    int TruePositive,
    int FalsePositive,
    int FalseNegative,
    int TrueNegative)
{
    public double Precision => TruePositive + FalsePositive == 0
        ? 0
        : TruePositive / (double)(TruePositive + FalsePositive);

    public double Recall => TruePositive + FalseNegative == 0
        ? 0
        : TruePositive / (double)(TruePositive + FalseNegative);
}
```

Check yourself:

```text
If the threshold increases, which count usually goes down: FP, FN, or both?
If urgent tickets are rare, why can accuracy look good while recall is poor?
Which error is worse for your chosen product?
```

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

- `starter-data/tickets.csv` for support ticket urgent vs not urgent
- `starter-data/events.jsonl` for log anomalous vs normal
- `starter-data/scanner-snapshots.csv` for Target1 hit before StopLoss

Required behavior:

1. Load a clean dataset.
2. Create a simple baseline.
3. Train an ML.NET binary classifier.
4. Split into train, validation, and locked test sets, or explain why a tiny fixture uses a simplified split.
5. Use stratified splitting or explicitly report why the split preserves enough positive/negative examples for the exercise.
6. Choose threshold or model settings using validation data.
7. Evaluate final results on locked test data.
8. Print confusion matrix values.
9. Print accuracy, precision, recall, F1, class balance, and minority-class support counts.
10. Compare training vs validation metrics to identify overfitting or underfitting.
11. Add AUROC or PR-AUC if available; if not, explain why precision/recall is the primary metric.
12. Write a short markdown report explaining false positives, false negatives, overfitting risk, and class imbalance.

## Assessment

You pass this module when you can:

- Explain what the positive class is
- Explain what baseline you used
- Read a confusion matrix without guessing
- Explain why accuracy is not enough
- Explain which split was used for training, validation, and final test
- Explain one model family you used or considered
- Explain which error is more costly for your product scenario

## Short-Answer Assessment

1. What is a binary classifier?
2. Why should you build a baseline?
3. What is a false positive in your chosen dataset?
4. What is a false negative in your chosen dataset?
5. When might recall matter more than precision?
6. Why should an AI score not directly become an irreversible action?
7. What is the difference between validation data and test data?
8. What is class imbalance?

## Pass Criteria

Minimum pass:

- Classifier runs locally
- Baseline and trained model are both evaluated
- Confusion matrix is printed
- Train/validation/test discipline is used or the simplified-fixture exception is explained
- Split preserves enough positive/negative examples or explains the fixture limitation
- Minority-class support counts are reported
- Training vs validation metrics are compared for overfitting/underfitting
- Report explains at least one false positive and one false negative
- Report explains class balance and overfitting risk

Strong pass:

- You compare multiple thresholds
- You explain the product consequence of each threshold
- You compare at least two model families or trainer settings
- You include AUROC or PR-AUC when available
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
