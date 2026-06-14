# Module 17: Agents and Workflow Orchestration

## Goal

Build AI workflows that can take multiple tool-backed steps safely.

By the end of this module, you should be able to explain:

- What makes a workflow agentic
- How agent loops, tools, state, and planning fit together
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

Required behavior:

1. Accept a goal.
2. Maintain workflow state.
3. Use at least two read-only tools.
4. Include at least one approval-gated tool.
5. Enforce maximum step count.
6. Log every step and tool decision.
7. Produce a final typed report with evidence and warnings.
8. Add tests for forbidden tools, approval gates, and max-step stop.

## Assessment

You pass this module when you can:

- Explain the agent loop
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

## Pass Criteria

Minimum pass:

- Agent workflow runs locally
- Read-only tools work
- Approval-gated tool is blocked until approval
- Audit log records steps
- Tests cover safety rules

Strong pass:

- Agent eval cases are documented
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
