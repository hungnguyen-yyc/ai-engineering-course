# Module 1: AI Engineering Orientation

## Goal

Build the mental model for industry AI engineering, then optionally map it onto the stock automation system as one concrete example.

The goal of the full course is to become qualified for industry-standard AI engineering work by building real AI systems end to end.

By the end of this module, you should be able to explain:

- What AI engineering is
- How AI, ML, deep learning, LLMs, and agents relate
- What features and labels are
- Why a prediction is not the same thing as a decision
- Why rule-based systems and learned models are different
- Why AI systems need evaluation, safety gates, and monitoring
- How project data, product decisions, and feedback loops connect

## Lesson 0: Our Course Goal

AI engineering is not just using ChatGPT, training a model once, or knowing buzzwords. An industry AI engineer can take an ambiguous product goal and turn it into a reliable AI-backed system.

That means practicing the full loop:

```text
Product problem
-> AI task definition
-> Data collection
-> Feature and label design
-> Model or LLM design
-> Evaluation
-> Integration
-> Monitoring
-> Iteration
```

The existing ML projects and stock automation app are optional learning assets. We can inspect them, learn from them, keep useful pieces, replace them, or ignore them for a module. For learning, a clean simple implementation is often better than starting inside a large inherited one.

Our standard is industry readiness, not project-specific familiarity.

## Lesson 1: What AI Engineering Means

AI engineering is the work of building software systems that use AI models reliably.

It includes:

- Defining the problem clearly
- Finding or creating useful data
- Building datasets
- Creating features and labels
- Training or selecting models
- Evaluating model behavior
- Integrating AI into apps and services
- Designing human review and safety constraints
- Monitoring quality after deployment
- Improving the system from feedback

A data scientist might focus mostly on experiments and analysis. A backend engineer might focus mostly on services, databases, APIs, and reliability. An AI engineer sits between those worlds.

An AI engineer asks:

```text
What should the AI do?
What data does it need?
How do we know if it works?
How does it fail?
How does the product use the result safely?
How do we monitor it after shipping?
```

## Lesson 2: AI, ML, Deep Learning, LLMs, and Agents

These terms overlap, but they are not the same thing.

| Term | Plain meaning | Example |
|---|---|---|
| AI | Software that performs tasks that seem intelligent | A system that recommends which support tickets are urgent |
| Machine learning | AI that learns patterns from examples | Predict whether a trade setup will succeed |
| Deep learning | ML using large neural networks | Image recognition or speech transcription |
| LLM | A deep learning model trained to understand and generate text/code | Summarize a trade plan or answer docs questions |
| Agent | An AI system that can plan, use tools, and take steps toward a goal | Inspect data, run checks, summarize findings, ask for approval |

A simple way to remember it:

```text
AI is the big category.
ML is one way to build AI.
Deep learning is one way to build ML.
LLMs are a major kind of deep learning model.
Agents are systems that wrap models with tools, memory, and workflows.
```

### Example

A stock scanner with fixed rules is AI-adjacent but not necessarily ML:

```text
If actionability >= 70 and weekly aligned, show candidate.
```

A trained model is ML:

```text
Given past examples, predict probability that Target1 is reached before StopLoss.
```

An LLM feature might explain the setup:

```text
Given structured ticker data, write a concise risk-aware summary.
```

An agent might perform a workflow:

```text
Check scanner results, retrieve chart data, compare trade-plan rules, produce a watchlist recommendation, and refuse order placement without approval.
```

## Lesson 3: Inputs, Outputs, Features, and Labels

Most ML projects start with examples. Each example usually has inputs and an answer.

```text
Inputs -> Model -> Prediction
```

In supervised learning, we call the input columns **features** and the answer column the **label**.

### Feature

A feature is information the model is allowed to use when making a prediction.

Examples:

- Current price
- Volume
- RSI
- Sentiment score
- Market regime
- Number of days until earnings
- Customer age
- Email subject length
- Support ticket category

### Label

A label is the thing we want the model to learn to predict.

Examples:

