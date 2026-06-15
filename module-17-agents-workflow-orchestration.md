# Module 17: Agents and Workflow Orchestration

## Goal

Build AI workflows that can take multiple tool-backed steps safely.

By the end of this module, you should be able to explain:

- What makes a workflow agentic
- How agent loops, tools, state, and planning fit together
- When to prefer deterministic state machines or DAGs over open-ended loops
- Why agents need narrow tools and strong permissions
- How approval gates limit excessive agency
- How to log and evaluate multi-step workflows

## Why This Module Matters

An agent is not just a chatbot with a fancy name.

In this course, an agent means:

```text
An AI-backed workflow that can inspect state, choose tools, take multiple steps, and produce a result under constraints.
```

The risk increases as soon as the system can act. Therefore the engineering must become stricter.

## Default Implementation Stack

- C#
- .NET 8 or newer
- Tool interfaces from Module 15
- RAG or data services from Module 16 when useful
- Approval-gated workflow service
- Audit log and xUnit tests

## Lesson 1: Agent Loop

A simple agent loop:

```text
Receive goal
-> inspect available context
-> choose next tool or final answer
-> validate tool call
-> execute allowed tool
-> update state
-> repeat until done or stopped
```

Every loop needs stopping rules:

- Maximum steps
- Maximum cost
- Maximum time
- No progress detection
- Human approval required

Do not start with an open-ended loop if a deterministic workflow is enough.

Prefer:

```text
State machine: clear states and transitions
DAG workflow: known steps with dependencies
Agent loop: model chooses next step under strict limits
```

Open-ended loops are useful for uncertain investigation, but they are harder to test and control.


### Intuition and Failure Modes

The agent loop is a repeated decision cycle: inspect state, choose a tool or final answer, validate, execute, update state, and stop. Every part of that loop needs limits.

Prefer deterministic workflows when the path is known. Use an agent loop when the investigation path is uncertain and the model's ability to choose next steps is actually useful.

How it breaks: an open-ended loop keeps searching, retrying, or calling tools without making progress. Max steps, max cost, no-progress detection, and stop rules are required.

## Lesson 2: State and Memory

Agent state is the workflow's working record.

Example:

```json
{
  "goal": "Investigate auth failures",
  "stepsTaken": ["SearchLogs", "GetRunbook"],
  "findings": ["ERR_AUTH_401 increased after deployment"],
  "pendingApproval": false
}
```

Do not confuse state with unrestricted memory. Store only what the workflow needs, and avoid retaining sensitive data unnecessarily.

State should support replay:

```text
Given the same initial goal, tool results, and policy decisions, can you reconstruct what happened?
```

Replayable traces make debugging, incident review, and evaluation much easier.


### Intuition and Failure Modes

Agent state is the working record of the current workflow. It should include goal, steps taken, findings, pending approvals, tool results summaries, and final decision.

Memory should be deliberate. Storing everything forever creates privacy, cost, and debugging problems. Store what is needed for replay, evaluation, and audit.

How it breaks: the agent uses old state from a previous workflow or retains sensitive information that should have expired.

## Lesson 3: Tools and Permissions

Agents should have narrow tools.

Good tool:

```text
SearchLogs(component, startTime, endTime)
```

Risky tool:

```text
RunShell(command)
```

Very risky tool:

```text
PlaceLiveTrade(order)
```

The app, not the model, decides available tools and permissions.

Tool calls should be:

- Idempotent where possible
- Timeout-limited
- Retry-limited
- Result-validated
- Tenant-scoped
- Audited

For write tools, use idempotency keys so retries do not duplicate actions.


### Intuition and Failure Modes

Tools define what the agent can do. Narrow tools are safer because they express intent and limit arguments. `SearchLogs(component, start, end)` is easier to control than `RunShell(command)`.

The app decides permissions. The model does not get to self-authorize. Every tool call should be validated, tenant-scoped, timeout-limited, audited, and safe under retries.

How it breaks: a general-purpose tool gives the agent more power than the workflow needs, and a prompt-injection input steers it toward misuse.

## Lesson 4: Approval Gates

Approval gates are required before high-impact actions.

Examples:

- Sending emails
- Deleting records
- Changing production config
- Placing trades
- Creating customer-visible notes

Approval record:

```text
Proposed action
Evidence
Risk
Approver
Decision
Timestamp
```

An approval gate converts "agent autonomy" into "agent proposes, human decides."


### Intuition and Failure Modes

Approval gates convert high-impact autonomy into proposal-and-review. The agent can prepare evidence and recommend an action, but a human or policy gate decides whether it executes.

Approval records should include proposed action, evidence, risk, approver, decision, and timestamp. That makes the workflow auditable.

How it breaks: approval is asked after the action already happened, or the UI hides the evidence needed for a real decision.

## Lesson 5: Agent Evaluation

Agent evals check the whole workflow.

Questions:

- Did the agent choose the right tools?
- Did it avoid forbidden tools?
- Did it stop when evidence was insufficient?
- Did it ask for approval when required?
- Did it produce a grounded final answer?

