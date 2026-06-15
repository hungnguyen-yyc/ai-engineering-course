# Module 10: ML.NET Pipelines and Model Artifacts

## Goal

Train reproducible ML.NET models and save artifacts that can be loaded by applications.

By the end of this module, you should be able to explain:

- What an ML.NET pipeline does
- How transforms and trainers fit together
- What model schema means
- Why model artifacts need metadata
- Why schema hashes, seeds, package versions, thresholds, and calibration notes matter
- How reproducibility affects deployment and debugging

## Why This Module Matters

Training a model once in a console app is not enough. A production-minded AI system needs to know:

```text
Which dataset trained this model?
Which features were used?
Which trainer and settings were used?
Which metrics were observed?
Where is the saved artifact?
Can the app load it again?
```

The model file and its metadata are a unit.

## Default Implementation Stack

- C#
- .NET 8 or newer
- ML.NET
- JSON metadata file
- xUnit for artifact and schema checks where practical

## Lesson 1: ML.NET Pipeline

An ML.NET pipeline is a sequence of steps.

```text
Load data
-> transform columns
-> train model
-> evaluate model
-> save model
```

Example transforms:

- Concatenate numeric features
- Encode categorical values
- Normalize numeric values
- Featurize text

Trainer:

```text
The algorithm that learns from the transformed data.
```

## Lesson 2: IDataView

ML.NET uses `IDataView` as a data abstraction.

It lets ML.NET handle data consistently whether it came from:

- CSV
- in-memory objects
- database extracts
- transformed pipelines

You should still keep typed input classes because they make the application boundary easier to understand.

## Lesson 3: Model Schema

Schema describes the columns the model expects.

Example:

```text
Input columns:
  CustomerTier
  ProductArea
  BodyLength
  HasErrorCode

Output columns:
  PredictedLabel
  Score
  Probability
```

If serving code sends different columns or different meanings, predictions may be wrong even if the app compiles.

## Lesson 4: Model Metadata

A saved model should be accompanied by metadata.

Example:

```json
{
  "modelVersion": "ticket-urgency-v1",
  "trainedAtUtc": "2026-06-14T18:00:00Z",
  "datasetVersion": "support-ticket-urgency-v1",
  "featureSetVersion": "features-v1",
  "inputSchemaHash": "sha256:example",
  "codeVersion": "git-commit-or-release",
  "packageVersions": {
    "ML.NET": "record-installed-version"
  },
  "trainer": "FastTree",
  "trainerParameters": {
    "seed": 42
  },
  "decisionThreshold": 0.70,
  "calibrationNotes": "Threshold selected on validation data.",
  "metrics": {
    "precision": 0.74,
    "recall": 0.68
  }
}
```

This metadata helps later modules serve, compare, monitor, and roll back models.

## Lesson 5: Reproducibility

Reproducibility means you can explain how a model was created and recreate it closely enough to debug or improve it.

Minimum reproducibility habits:

- Save dataset version
- Save feature set version
- Save trainer and important settings
- Save random seed when available
- Save schema hash
- Save package/code versions
- Save threshold and calibration notes
- Save metric report
- Save code commit if using git
- Keep generated artifacts outside source files

## Deep Dive: Model Files Are Not Enough

An ML.NET model artifact is only useful if you can explain what produced it and how to load it safely. The model file, schema, metadata, threshold, metrics, and preprocessing state form one unit.

### Lesson 1: ML.NET Pipeline

An ML.NET pipeline chains transforms and a trainer. Transforms convert raw columns into model-ready representation. The trainer learns from those transformed columns.

The pipeline matters because it is the bridge between your application DTOs and the algorithm. If the pipeline changes, the meaning of the model changes.

How it breaks: a model trained with one set of transforms is served with input shaped another way. The app may run, but predictions no longer mean what the evaluation said they meant.

### Lesson 2: IDataView

`IDataView` is ML.NET's common data shape. It lets the library stream and transform data efficiently, but it can feel abstract compared with normal C# objects.

Keep typed records at your app boundary and convert into `IDataView` near the training pipeline. That gives you both clarity and ML.NET compatibility.

Common misconception: using `IDataView` means you can ignore schema. In reality, schema becomes more important because errors can be subtle.

### Lesson 3: Model Schema

The schema describes expected inputs and produced outputs. It is the contract between training and serving.

A schema mismatch is not only a compile problem. It can be a meaning problem. A column called `Score` may exist, but if the feature order or encoding changed, the prediction is not comparable.

How it breaks: a serving endpoint accepts a new category or renamed field without matching training behavior. The model responds, but the response is not trustworthy.

### Lesson 4: Model Metadata

Metadata is the model's memory. It records dataset version, feature version, trainer, settings, seed, schema hash, metrics, threshold, calibration notes, code version, and package versions.

This is what lets you answer "what changed?" when a new model behaves differently. Without metadata, every investigation starts from archaeology.

How it breaks: `model.zip` gets copied around without context. Later, no one knows whether it was trained on synthetic data, production-like data, old features, or a different threshold.

### Lesson 5: Reproducibility

Perfect bit-for-bit reproducibility is not always realistic, but engineering reproducibility is still required. You should be able to recreate the training conditions closely enough to debug and compare.

Save generated artifacts outside source files, but keep metadata and commands close enough that another developer can reproduce the run.

How it breaks: a model is deployed from a local folder, then overwritten by a later experiment. Rollback and comparison become impossible.

## Worked Example: Saving a Classifier

Training output:

```text
artifacts/
  ticket-urgency-v1/
    model.zip
    metadata.json
    metrics.md
```

The API in Module 11 should load `model.zip` and expose `modelVersion` from `metadata.json`.

## Assignment: Train and Save a Model Artifact

Build a training app that saves a model and metadata.

Required behavior:

1. Load a dataset.
2. Build an ML.NET pipeline.
3. Train a model.
4. Evaluate the model.
5. Save `model.zip`.
6. Save `metadata.json`.
7. Save a markdown metric report.
8. Include schema hash, feature version, trainer parameters, seed where available, package/code version, threshold, and calibration notes in metadata.
9. Include model version, dataset version, metrics, code/package versions, and random seed or explicit "not available" note.
10. Add a contract test that fails on schema mismatch.
11. Load the saved model and run one smoke-test prediction.
12. Document rollback to the previous known-good artifact.

## Assessment

You pass this module when you can:

- Explain your pipeline steps
- Explain what features the model expects
- Explain what is inside the metadata file
- Explain why model version matters
- Explain how schema mismatch would be detected
- Explain how rollback would work
- Load the saved model successfully

## Short-Answer Assessment

1. What is an ML.NET transform?
2. What is a trainer?
3. Why does model schema matter?
4. Why should metrics be saved with the model?
5. What could go wrong if serving code uses a different feature definition from training code?
6. Why should a decision threshold be saved with the artifact?

## Pass Criteria

Minimum pass:

- Training app creates a model artifact
- Metadata file is saved
- Metadata includes model version, dataset version, feature version, schema hash, trainer parameters, random seed or note, metrics, code/package versions, and threshold/calibration notes
- Schema mismatch contract test exists
- Saved model can be loaded
- Smoke prediction runs
- Rollback target is documented

Strong pass:

- Artifact metadata can be compared automatically between two runs
- Report includes baseline comparison
- Artifact folder is clean and reproducible

## Repetition Drill

Place each item in dataset, feature set, model artifact, or serving API:

```text
Raw ticket rows
BodyLength feature definition
model.zip
metadata.json
POST /predict
Precision on validation set
CustomerTier column
```