- Did the trade hit Target1?
- Did the customer churn?
- Was the email spam?
- Was the transaction fraudulent?
- Did the delivery arrive late?

### Tiny Trading Example

| Symbol | Date | SentimentScore | MomentumQuality | WeeklyAligned | WasTarget1HitWithin10Days |
|---|---|---:|---:|---|---|
| AAPL | 2026-05-01 | 72 | 0.81 | true | true |
| MSFT | 2026-05-01 | 51 | 0.22 | false | false |
| NVDA | 2026-05-01 | 80 | 0.74 | true | true |

Features:

```text
SentimentScore
MomentumQuality
WeeklyAligned
```

Label:

```text
WasTarget1HitWithin10Days
```

The model learns from many rows like this.

### Important Rule

A feature must be available at prediction time.

This is safe:

```text
SentimentScore known at market close on May 1
```

This is not safe:

```text
HighestPriceNext10Days
```

Why? Because that future information would not be known when making the decision. This mistake is called **lookahead bias**, and it is one of the most dangerous errors in trading AI.

## Lesson 4: Prediction vs Decision

A prediction is the model output.

A decision is what the product does with that output.

They are related, but not the same.

```text
Prediction: This setup has a 72% probability of success.
Decision: Add to watchlist, alert user, place simulated trade, reject trade, or do nothing.
```

Why this matters:

- Predictions are probabilistic.
- Decisions have costs.
- Different workflows need different risk tolerance.
- A good prediction can still lead to a bad decision if sizing, timing, or risk is wrong.

### Example: Same Prediction, Different Decisions

Suppose a model says:

```text
AAPL setup success probability: 68%
```

Possible decisions:

| Workflow | Decision | Why |
|---|---|---|
| Scanner | Show candidate | Low risk, just information |
| Watchlist | Add alert | Still low risk |
| Human review | Show explanation | Human decides |
| Paper AutoTrader | Simulate entry | Useful for testing |
| Live AutoTrader | Probably reject unless more checks pass | Real money risk |

This is why AutoTrader needs stricter thresholds than a scanner. The scanner helps you look. AutoTrader acts.

## Lesson 5: Rules vs Learned Models

A rule is written directly by a human.

```text
If SentimentScore > 60, mark VPA bullish.
```

A learned model discovers patterns from examples.

```text
When SentimentScore is high, MomentumQuality is clean, WeeklyAligned is true, and earnings are far away, successful trades are more likely.
```

Rules are useful because they are:

- Clear
- Debuggable
- Easy to constrain
- Good for safety and business logic

Models are useful because they can:

- Learn interactions between signals
- Rank many candidates
- Adapt from historical outcomes
- Detect patterns that are hard to hand-code

A mature AI product often combines both:

```text
Model predicts opportunity quality.
Rules enforce safety, permissions, and product behavior.
```

### Example

Model:

```text
Probability of Target1 hit: 74%
```

Rules:

```text
Reject if earnings within 3 days.
Reject if R:R < 1.5.
Reject if position size exceeds risk limit.
Require approval before live order.
```

The model helps judge opportunity. The rules control action.

## Lesson 6: Feedback Loops

AI systems improve from feedback.

A feedback signal tells us what happened after a prediction or decision.

Examples:

- Did Target1 hit?
- Did StopLoss hit first?
- What was P&L?
- What was max favorable excursion?
- What was max adverse excursion?
- Did the user accept or reject the recommendation?
- Did an alert lead to a useful action?

In stock automation, the trade journal is valuable because it can turn decisions into future training examples.

```text
Prediction made on entry date
-> Trade outcome happens later
-> Journal records result
-> Result becomes label for future model training
```

This is one reason production AI is not just model training. You need the app to capture the right evidence over time.

## Lesson 7: How We Treat Existing ML Code

We will use three modes:

| Mode | When we use it | Example |
|---|---|---|
| Scratch | Learning a concept for the first time | Build a tiny classifier from a CSV |
| Reference | Understanding how an existing system solved something | Read feature engineering code |
| Integration | Shipping a learned concept into an app | Add a prediction DTO or dashboard panel |

