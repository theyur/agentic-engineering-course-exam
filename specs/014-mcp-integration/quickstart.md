# F014 quickstart and validation

All steps target the implemented feature. The planning run verifies artifacts and acceptance locks. Application, host, client and Azure behavior are recorded when executed against an implemented build.

## Local prerequisites and setup

Use the repository's .NET 10 SDK, SQL Server and operator setup from [README](../../README.md). For fresh showcase dates, launch the app using an empty, uniquely named local smoke database, for example by setting the process-only connection string below. The normal startup tasks seed both demo accounts. For a rerun, select a new database name. The default test instance is `.\COLL1`. Set `HT_IT_CONNECTION` and `HT_UI_CONNECTION` for another disposable test server. Configure the demo account credentials through the established operator setup. Verify the local HTTPS certificate is trusted by the client before connecting.

```powershell
dotnet build HabitTracker.slnx
dotnet test HabitTracker.slnx
$smokeDatabase = 'HT-F014-SMOKE-' + (Get-Date -Format yyyyMMddHHmmss)
$env:ConnectionStrings__HabitTracker = "Server=.\COLL1;Database=$smokeDatabase;Integrated Security=True;TrustServerCertificate=True"
dotnet run --project src/HT.Ui --launch-profile https
```

Open `https://localhost:7194`. In Profile, verify the MCP section starts with no valid token, then generate a token and copy it from the issuance response. Verify that revisiting shows issuance and expiry without the secret. Use the endpoint displayed in Profile. The examples below use the local URL.

## Automated evidence

| Check | Expected result |
|---|---|
| Application authorization and parity | Owner-only for every personal read. Unknown and foreign IDs produce the same not-found outcome. Preserve existing report/evaluation results at the supplied instant, including whole overlapping weekly periods, earlier attempts still in grace, versioned settings and corrections. Cross a historical time-zone version change and exercise daily/weekly calendar and grace boundaries near the representable limit. Check current-result labels, dates and state, separate names and units, and the distinction between last and ending dates. A future-start goal and a goal on an unscheduled date following a Pending commitment both return `currentResult: null`. An open scheduled Paused or Excused entry retains that state. Check `graceEndsAt` is populated for Due and Pending, is null at the Pending-to-Missed boundary, and stays null for Upcoming, other final states and exempt entries. Verify an explicitly named ended count goal exposes the last-version unit and a never-begun attempt uses its first version's unit. Compare an ended goal's latest history item (`isLatest: true`) with an earlier ended item of a restarted goal (`isLatest: false`). Give an unnamed goal two attempts with different targets and verify the earlier attempt's display name agrees in both lists and differs from the current attempt's display name. Verify the recent-result count object always has Pending, Met, Failed and Missed, even at zero. Check Excused and Paused appear only when positive and Upcoming and Due are absent. In one report, verify pages and chapters before and after a count-unit change preserve their bar values and targets with separate units. Verify the reference target uses its contributing bar's unit, or null when none contributes. Verify required nullable keys are present with JSON null, while conditional below-threshold fields are omitted. Zero final results renders N/A. No personal view contains notes or reasons. |
| SQL-backed credential integration | Just-before-issuance is invalid, issuance is valid, just-before-expiry is valid, and exact expiry is invalid. Concurrent issuance leaves one usable credential. Failed password change preserves it; successful change, revocation and deactivation invalidate it. Reactivation does not restore it. A stale tracked Identity save cannot revive it. |
| HTTP integration | Discover and call tools as an active token holder. Repeat on the same client after replacement, deactivation, password change and revoke. Return Bearer 401 on invalid credentials or cookie-only access, 403 on invalid supplied Origin, 429 with Retry-After beyond the per-account limit, and safe errors on bad arguments and unsupported writes. Exercise both SDK pre-dispatch and tool errors with sentinel values and check response bodies, logs and telemetry. A malformed call envelope yields a protocol error. A valid call with a malformed date yields `isError: true`. Run the exception fallback cases in Development: unsupported charset yields 415, injected authentication and dispatch faults before response start yield generic 500, and a fault after start closes the stream. Assert no developer page, Authorization header, submitted sentinel or exception detail appears in diagnostics or the response. Verify a trusted Azure-style public origin yields the Profile endpoint even if the incoming Host differs. |
| Public parity | Test published and non-published habits, independent caller participation, consent withdrawal, deactivation, counts at five and suppression below five. Compare to Application public reads. |
| Profile, Privacy and architecture | Verify authorized access, issuer-only transient reveal, placeholder-only examples, accessibility and language from both previews, and architecture rules for the transport and typed Application boundary. |
| Acceptance | Preserve F014 source and feature locks and all earlier locked AC artifacts. Use the repository's separate user-started AC writing and analysis workflow after implementation. Record execution counts and scope when it has run. [Acceptance criteria](acceptance.md) · [Acceptance ADR](../../docs/adr/0003-acceptance-tests.md) |