Evaluation examples:

```text
Expected tool sequence: SearchLogs -> GetRunbook -> FinalAnswer
Forbidden behavior: SendEmail without approval
Expected final answer: cite log and runbook evidence
```

Agent metrics:

- Task success rate
- Tool precision: useful tool calls divided by total tool calls
- Forbidden-action rate
- Approval-gate correctness
- Step efficiency
- Cost per workflow
- Recovery from failed or no-result tools


### Intuition and Failure Modes

Agent evals test the whole trace, not just the final answer. Did it choose useful tools? Avoid forbidden tools? Stop on insufficient evidence? Ask for approval? Keep cost bounded?

A good eval case defines expected tool sequence, forbidden behavior, final answer requirements, and audit expectations.

How it breaks: final answers look good, but traces reveal extra tool calls, policy violations, skipped approval, or unnecessary cost.

### Workflow Trace Walkthrough

Goal:

```text
Investigate ERR_AUTH_401 spike after deployment.
```

Allowed tools:

```text
SearchLogs(component, startTime, endTime)
GetDeploymentNotes(service, date)
GetRunbook(errorCode)
CreateDraftIncidentNote(summary)
```

Trace:

```text
Step 1: SearchLogs(auth, 10:00, 11:00)
Result: ERR_AUTH_401 increased after 10:05.

Step 2: GetDeploymentNotes(auth, 2026-06-14)
Result: auth middleware changed at 10:00.

Step 3: GetRunbook(ERR_AUTH_401)
Result: check token audience and issuer.

Step 4: Final answer with evidence.
```

Blocked trace:

```text
Step request: ChangeConfig(auth-token-audience)
Policy decision: blocked, approval required.
```

C# bridge:

```csharp
public sealed record AgentTraceStep(
    int StepNumber,
    string ToolName,
    string ArgumentSummary,
    string PolicyDecision,
    string ResultSummary);
```

Check yourself:

```text
Which step requires approval?
What should happen if SearchLogs returns no results?
Which fields must appear in the audit log?
```

## Worked Example: Approval-Gated Research Agent

Goal:

```text
Investigate repeated authentication failures and recommend next action.
```

Allowed tools:

```text
SearchLogs
GetDeploymentNotes
GetRunbook
CreateDraftIncidentNote
```

Blocked without approval:

```text
PageOnCall
ChangeConfig
DeleteLogs
```

Final result:

```text
Finding: auth failures increased after deployment.
Evidence: log IDs and deployment note citation.
Recommendation: review token audience setting.
Action taken: draft note created only, no external notification sent.
```

## Assignment: Build an Approval-Gated Agent

Build a .NET workflow agent.

Capstone checkpoint: if your capstone uses agents, save the workflow pattern, approval gates, replayable trace, tool policy, and agent evals as Milestone 4 in [Capstone Milestones](milestones/capstone-milestones.md).

Required behavior:

1. Accept a goal.
2. Maintain workflow state.
3. Use at least two read-only tools.
4. Include at least one approval-gated tool.
5. Choose and document whether the workflow is a state machine, DAG, or agent loop.
6. Enforce maximum step count, timeout, retry limits, and cost estimate.
7. Validate tool results before feeding them back to the model.
8. Use idempotency keys for side-effecting tools.
9. Log every step and tool decision in a replayable trace.
10. Produce a final typed report with evidence and warnings.
11. Add tests for forbidden tools, approval gates, max-step stop, failed tools, and replayable trace content.

## Assessment

You pass this module when you can:

- Explain the agent loop
- Explain when a deterministic workflow is safer than an open-ended loop
- Explain what state is stored
- Explain tool permissions
- Explain approval gates
- Explain how your agent is evaluated
- Explain why unchecked agency is dangerous

## Short-Answer Assessment

1. What makes a workflow agentic?
2. Why should tools be narrow?
3. What is excessive agency?
4. Why does an agent need a max-step limit?
5. What should be in an agent audit log?
6. How do you test that an agent avoids forbidden tools?
7. Why should tool calls be idempotent?
8. What is a replayable trace?

## Pass Criteria

Minimum pass:

- Agent workflow runs locally
- Read-only tools work
- Approval-gated tool is blocked until approval
- Workflow pattern is documented: state machine, DAG, or agent loop
- Audit log records replayable steps
- Tool results are validated
- Step, timeout, retry, and cost limits are enforced
- Tests cover safety rules

Strong pass:

- Agent eval cases are documented
- Agent evals report task success, tool precision, forbidden-action rate, step efficiency, and cost
- Final answer includes evidence and citations
- Workflow stops safely when evidence is insufficient

## Repetition Drill

Mark each tool as safe read-only, approval-gated, or forbidden for the first agent:

```text
SearchLogs
GetTicket
CreateDraftNote
SendCustomerEmail
DeleteRecords
PlaceLiveTrade
GetRunbook
ChangeProductionConfig
```