This prevents a common learning trap: opening a complex existing ML system too early and memorizing its shape without understanding why it exists.

The course is not “learn this repo’s ML code.”

The course is “learn AI engineering to industry standard, using projects when helpful.”

## Lesson 8: Example Project Opportunities

Good early AI opportunities, using stock automation only where helpful:

- Rank scanner results by probability of follow-through.
- Predict whether Target1 will be hit before StopLoss.
- Predict whether a setup should be watchlisted.
- Explain why a setup is strong, weak, or unsafe.
- Summarize watchlist and alerts into review notes.
- Detect model drift and strategy degradation.

Other non-trading examples we may use when better:

- Classify support tickets by urgency.
- Build a document Q&A assistant over course notes.
- Predict customer churn from tabular data.
- Extract structured data from messy text.
- Build an agent that reviews a pull request.
- Monitor model drift on a simple production-like dataset.

Risky or advanced opportunities:

- Fully automated live order placement based only on AI confidence.
- Letting an LLM invent analysis without structured data.
- Training on future-leaking labels.
- Deploying a model without walk-forward validation.
- Letting an agent take irreversible actions without approval.

## Deep Dive: Building AI Engineering Intuition

This module is the map for the rest of the course. The important idea is not "learn every AI technique." The important idea is "turn ambiguous AI hopes into engineered systems with clear data, clear behavior, clear failure modes, and clear controls."

### Lesson 0: Our Course Goal

The full loop matters because each step creates evidence for the next one. A product problem tells you what outcome matters. The AI task defines what the model or LLM should produce. The dataset makes that task learnable or testable. Evaluation tells you whether the system works well enough for the product. Monitoring tells you whether it keeps working after the real world changes.

Think of this like a .NET service lifecycle. You would not ship an API because one method worked once on your machine. You define the contract, validate inputs, test behavior, log failures, deploy carefully, and watch production. AI engineering adds model behavior and data quality to that same discipline.

How it breaks: teams often start at "train a model" or "call an LLM" before defining the product decision. That creates demos that look smart but cannot be judged, trusted, or improved.

### Lesson 1: What AI Engineering Means

AI engineering sits between backend engineering, data work, and product judgment. You are not only asking "can a model predict this?" You are asking "what should happen when it is uncertain, wrong, stale, expensive, unsafe, or unavailable?"

For a C# developer, the closest analogy is building a service around an unreliable dependency. The model is powerful, but it is still a dependency with latency, cost, versioning, failure cases, and output validation needs.

Common misconception: AI engineering is not just prompt writing or model training. Prompting and training are tools. The job is the whole system that turns model output into useful, safe product behavior.

### Lesson 2: AI, ML, Deep Learning, LLMs, and Agents

The terms form a stack, but real products often combine them. A ticket triage system might use rules for routing, ML for urgency scoring, an LLM for summaries, retrieval for policy grounding, and an agent-like workflow for multi-step investigation.

The practical question is: who chooses the next action? In classic ML, the product usually decides how to use a score. In an LLM feature, the model generates text or structure. In an agent workflow, the model may choose tools or steps under constraints. As model freedom increases, your guardrails, tests, logs, and approval gates must become stricter.

How it breaks: calling something an "agent" can hide risk. A chatbot that can only answer questions is very different from a workflow that can call tools, change records, or trigger notifications.

### Lesson 3: Inputs, Outputs, Features, and Labels

Features are not just "columns in a file." They are promises about what information the model is allowed to know at prediction time. Labels are not just answers. They define what success means.

If the label is poorly chosen, the model can learn the wrong target. If features include future information, the model can look excellent offline and fail immediately in real use. This is why feature and label design is more important than trying many algorithms early.

Worked intuition: if you predict whether a ticket will escalate, `CreatedAt`, `CustomerTierAtCreation`, and initial error code may be safe features. `AssignedEngineerAfterEscalation` is not safe because it happens after the event you are trying to predict.

