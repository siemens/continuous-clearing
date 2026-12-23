# SW360 Agent Workflow

This guide explains how to install and run the SW360 custom-agent workflow in VS Code Copilot Chat. It is repository-independent: copy the agent files into each project that should use this workflow.

## Install in Another Project

1. Create `.github/agents/` in the target repository.
2. Copy these files from this repository:

```text
.github/agents/sw360-release-analyzer.agent.md
.github/agents/sw360-application-dependency-tracker.agent.md
.github/agents/sw360-compatibility-analyzer.agent.md
.github/agents/sw360-implementation-change-planner.agent.md
.github/agents/sw360-implementation-and-test-executor.agent.md
.github/agents/sw360-delivery-reviewer-pr-publisher.agent.md
.github/agents/sw360-implementation-delivery-orchestrator.agent.md
```

3. Commit these files to that project if the workflow should be available to the whole team.
4. Open the target repository in VS Code. The agents appear in Copilot Chat's custom-agent picker after VS Code and Copilot recognize the workspace files.
5. Keep the target project's real `appsettings.json` or provide its path when invoking the release analyzer.

For optional orchestration only, copy the implementation orchestrator; it must not replace the human approval gates in the specialist agents.

## Run the Workflow

Open Copilot Chat, select **SW360 Release Analyzer**, and run it. You may use:

```text
Analyze SW360 from c:\path\to\target-project\appsettings.json
```

Or use the current workspace:

```text
Analyze the SW360 release using this workspace.
```

The release analyzer:

- Reads `SW360.Version` or `SW360.Version` from `appsettings.json`.
- Ignores GitHub prereleases and release candidates.
- Uses the live SW360 API documentation first.
- Falls back to exact release assets, an exact image, a disposable exact-tag build, or evidence-based source derivation.
- Writes:

```text
reports/SW360-api-release-changes.json
reports/SW360-api-release-changes.md
```

Review both reports before continuing. If the JSON report contains `error`, do not hand it off as comparable data.

## Agent Sequence

```text
SW360 Release Analyzer
  -> review release report
  -> SW360 Application Dependency Tracker
  -> review dependency catalogs
  -> SW360 Compatibility Analyzer
  -> review compatibility reports
  -> SW360 Implementation Change Planner
  -> approve plan: yes/no
  -> SW360 Implementation and Test Executor
  -> approve execution: yes/no
  -> SW360 Delivery Reviewer and PR Publisher
  -> approve publication: yes/no
```

The optional **SW360 Implementation Delivery Orchestrator** coordinates the plan, implementation, review, and publication stages after compatibility analysis. It does not bypass their separate approvals.

### 1. Release Analyzer

Invoke **SW360 Release Analyzer**. Give it an `appsettings.json` path when the target project's configuration is outside the current workspace. Review the release report and stop on a failure report.

### 2. Application Dependency Tracker

Invoke **SW360 Application Dependency Tracker** and provide the target repository and application identifier if different from the current project.

The tracker asks whether SW360 API usage changed:

- `yes`: scan all selected applications and replace their catalogs.
- `no`: reuse matching valid catalogs and scan only missing or invalid catalogs.

Generated catalogs use:

```text
catalogs/<application>-api-catalog.json
```

Review each catalog before accepting the handoff to compatibility analysis.

### 3. Compatibility Analyzer

Invoke **SW360 Compatibility Analyzer** after selecting or generating the dependency catalog(s). It matches catalog methods and paths against the release report and writes:

```text
reports/<application>-compatibility-report.json
reports/<application>-compatibility-report.md
```

It does not recompare releases or create API changes from OpenAPI specifications.

### 4. Implementation Planning

Invoke **SW360 Implementation Change Planner**, or use **SW360 Implementation Delivery Orchestrator** to coordinate stages 4 through 6. The planner creates a read-only plan and asks for explicit `yes` or `no` approval.

### 5. Implementation and Test

After approving the plan, invoke or hand off to **SW360 Implementation and Test Executor**. It implements only approved tasks, updates tests, runs discovered validation commands, and reports passed, failed, blocked, and skipped work.

### 6. Review and Publication

Invoke or hand off to **SW360 Delivery Reviewer and PR Publisher** only after implementation approval. Publication requires a separate review approval and a separate publication approval.

## Inputs for Other Projects

Example application input:

```json
{
  "applications": [
    {
      "application": "my-service",
      "repository": "https://github.com/example/my-service",
      "branch": "main"
    }
  ]
}
```

Example explicit appsettings input:

```json
{
  "appSettingsPath": "c:\\projects\\my-service\\appsettings.json"
}
```

Do not put credentials or tokens in chat, appsettings examples, catalogs, reports, or agent prompts.

## Required Output Files

| Stage | Canonical output |
|---|---|
| Release analysis | `reports/SW360-api-release-changes.json` and `.md` |
| Dependency tracking | `catalogs/<application>-api-catalog.json` |
| Compatibility | `reports/<application>-compatibility-report.json` and `.md` |
| Implementation | `implementation-plan.md` and repository test reports |
| Delivery | `final-review.md` and `delivery-summary.md` |

Specific report names and approval behavior remain defined by each agent file.

## Approval Rules

- `yes` approves only the current stage.
- `no` rejects only the current stage and stops.
- Approval to generate or review a report is not approval to implement.
- Approval to implement is not approval to publish.
- Silence, successful validation, or a generated report is never approval.

## Safety and Cleanup

- Preserve unrelated working-tree changes.
- Never switch or overwrite the user's branch.
- Use disposable checkouts and isolated containers for exact releases.
- Remove temporary specifications, checkouts, containers, and networks after use.
- Do not overwrite application compatibility reports or successful current reports after a failed rerun.
- Do not claim compatibility, test success, review readiness, or publication unless evidence exists.
- Treat network, Docker, Maven, private-repository, test, signing, and PR credentials as environment prerequisites, not agent instructions.

## Troubleshooting

- **No SW360 release report:** run the release analyzer before the dependency or compatibility stages.
- **Release report is an error report:** obtain a valid old and new specification first; do not compare fabricated changes.
- **Catalog is rejected:** regenerate it from current source evidence or provide an application, repository, and branch that matches the catalog.
- **Image or build unavailable:** use only the next documented fallback and record source-derived limitations; never fabricate a specification.
- **Host port unavailable:** the exact runtime can run without a published host port and expose API docs inside the Docker network.
- **No PR publication:** use the delivery reviewer and stop with the exact blocker; do not claim a PR was created.