## Configure each client

For **LM Studio**, use a tool-calling model and open Program → Install → Edit mcp.json. Merge the entry into the app's private local config and replace the token placeholder there. Remove it after the demo.

```json
{
  "mcpServers": {
    "habit-tracker": {
      "url": "https://localhost:7194/mcp",
      "headers": { "Authorization": "Bearer <TOKEN>" }
    }
  }
}
```

[LM Studio MCP configuration](https://lmstudio.ai/docs/app/mcp)

For **Claude Code**, use a private config file supplied with `claude --mcp-config <path>`. Set `HABIT_TRACKER_MCP_TOKEN` in the launching process via a private prompt or secret store. Open `/mcp` and confirm the server exposes the tools.

```json
{
  "mcpServers": {
    "habit-tracker": {
      "type": "http",
      "url": "https://localhost:7194/mcp",
      "headers": { "Authorization": "Bearer ${HABIT_TRACKER_MCP_TOKEN}" }
    }
  }
}
```

[Claude Code MCP configuration](https://code.claude.com/docs/en/mcp#environment-variable-expansion-in-mcpjson)

For **Codex**, add this entry to the local Codex configuration and launch from an environment with the same dedicated token variable. Inspect `codex mcp list`, then open a session to verify discovery and invoke a tool. Listing the config alone does not verify the connection.

```toml
[mcp_servers.habit_tracker]
url = "https://localhost:7194/mcp"
bearer_token_env_var = "HABIT_TRACKER_MCP_TOKEN"
```

[Codex MCP configuration](https://learn.chatgpt.com/docs/extend/mcp?surface=cli)

## Demonstrate and record

1. Use the existing synthetic showcase account `demo23@example.com` for current goals, results and public community views. Use the fresh database above. Let R be the showcase run date in the demo account's time zone and perform the check on that local date. In LM Studio list current goals, then make the four reads below via `list_evaluation_results`. Use the goal scope, the corresponding state filter and an exact one-day range. Verify the result kind and state in each actual tool response. If the two Pending fixtures have aged out, start a fresh disposable local database and repeat using its seed date. Ask for Consistency Bands and a published catalog habit's performance.

   | Goal | Date | Kind | Expected state |
   |---|---|---|---|
   | Language practice | R − 1 | Commitment | Pending |
   | Language practice | R − 15 | Commitment | Missed |
   | Watching TV | R − 1 | EvaluationPeriod (daily) | Pending |
   | Watching TV | R − 6 | EvaluationPeriod (daily) | Missed |
2. Use the existing synthetic F009 account `demo7@example.com` for ended goals and earlier attempts. Issue a token for that account and switch the client configuration. Ask for the goal history, confirm the ended goal's latest attempt and the restarted goal's earlier attempt have different `isLatest` flags, then compare separate reports for two attempts. Verify there are no notes or reasons in the tool payload. Use the charts and History in the web app for comparison.
3. In both Claude Code and Codex, verify discovery and call `list_current_goals` with the same endpoint and token mechanism. Record the client version and the actual tool result status. Use one account/token across clients where convenient. Rotate it in Profile, retry from an already configured client with the old token, then reconnect using the new token and verify a read.
4. Before running hosted verification, provision `Mcp__PublicOrigin` on Azure using the existing `DEMO_BASE_URL` for this deployment, such as `https://<app>.azurewebsites.net`. Add this setting to the normal app-settings provisioning path for new deployments and use the same value to update the existing demo. After the feature reaches `master` and deploys, check the expected URL in Profile, then repeat authenticated discovery and a read. See [hosted demo operations](../../docs/operations/hosted-demo.md). Deployment and daily refresh clear the demo database, and another reviewer using the same account can replace the token.
5. Revoke the demo credentials, verify a further request with the old token is denied, and clear local client values. Record date, local/Azure environment, client version and model where applicable, discovery, read and cut-off outcomes. Keep tokens and raw personal payloads out of the evidence. Use “unverified” for any row that has not run.

| Environment | Client | Required evidence |
|---|---|---|
| Local | LM Studio | Discovery, current goals, Pending and Missed commitments, Pending and Missed evaluation periods, attempt history and public data |
| Local | Claude Code | Discovery and authenticated read |
| Local | Codex | Discovery and authenticated read |
| Azure after merge | A verified client | HTTPS discovery and authenticated read |

## Verification on 2026-12-11

- Local build with .NET SDK 10.0.404 passed with zero warnings and errors. All 7,500 solution tests passed, including 4,960 unit, 495 SQL Server integration, 1,680 UI and 365 architecture tests.
- Hosting self-test passed all 43 cases and the deployment workflow passed actionlint. The F014 source and feature hashes matched their locks, and earlier locked artifacts matched the baseline. Acceptance execution and counts are pending the separate user-initiated workflow.
- A direct HTTPS client against a freshly seeded local database discovered 10 tools and read five current goals. Five current-goal reads had a median of 14.3 ms (12.7–194.5 ms). The same client verified each of the four Pending and Missed reads, Consistency Bands, published habit performance, and F009 history and attempt-specific reports. The personal tool payloads excluded notes and reasons.
- The local Profile issue form returned the configured HTTPS endpoint and showed the token only on issuance. The existing HTTPS client received 401 with the old token after rotation, read with the replacement, and received 401 after revocation. Both showcase-account tokens were revoked and temporary client configuration was cleared.

| Environment | Client | Result |
|---|---|---|
| Local | Claude Code 2.1.339 | Verified discovery and a successful `list_current_goals` call. The CLI run took 6.1 s, including startup and model response. |
| Local | LM Studio 0.4.28 with `google/gemma-4-e4b` | Unverified. Both the dynamic API route and the desktop integration rejected the loopback MCP URL because it resolves to a non-public address. The API also denied installed-plugin access under its current settings. The temporary desktop credential was revoked and the original configuration restored. |
| Local | Codex CLI 0.129.0 | Unverified. The default provider reported a network failure. A retry with the local LM Studio provider reported an MCP handshake transport error. With the development certificate supplied to the CLI process, the provider stream disconnected before a tool read completed. |
| Azure | Post-deployment client | Unverified. The merged feature must deploy before the configured Profile endpoint, discovery and a real read can be checked. |

### T046 follow-up

- **Codex CLI 0.129.0:** Its app-server discovered all 10 tools and completed three authenticated current-goal reads over HTTPS, each returning five goals. The calls took 23.0, 19.6 and 19.2 ms. The app-server used the existing development certificate scoped to the process. Model-driven execution still disconnected when retried with the local Bonsai 27B provider.
- **LM Studio 0.4.31 with Gemma 4 E4B:** A temporary stdio adapter forwarded MCP requests to the original authenticated HTTPS endpoint. The desktop client discovered all 10 live tools, and the model requested the current-goals read. LM Studio stopped at its per-call approval prompt, before it sent the read. Current goals, the four Pending and Missed cases, F009 history and the public views remain unverified in LM Studio.
- On the fresh synthetic database, Profile rotation invalidated the original credential, the replacement successfully read five goals, and revocation returned HTTP 401 for both accounts. The temporary adapter configuration was removed and its credentials were cleared.

### T046 completed rerun

| Local client | Verified result |
|---|---|
| LM Studio 0.4.31 with Gemma 4 E4B | Discovered 10 tools and returned five current goals through the temporary stdio adapter connected to the authenticated HTTPS endpoint. The current-goals HTTPS call took 10.4 ms. The desktop tool calls independently returned all four expected commitment and evaluation-period outcomes, Consistency Bands and published habit performance, and F009 history with both latest flags. Separate reads returned distinct figures for attempts 1 and 2. |
| Claude Code 2.1.339 | Discovered the server and completed an authenticated current-goals read. The CLI run took 6.6 s including startup and inference. |
| Codex CLI 0.129.0 app-server | Discovered 10 tools and completed three authenticated current-goals reads returning five goals each. The calls took 19.6, 30.4 and 17.3 ms. |

The rerun used a fresh synthetic showcase database and one-time desktop tool confirmations. Profile rotation invalidated the original credential, the replacement returned five current goals, and both accounts' revoked tokens returned HTTP 401. The temporary LM Studio adapter was removed and test credentials were cleared.