### Lesson 4: Prediction vs Decision

A prediction describes estimated likelihood. A decision changes the world. Confusing the two is one of the fastest ways to build unsafe AI.

The same score can support different decisions depending on impact. A 70 percent confidence score may be fine for sorting a list, weak for emailing a customer, and unacceptable for placing a live trade.

How it breaks: teams often optimize the model score and forget the action threshold. The result is a model that is "accurate" in a report but too noisy, too risky, or too expensive inside the product.

### Lesson 5: Rules vs Learned Models

Rules express known policy. Models estimate patterns from data. A strong system usually uses both because they solve different problems.

Use a model when the pattern is too complex to hand-code or when ranking matters. Use rules when the behavior must be explicit, auditable, or non-negotiable. For example, a model may rank candidate trades, but a rule should still block trades during known unsafe conditions.

Common misconception: replacing rules with AI is not progress by itself. Often the best design is "model suggests, rules constrain, human approves when impact is high."

### Lesson 6: Feedback Loops

Feedback is how an AI product becomes a learning system instead of a one-time experiment. Every prediction should ideally create a trail: what the model saw, what it predicted, what decision was made, and what happened later.

This does not mean retraining automatically after every event. It means capturing trustworthy evidence so future evaluation, retraining, and debugging are possible.

How it breaks: if the app only stores final decisions and not the original prediction context, you cannot later tell whether the model was wrong, the threshold was wrong, or the user overrode the recommendation.

### Lesson 7: How We Treat Existing ML Code

Existing code can be useful and dangerous at the same time. It can show realistic architecture, but it can also hide the reason behind each choice.

Scratch mode builds intuition. Reference mode prevents reinventing everything. Integration mode turns learning into portfolio-quality work. The skill is knowing which mode you are in.

Rule of thumb: if you cannot explain a concept in a toy version, do not start by modifying the production-shaped version.

### Lesson 8: Example Project Opportunities

Good AI opportunities have a clear input, a clear output, a measurable quality target, and a safe product action. Bad AI opportunities usually start with a vague verb like "optimize," "understand," or "automate" without saying what decision changes.

When choosing examples in this course, prefer tasks where a wrong answer is visible and containable. Ranking scanner candidates, classifying support tickets, or summarizing known documents are good learning surfaces. Irreversible automation without approval is not.

How it breaks: a project can be technically impressive but educationally weak if you cannot measure whether it helped. This course favors measurable, inspectable systems over flashy demos.

## Worked Example: Turning a Product Goal Into an AI Task

Product goal:

```text
Help a user find the best trade setups faster.
```

Bad AI task:

```text
Use AI to pick stocks.
```

Better AI task:

```text
Rank scanner candidates by probability that Target1 is hit before StopLoss within 10 trading days, using only data available at scan time.
```

Why the better version works:

| Piece | Answer |
|---|---|
| Input | Scanner/ticker analysis snapshot |
| Features | Scores, trend, options, risk/reward, market regime |
| Label | Target1 hit before StopLoss within 10 trading days |
| Output | Probability or ranking score |
| Evaluation | Precision, recall, profit simulation, calibration |
| Product decision | Rank scanner results or suggest watchlist item |
| Safety gate | No auto-order from model alone |

This is the AI engineering habit: make vague ideas measurable, testable, and safe.

## Assignment

     You can use stock automation, or choose another domain if it feels clearer.

Use this template:

