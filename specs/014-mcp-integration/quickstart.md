# F014 quickstart and validation

All steps target the implemented feature. The planning run verifies artifacts and acceptance locks. Application, host, client and Azure behavior are recorded when executed against an implemented build.

## Local prerequisites and setup

Use the repository's .NET 10 SDK, SQL Server and operator setup from [README](../../README.md). The default test instance is `.\COLL1`. Set `HT_IT_CONNECTION` and `HT_UI_CONNECTION` for another disposable test server. Configure the demo account credentials through the established operator setup. Verify the local HTTPS certificate is trusted by the client before connecting.

```powershell
dotnet build HabitTracker.slnx
dotnet test HabitTracker.slnx
dotnet run --project src/HT.Ui --launch-profile https
```

Open `https://localhost:7194`. In Profile, verify the MCP section starts with no valid token, then generate a token and copy it from the issuance response. Verify that revisiting shows issuance and expiry without the secret. Use the endpoint displayed in Profile. The examples below use the local URL.

## Automated evidence

| Check | Expected result |
|---|---|
| Application authorization and parity | Owner-only for every personal read. Unknown and foreign IDs produce the same not-found outcome. Preserve existing report/evaluation results at the supplied instant, including whole overlapping weekly periods, earlier attempts still in grace, versioned settings and corrections. Zero final results renders N/A. No personal view contains notes or reasons. |
| SQL-backed credential integration | Just-before-issuance is invalid, issuance is valid, just-before-expiry is valid, and exact expiry is invalid. Concurrent issuance leaves one usable credential. Failed password change preserves it; successful change, revocation and deactivation invalidate it. Reactivation does not restore it. A stale tracked Identity save cannot revive it. |
| HTTP integration | Discover and call tools as an active token holder. Repeat on the same client after replacement, deactivation, password change and revoke. Return Bearer 401 on invalid credentials or cookie-only access, 403 on invalid supplied Origin, and safe errors on bad arguments and unsupported writes. Verify audit and error outputs contain no test credentials or private values. |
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

1. Use the existing synthetic showcase account `demo23@example.com` for current goals, results and public community views. Ask LM Studio to list current goals, then retrieve Pending and Missed commitments or evaluation periods in the dates shown in the web app. Pending is time-sensitive. If absent, use a disposable demo fixture or create a synthetic goal in the web app with an evaluation still in grace. Ask for Consistency Bands and a published catalog habit's performance.
2. Use the existing synthetic F009 account `demo7@example.com` for ended goals and earlier attempts. Issue a token for that account and switch the client configuration. Ask for the goal history, then compare separate reports for two attempts. Verify there are no notes or reasons in the tool payload. Use the charts and History in the web app for comparison.
3. In both Claude Code and Codex, verify discovery and call `list_current_goals` with the same endpoint and token mechanism. Record the client version and the actual tool result status. Use one account/token across clients where convenient. Rotate it in Profile, retry from an already configured client with the old token, then reconnect using the new token and verify a read.
4. After the feature reaches `master` and the hosted demo deploys, repeat authenticated discovery and a read using the HTTPS URL shown in hosted Profile. See [hosted demo operations](../../docs/operations/hosted-demo.md). Deployment and daily refresh clear the demo database, and another reviewer using the same account can replace the token.
5. Revoke the demo credentials, verify a further request with the old token is denied, and clear local client values. Record date, local/Azure environment, client version and model where applicable, discovery, read and cut-off outcomes. Keep tokens and raw personal payloads out of the evidence. Use “unverified” for any row that has not run.

| Environment | Client | Required evidence |
|---|---|---|
| Local | LM Studio | Discovery, current goals, Pending/Missed, attempt history and public data |
| Local | Claude Code | Discovery and authenticated read |
| Local | Codex | Discovery and authenticated read |
| Azure after merge | A verified client | HTTPS discovery and authenticated read |