```text
Product goal: to utilize all the features, data, functionalities in stock automation projects to build an AI that can detect A+ setups like a real pro trader. To do that we'll rank swing-trade scanner candidates by probability that Target1 is reached before StopLoss within 10 trading days, using only data available at scan time..

User problem: there are so many things can be used to train. We can use VPA, technical indicators, etc. we can even use option data but they're limited and take time to load.

AI task: We want to use AI in Stock Automation project, its task is that once the scanner loads all eligible tickers data, AI will scan those tickers then confidentally determine which ones likely to have A+ setup.

Inputs available at prediction time: historical stock price (dated back to 3 or even more years), technical indicators (using stock indicators from Dave Skender), option data.

Features: SentimentScore, OptionSentimentScore, MomentumQuality, SectorRelativeStrength, ActionabilityScore, RiskRewardRatio, WeeklyAligned, EarningsRiskFlag, MarketRegime, DistanceToEntryAtr.

Label or desired output: Target1HitBeforeStopWithin10Days: true/false.

Prediction: Probability that Target1 is hit before StopLoss within 10 trading days.

Decision the product might make: Rank candidate higher/lower in the scanner. No auto-trading.

Feedback signals: Target1 hit, StopLoss hit, P&L, MFE, MAE, hold duration, user accepted/rejected.

Evaluation metrics: Precision, recall, AUC, calibration, profit simulation, false-positive rate.

Safety constraints: never place live orders from AI score alone.

First AI feature I would build: AI scanner ranker for swing candidates.

Why this feature is safe enough to start: because it doesn't affect real trading and would not cost portfolio anything. It only adds new point of preference.
```

## Practice Questions

Answer these after reading the module.

1. What is the difference between a feature and a label? a feature is input available at prediction time; a label is the historical answer we train against.
2. What is the difference between a prediction and a decision? prediction is the output that AI compute after receiving some input. The decision is what to do with the output.
3. Why is a rule-based confluence system not the same thing as a trained ML model? A rule-based confluence system follows human-written logic, such as “if score > 60, bullish.” A trained ML model learns patterns from historical examples. Rules are explicit; ML is learned from data.
4. Why would AutoTrader require stricter AI thresholds than the scanner? AutoTrader can place trades and lose money, so false positives have direct financial cost. Scanner is lower risk because it only ranks or surfaces candidates.
5. Where can trade journal data become useful for AI? the evaluation, the action and the outcome from journal data can be used to train AI.
6. What does lookahead bias mean? future information leaks into the features or evaluation process.
7. Why might we start from scratch instead of reading existing ML code first? because we might be overwhelmed with the existing code, make it hard to understand and follow why we decided to pick certain features or models over the others.
8. Name one AI task where stock automation is useful, and one where another domain might teach better. Answer: Stock automation is useful for learning prediction vs decision, labels, leakage, and risk gates. Another domain like support-ticket classification may teach basic classification better because the data is simpler and less affected by market noise.

## Quick Self-Check

You should be able to fill in this table for any AI idea:

| Question | Your answer |
|---|---|
| What problem are we solving? | |
| What does the model receive? | |
| What does the model output? | |
| What decision uses the output? | |
| What could go wrong? | |
| How do we measure success? | |
| What safety guardrail is needed? | |

## Assessment

Score yourself from 0 to 5:

| Score | Criteria |
|---|---|
| 0 | Not attempted |
| 1 | Can define AI vaguely |
| 2 | Can explain AI vs ML vs LLM |
| 3 | Can map AI terms to an example with hints |
| 4 | Can independently explain the product map, data, decision, and risks |
| 5 | Can teach the idea back using a new example |

You are ready for Module 2 when you can explain:

- What data the AI would consume
- Which fields are features
- Which field is the label or output
- What decision the prediction supports
- Why that decision still needs validation or guardrails
- How feedback can become future training data

## Repetition Drill

For each example, identify the feature, label, prediction, and decision.

### Example A

```text
A support tool predicts whether a ticket is urgent.
Input fields: customer tier, ticket text, product area, age of ticket.
Label: Was escalated within 24 hours.
Decision: Put ticket in urgent queue.
```

### Example B

```text
A trading scanner predicts whether Target1 will hit before StopLoss.
Input fields: actionability, R:R, sentiment score, market regime, weekly alignment.
Label: Target1HitBeforeStop.
Decision: Rank higher in scanner.
```

### Example C

```text
A document assistant answers questions from company policies.
Input: user question plus retrieved policy chunks.
Output: grounded answer with citations.
Decision: Show answer to employee, with source links.
```

Notice that Example C is LLM/RAG, not classic supervised ML. AI engineering includes both.
