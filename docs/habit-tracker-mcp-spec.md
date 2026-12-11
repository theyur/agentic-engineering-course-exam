# Feature Specification: Personal AI assistant integration (MCP)

**Feature Branch**: `feature/014-mcp-integration` (proposed)

**Created**: 2026-12-09

**Status**: Draft

**Input**: Owner interview: authenticated, read-only MCP access to personal goals, commitments, history, reports and public community information, demonstrated from LM Studio and compatible with Claude Code and Codex.

Proposed feature directory: `specs/014-mcp-integration` (feature tag `F014`). This is an additional vertical slice, not a replacement for any earlier slice. Confirm the directory and feature number when initializing the feature.

## Overview

A registered user can connect an external AI assistant to Habit Tracker to discuss their own goals, commitments, past attempts and performance, and explore the public catalog and community views. The existing web application remains the place to manage goals and record activity. The application does not host an LLM or depend on an external AI provider.

The primary demonstration is a local model in LM Studio querying the locally running or Azure-hosted application. Claude Code and Codex are additional compatibility clients. This is a demonstration-quality feature; production-scale identity federation, separate infrastructure and autonomous goal management are out of scope.

## Clarifications

### Session 2026-12-09 (owner interview)

- Q: Who can provision MCP access? → A: Any active registered user can generate and revoke their own access token through account settings.
- Q: What personal data is in scope? → A: Active goals, historical goals and attempts, commitments and performance statistics; unrelated account information is excluded.
- Q: What community data is in scope? → A: The public catalog, aggregate community information and public community comparison views, without expanding existing visibility or consent rules.
- Q: How many tokens, and for how long? → A: One valid token per user, expiring 30 days after issuance, with regeneration and revocation.
- Q: What connection guidance is needed? → A: Built-in copyable examples for LM Studio, Claude Code and Codex, endpoint URL and a privacy notice.
- Q: Where is MCP available? → A: Both local and Azure-hosted environments, within the existing application deployment.
- Q: What requirements notation? → A: EARS for normative requirements, retaining the existing Spec Kit and Speckit-AC document structure.
- The owner delegated remaining design choices subject to a small demo scope. Proposed defaults are listed below; they do not change earlier product rules.

## Earlier behaviour this feature uses

The paths below are relative to the proposed feature directory. Existing specs and decisions remain authoritative; this feature adds access to existing information, not new evaluation rules.

- [F001 Accounts and access](../001-accounts-and-access/spec.md): separate registered-user and administrator roles; acting-user ownership and no administrator bypass. [F012 Administration](../012-administration/spec.md): account deactivation and reactivation.
- [F002 Habit catalog](../002-habit-catalog/spec.md): published catalog habits and their publicly accessible details; custom habits are private.
- [F004 Goals](../004-goals/spec.md): registered users' goals, Build/Reduce, schedules and settings versions.
- [F005 Recording and evaluation](../005-recording-and-evaluation/spec.md), [F006 Note editing](../006-note-editing/spec.md) and [F008 Excusals and pauses](../008-excusals-and-pauses/spec.md): the evaluation calendar, records, notes, progress, 48 elapsed-hour grace period, and existing state definitions (Upcoming, Due, Pending, Met, Failed, Missed, Excused, Paused). Pending is not Missed. A date range does not change evaluation of a period.
- [F007 Personal reports](../007-personal-reports/spec.md): consistency and streaks belong to a goal, not an invented combined personal score; consistency carries its numerator and denominator or N/A; streaks carry units. Derived values reflect corrections and the supplied time.
- [F009 Goal changes](../009-goal-changes/spec.md): ended goals, outcomes and attempts; each attempt has its own range and statistics. Existing report and history semantics remain unchanged, including Pending results of earlier attempts still within grace.
- [F010 Community](../010-community/spec.md): Consistency Bands, not ranked leaderboards. No individual percentages, ranks, result counts or streaks are public. Catalog habit performance exposes its existing band and contributor count only when the minimum of five contributors is met; below that threshold the exact count, band and aggregate are withheld. Existing consent, qualification (at least ten counted results), 30-date window and catalog-only participation rules apply. Withdrawal and deactivation take effect on the next read. No private tracking data belongs in the public projection.
- [F013 Showcase demo](../013-showcase-demo/spec.md): reuse the existing synthetic showcase account and community data; do not seed or publish a usable token.
- [Constitution](../../.specify/memory/constitution.md), [ADR 0003](../../docs/adr/0003-acceptance-tests.md), SPEC.md, ARCHITECTURE.md, CLAUDE.md and CONTEXT.md remain binding.

## What acceptance tests can reach

- **FR-NNN** are application behaviours reachable through Application use cases. Acceptance criteria verify token lifecycle, acting-user authorization, owner-scoped reads and any new Application query behaviour. They use supplied time and deterministic inputs, not an external LLM, HTTP endpoint or browser.
- **HP-NNN** are host, page and integration requirements, including the actual MCP protocol, HTTP authentication, token secret handling in infrastructure, UI guidance, client interoperability and architectural boundaries. They are verified with unit, integration and selective UI tests, plus explicit client smoke checks where appropriate. They must not be translated into Application-only golden tests.
- Acceptance scenarios marked *(page)* or *(host)* describe behaviour outside the Application AC surface and may be recorded as "Not testable through the API" in acceptance.md, with the reason. Their corresponding HP requirements still require verification.
- Use existing Application use cases wherever they provide the required result. Acceptance coverage may exercise existing use cases directly. Do not invent an MCP-specific Application wrapper solely to make a protocol behaviour reachable to acceptance tests.
- Test accounts and goals are synthetic and distinct where scenarios share a database. Times are explicitly supplied; use UTC unless the scenario requires another time zone. Use the issued token as a test value, not a fixed real secret or a golden sample. Assertions concern validity, identity and results rather than random token text.
- Feature-local identifiers restart at FR-001, HP-001 and SC-001. User-story acceptance scenario references use `US<N>-AS<M>`. The translator assigns AC identifiers and the `F014` feature tag. Earlier acceptance artifacts and locked Gherkin remain unchanged.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Manage MCP access (Priority: P1)

As a registered user, I want to generate, replace and revoke a personal MCP access token so that I control access to my information.

**Independent Test**: A registered user can manage a credential and authenticate with it at a supplied time, without a browser or MCP client at the Application boundary.

**Acceptance Scenarios**:

1. **Given** an active registered user without a token, **When** the user generates one at a supplied time, **Then** a token is issued for that user, expires exactly 30 elapsed days later, and is valid immediately.
2. **Given** a registered user with a valid token, **When** the user reads their token status, **Then** its issuance and expiration information is returned without its secret value.
3. **Given** a registered user with a valid token, **When** the user regenerates it, **Then** the new token is valid and the previous token no longer authenticates.
4. **Given** a registered user with a valid token, **When** the user revokes it, **Then** the token no longer authenticates and the account has no valid token.
5. **Given** a token issued at a supplied time, **When** it is validated immediately before and at its expiration instant, **Then** it is valid before the instant and invalid at the instant.
6. **Given** an unknown, missing or malformed token, **When** token validation is requested, **Then** no authenticated identity is returned.
7. **Given** a registered user with a valid token whose account is deactivated, **When** the token is validated, **Then** no authenticated identity is returned, including after reactivation of that account until a new token is issued.
8. **Given** an anonymous visitor, an administrator or a deactivated registered user, **When** that actor attempts token management, **Then** the request is refused and no token is issued or changed.
9. **Given** two active registered users with valid tokens, **When** one reads, regenerates or revokes their token, **Then** the other user's credential remains unchanged and only the acting user's token status is returned.
10. *(page)* **Given** a registered user signed into the website, **When** the user opens the MCP access section of Profile and generates a token, **Then** the secret is shown once and the endpoint, expiry, connection instructions and revoke/regenerate controls are available.
11. **Given** an active registered user with no valid token, **When** the user reads token status or requests revocation, **Then** the status is no valid token and revocation succeeds without a change to other accounts.

### User Story 2 - Explore current goals and commitments (Priority: P1)

As a registered user, I want to ask an AI assistant about my current goals, progress and what needs my attention so that I can understand my commitments.

**Independent Test**: A user with several goals and mixed evaluation states can retrieve the same information through Application queries as the existing web application.

**Acceptance Scenarios**:

1. **Given** a registered user with goals that have not ended and an ended goal, **When** the user reads their current goals, **Then** the goals that have not ended are returned with their schedules, targets and existing report figures, and the ended goal is excluded from the current list.
2. **Given** a goal with Upcoming, Due, Pending and Missed results within a range, **When** its history is read for that range, **Then** the results and their progress are returned with their actual states at the supplied time.
3. **Given** a range containing results of different states, **When** a supported status filter is applied, **Then** only matching results are returned; the state of each result is unchanged.
4. **Given** a Pending result whose grace period ends at a supplied instant with no record, **When** the result is read just before and at that instant, **Then** it changes from Pending to Missed according to the existing evaluation rules.
5. **Given** a user without goals, **When** their current goals or commitments are read, **Then** the result is a successful empty list, not an error.
6. **Given** two users with goals, **When** the first reads the second user's goal or uses an unknown goal identifier, **Then** both requests receive the existing goal-not-found result and disclose no private information.
7. **Given** an anonymous visitor, administrator or deactivated registered user, **When** a personal query is invoked, **Then** it is refused with no personal data.
8. **Given** a per-week evaluation period overlapping a requested date range, **When** history is read, **Then** the complete overlapping period is evaluated under the existing rules and its progress is not clipped to the range.
9. **Given** a history request with an invalid range or unsupported status, **When** the query is made, **Then** a validation failure is returned, not a successful empty result.

### User Story 3 - Explore historical performance (Priority: P1)

As a registered user, I want to explore ended goals, previous attempts and performance over time so that I can learn from my history.

**Independent Test**: A user with an ended and restarted goal can read separate attempt histories and statistics without altering the current attempt's report.

**Acceptance Scenarios**:

1. **Given** a goal with an ended attempt and a new current attempt, **When** the user requests goal history and attempts, **Then** the ended attempt and its outcome and dates are returned, and each attempt has its own report figures.
2. **Given** attempts with different schedules or settings versions, **When** an attempt's results are requested for a date range, **Then** only its applicable commitments or periods are returned and each uses the settings version in effect for its date.
3. **Given** a goal with Met, Failed, Missed, Excused and Paused results, **When** its consistency is requested for a range of dates, **Then** the count of successful and counted results and the consistency follow existing counting rules, excluding Excused and Paused results and all nonfinal results.
4. **Given** a goal with no counted results for the requested range, **When** its consistency is read, **Then** the result is N/A with no invented zero-percent value.
5. **Given** an earlier result that is corrected through the existing recording use case, **When** the same historical query is repeated at the same supplied time, **Then** the returned evaluation and figures reflect the correction under the existing rules.
6. **Given** a goal with more than one attempt, **When** the user reads an attempt, **Then** its consistency and streaks are not merged with another attempt; streaks retain their existing units.
7. **Given** another user's goal or an attempt identifier not belonging to the acting user's selected goal, **When** an attempt-specific query is made, **Then** the corresponding existing not-found result is returned with no private data.
8. **Given** an ended earlier attempt with a Pending result still in its grace period and a restarted goal, **When** the user requests commitments across their goals, **Then** that Pending result is included where it matches the range and filter, with its actual attempt number.

### User Story 4 - Explore public community information (Priority: P2)

As a registered user, I want to explore published catalog habits, Consistency Bands and catalog habit performance so that I can place my own progress in community context.

**Independent Test**: Community reads expose exactly the existing public projection and never the private source records.

**Acceptance Scenarios**:

1. **Given** Published, Draft and Unpublished catalog habits and private custom habits, **When** the public catalog is read, **Then** only Published catalog habits and their public details are returned.
2. **Given** eligible consenting participants and nonconsenting or unqualified users, **When** Consistency Bands are read, **Then** only eligible consenting participants appear, under their public display names in their bands, with no individual percentages, ranking or private tracking data.
3. **Given** one Published catalog habit with four eligible contributors and another with five, **When** catalog habit performance is read, **Then** the former shows insufficient community data without an exact count, aggregate or band, and the latter shows its public band and contributor count.
4. **Given** a participant who withdraws consent or is deactivated, **When** the community views are next read, **Then** the participant's contribution is no longer included, including any resulting change in threshold eligibility.
5. **Given** a user who has not opted in to the community, **When** they read public community views, **Then** the same public data is returned as for an opted-in user and their consent state is unchanged.

### User Story 5 - Connect and use an external AI assistant (Priority: P1)

As a registered user, I want to connect a supported AI assistant using simple instructions so that I can explore my data conversationally without granting write access.

**Independent Test**: Use an issued token to connect a tool-calling MCP client, discover the tools, retrieve personal and public information, and verify that revocation prevents further access.

**Acceptance Scenarios**:

1. *(host)* **Given** a running Habit Tracker application and a valid token, **When** LM Studio connects using the documented configuration, **Then** it discovers read-only tools and retrieves the authenticated user's current goals, commitments, historical reports and public community information.
2. *(host)* **Given** the same endpoint and valid token, **When** Claude Code and Codex connect using their documented configuration, **Then** each can discover the same tools and perform an authenticated read without server-side client-specific configuration.
3. *(host)* **Given** an invalid, expired or revoked token, or a deactivated account, **When** a client attempts a new MCP request, including on a previously established connection, **Then** access is denied and no data is returned.
4. *(host)* **Given** a connected client, **When** it requests an unexposed operation that would create a goal or record progress, **Then** the operation is rejected and no tracking data changes.
5. *(host)* **Given** the same acting user, query parameters and supplied time, **When** equivalent reads are performed through MCP and the existing Application use cases, **Then** their business results agree.
6. *(page)* **Given** the MCP access section in Profile, **When** the user reads its guidance, **Then** copyable examples for all three clients and a warning about token secrecy and external AI providers are available.

### Edge Cases

- A user has never generated a token, has an expired token, or revokes twice: status remains no valid token; revocation is idempotent.
- Concurrent generation or regeneration must not leave two valid credentials for one account.
- An account is deactivated during a connected session; authorization is checked again on the next request. Reactivation does not revive the previous credential.
- A request names another user's goal or attempt: treat it like an unknown identifier, with no disclosure.
- Invalid ranges, unknown status filters and unsupported tools are errors, not empty results.
- Empty personal history, no counted results, and insufficient community data are distinct outcomes.
- An external model may misunderstand, invent conclusions or fail to call a tool. It must not acquire extra permissions; response quality is not an Application acceptance contract.

## Requirements *(mandatory)*

Normative requirements use EARS (ubiquitous, event-driven, state-driven and unwanted-behaviour patterns). `SHALL` is mandatory, equivalent to `MUST` in existing specs. EARS keywords are uppercase for readability. IDs and list formatting are intentionally compatible with Speckit-AC.

### Functional Requirements (application behaviour, on the AC surface)

**Token lifecycle and identity**

- **FR-001**: WHILE a registered user's account is active, the system SHALL allow that acting user to generate, read the status of, regenerate and revoke their own MCP access token.
- **FR-002**: WHEN an active registered user generates a token, the system SHALL issue a credential associated only with that account, valid from issuance until exactly 30 elapsed days after issuance. The generated secret is returned only as the result of issuance.
- **FR-003**: The system SHALL permit at most one valid MCP access token per account at any instant.
- **FR-004**: WHEN an active registered user reads token status, the system SHALL return whether a valid token exists and, for a valid token, its issuance and expiration instants, without returning its secret.
- **FR-005**: WHEN an active registered user generates a replacement token, the system SHALL invalidate the previous token as part of the same successful operation.
- **FR-006**: WHEN an active registered user revokes their token, the system SHALL invalidate it; if no valid token exists, the operation succeeds without changing any other account.
- **FR-007**: IF token validation receives a missing, malformed, unknown, expired or revoked token, THEN the system SHALL return no authenticated identity. A token is expired from its expiration instant, inclusive.
- **FR-008**: WHEN a valid MCP token is validated at the supplied time for an active registered user, the system SHALL return the identity of its associated account, never an identity supplied by the caller in place of that association.
- **FR-009**: WHEN a registered account is deactivated, the system SHALL invalidate its MCP token, if any; reactivation SHALL NOT restore the invalidated token.
- **FR-010**: IF an anonymous visitor, administrator or deactivated account requests token management, THEN the system SHALL refuse the operation and return or change no credential. IF a token belongs to an account that is not an active registered user, THEN validation SHALL return no authenticated identity.
- **FR-011**: The system SHALL scope all token management operations to the acting user's own account, without permitting another account identifier to override that scope.

**Personal reads**

- **FR-012**: WHEN an active registered user reads their current goals, the system SHALL return only their goals that have not ended, with their existing schedule, target, progress and applicable personal report figures. A future start date or pause does not by itself make a goal ended.
- **FR-013**: WHEN an active registered user reads their goal history or a goal's attempts, the system SHALL return the retained history and attempt information in accordance with F009, including ending outcome and applicable attempt-specific report figures.
- **FR-014**: WHEN an active registered user requests commitments or evaluation periods for a goal, an attempt or their own goals over an inclusive date range of 1 to 366 days, the system SHALL return the applicable results at the supplied time, with goal and attempt identity, date or period, target, progress, and existing evaluation state. An overlapping weekly period is returned and evaluated whole. Ended attempts contribute only applicable dates; gaps between attempts contain no results. Earlier Pending results remain visible while in grace. The existing single-goal latest-attempt history behaviour is unchanged.
- **FR-015**: WHEN an active registered user requests a commitment or evaluation-period state filter, the system SHALL restrict the results to that state (Upcoming, Due, Pending, Met, Failed, Missed, Excused or Paused), without changing any evaluation rule.
- **FR-016**: IF a personal history or date-range consistency query has an invalid range (including reversed dates or a range outside 1 to 366 inclusive days) or a commitment query has an unsupported state filter, THEN the system SHALL return a validation failure. Use the existing range result "Choose a range of 1 to 366 days."; an unsupported state gives "Choose a valid evaluation state.".
- **FR-017**: WHEN an active registered user requests a goal or attempt's consistency for a date range, the system SHALL return the count of Met results, the total counted results and the corresponding consistency for that range, using existing evaluation and counting rules; IF there are no counted results, THEN the system SHALL return N/A rather than zero-percent consistency. Count each applicable result once; a weekly period that overlaps the range is treated as a whole, as in FR-014. Do not combine results across goals or across attempts into a new personal figure.
- **FR-018**: WHEN an active registered user reads the report of a goal or one of its attempts, the system SHALL return the existing report figures, including current and longest streak with units where available, using the existing scope of that report. A date-range consistency query does not redefine streaks or the scope of existing reports.
- **FR-019**: The system SHALL evaluate every personal read using the supplied time, the existing goal settings versions, current records and existing pause, excusal, correction, grace-period and attempt-boundary rules. A correction is reflected on the next read; the MCP feature introduces no independent calculation rules.
- **FR-020**: WHEN an authorized personal query has no matching goals, attempts or results, the system SHALL return a successful empty result (or zero counts and N/A as appropriate), not an authorization or validation failure.
- **FR-021**: The system SHALL scope personal queries to the acting user's own goals and attempts. IF a requested goal or attempt does not exist within that scope, THEN the system SHALL return the existing corresponding not-found result ("This goal does not exist." or "This attempt does not exist.") without disclosing another user's information.
- **FR-022**: IF an anonymous visitor, administrator or deactivated registered user invokes a personal query, THEN the system SHALL refuse access without returning personal data, using the existing application authorization results. Administrator status grants no bypass.

**Public catalog and community reads**

- **FR-023**: WHEN a client requests the public catalog on behalf of an active registered user, the system SHALL return only existing publicly visible Published catalog habit details, excluding private custom habits and non-Published catalog habits.
- **FR-024**: WHEN an active registered user requests Consistency Bands, the system SHALL return the existing public band summaries and eligible participants' public display names grouped by band, preserving F010's consent, qualification, ordering and visibility rules. The response SHALL NOT include individual rank, percentage, result count or streak.
- **FR-025**: WHEN an active registered user requests catalog habit performance, the system SHALL return the existing public band and contributor count for each qualifying Published catalog habit. IF the contributor minimum is not met, THEN the system SHALL return "Insufficient community data" without its aggregate, band or exact count.
- **FR-026**: WHEN community consent is withdrawn or an account is deactivated, the system SHALL reflect that change on the next community read according to F010. Public views SHALL contain only the existing permitted projection, not private tracking data or identity fields.
- **FR-027**: WHEN an active registered user reads public community information, the system SHALL return the existing public projection regardless of that user's own participation state, without changing their consent.

### Host, page and integration requirements (outside the AC surface)

**MCP transport and capability boundary**

- **HP-001**: The application SHALL expose a standards-based MCP endpoint using Streamable HTTP in local and Azure-hosted environments, within the existing application deployment.
- **HP-002**: The MCP endpoint SHALL require a valid bearer token for every request that establishes or uses authenticated MCP access, including discovery and tool execution. IF authentication fails, THEN the host SHALL deny access without returning protected data. A previously established session SHALL NOT bypass subsequent validation.
- **HP-003**: WHEN an MCP tool is invoked, the host SHALL derive its acting user from the validated token and pass that user to the existing authorized Application use cases; a client-supplied account identifier SHALL NOT override that identity.
- **HP-004**: The MCP interface SHALL expose only read operations for current goals, commitments/evaluation periods, goal history and attempts, personal reports, published catalog habits, Consistency Bands and catalog habit performance. It SHALL NOT expose goal or record mutations, token management, consent changes, administrative capabilities, feedback, private account details, unrestricted database queries or other users' private data.
- **HP-005**: IF a client invokes an unknown tool, an unsupported operation or invalid tool arguments, THEN the MCP endpoint SHALL return a protocol-appropriate error without modifying tracking data or exposing private information.
- **HP-006**: The MCP server SHALL describe tools and their input parameters with machine-readable schemas and plain domain-language descriptions, including date ranges, valid state filters, report scope and community visibility constraints.
- **HP-007**: WHEN a read succeeds, the MCP server SHALL return machine-readable data with explicit dates, states, applicable units, counts and values; unavailable or N/A information SHALL be distinguishable from successful empty results. Error responses SHALL NOT be presented as successful data.
- **HP-008**: The MCP server SHALL reuse Application evaluation, reporting and privacy rules; it SHALL NOT calculate new domain figures from raw records or access private persistence data directly in tool handlers. Architectural boundaries and applicable ArchUnitNET rules SHALL cover the new entry point.
- **HP-009**: The MCP server SHALL remain client-independent, with no dependency on a language model, paid AI subscription or client-specific server implementation.

**Credential protection and hosting**

- **HP-010**: The application SHALL issue cryptographically unpredictable token secrets, persist only a non-recoverable verifier rather than the usable secret, and prevent token secrets from appearing in logs, exception messages, error pages, telemetry and demo seed data.
- **HP-011**: The host SHALL ensure that concurrent token issuance and regeneration cannot leave more than one valid token for the same account.
- **HP-012**: Remotely hosted MCP communication SHALL use HTTPS. Any unencrypted development endpoint SHALL be limited to a loopback address. Tokens SHALL NOT be accepted in URLs or query strings.
- **HP-013**: The host SHALL accept MCP access tokens only for the MCP interface; a token SHALL NOT establish a web browser session or authorize another application endpoint. An ordinary browser session alone SHALL NOT grant MCP access.
- **HP-014**: Logs, exception messages and error pages SHALL preserve the existing privacy rules, including exclusion of notes, custom habit names and recorded amounts. Tool error messages SHALL NOT disclose private source data.

**Profile and connection guidance**

- **HP-015**: WHILE an active registered user is signed into the web application, the Profile SHALL provide an MCP access section with token status, issuance/expiry information where applicable, and generation, regeneration and revocation controls. Other audiences SHALL NOT have access to credential management.
- **HP-016**: WHEN issuance or regeneration succeeds, the Profile SHALL display the new secret with a copy action and a warning that it will not be shown again. Subsequent page visits SHALL NOT display the secret. WHEN revocation succeeds, the Profile SHALL show that no valid token exists.
- **HP-017**: The MCP access section SHALL display the current environment's usable MCP endpoint URL and copyable setup examples for LM Studio, Claude Code and Codex using a token placeholder, not a previously issued secret. Guidance SHALL explain how to provide the token securely and update the client after replacement.
- **HP-018**: The MCP access section SHALL explain the read-only scope, the token's expiry and revocability, the need to keep it secret, and that cloud-based AI clients may transmit retrieved personal data to their providers. Local inference does not by itself guarantee the absence of client logging or other data transmission.
- **HP-019**: UI changes SHALL follow the existing design system and accessibility requirements of constitution IV. The relevant `design/` preview SHALL be updated before implementing the UI.

**Verification and demonstration**

- **HP-020**: Integration tests SHALL exercise authenticated MCP discovery and reads, invalid/expired/revoked credentials, deactivation and reactivation, repeated requests on established sessions, cross-account isolation, unsupported operations, and equivalence with Application results. Test token expiry boundaries and concurrent replacement using controlled time and the existing SQL Server integration-test approach.
- **HP-021**: The feature SHALL leave all previously locked acceptance scenarios unchanged and passing. New Application behaviour receives its own feature-local acceptance coverage. Host and UI behaviour receives unit, integration or selective UI coverage, not artificial Application acceptance wrappers.
- **HP-022**: The demonstration SHALL use existing representative synthetic data, including current and historical goal results and public community views; no valid token SHALL be generated by startup seeding. The presenter generates a token through Profile and revokes it after the demonstration. Reuse the existing showcase dataset; extend it only if a required demonstration state is absent, without changing previously locked seed expectations.
- **HP-023**: The feature SHALL provide a reproducible client smoke-check procedure for LM Studio, Claude Code and Codex. A protocol integration test is not a substitute for recording whether each real client has actually connected successfully.

### Design changes before build

- Update the Profile design preview to include MCP access, including no valid token, just-issued secret, valid token and revoked/expired states. Follow existing components and wording conventions. No separate setup wizard is required.
- Decide exact tool names and schemas, project/file organization and credential persistence during planning. The specification defines behaviour, not particular SDK attributes or database tables.
- Record a new ADR if the chosen authentication or hosting approach constitutes a cross-feature architectural decision under constitution Decision Discipline.

### Key Entities

- **MCP access token**: A time-limited, revocable credential bound to one registered user and restricted to the MCP interface; NOT a browser session, password or permission to modify tracking data. This is an access-control concept, not a new habit-tracking domain entity.
- Existing goal, attempt, commitment, evaluation period, consistency, streak, catalog habit and Consistency Bands retain their established meanings. Update CONTEXT.md only if a domain term is introduced or sharpened, in accordance with constitution I.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A registered user can generate a token from Profile and use the built-in instructions to connect LM Studio to a running Habit Tracker instance, without manual transfer of tracking records.
- **SC-002**: LM Studio retrieves current goals, pending/missed commitments, historical attempt information and public community views from the same authenticated endpoint. Demonstrate these using a tool-calling model and synthetic showcase data.
- **SC-003**: Claude Code and Codex each discover and invoke a read tool using the same endpoint and token mechanism without server changes.
- **SC-004**: All tested equivalent Application and MCP reads return the same domain results, including grace-period boundaries, corrections, attempt scopes and community thresholds.
- **SC-005**: Every tested invalid, expired, revoked or deactivated credential is denied; reactivation does not restore an invalidated token. No tested cross-account read returns private data.
- **SC-006**: No supported MCP tool modifies tracking data, and unsupported mutation attempts are rejected.
- **SC-007**: Authenticated MCP discovery and a read succeed in both local and Azure-hosted environments.
- **SC-008**: The existing locked acceptance suite remains unchanged and passes alongside the new feature's acceptance, integration and relevant UI/architecture tests. Verification not executed is explicitly reported as unverified.

## Out of Scope

- MCP mutations of goals, attempts, records, notes, excusals, pauses, account settings, token lifecycle or community consent.
- Embedded chatbot, server-side LLM inference, autonomous goal management or conversational memory.
- OAuth authorization server, multiple active tokens, per-client permissions or a separate deployment.
- New community sharing, ranked leaderboards, individual community percentages, unrestricted aggregates, or a combined personal consistency score across goals or attempts.
- Interactive connection wizard, production-scale infrastructure and new demo accounts solely for MCP.

## Decisions due before acceptance criteria

The six owner decisions are recorded above. The following are delegated defaults in this draft, selected for security, testability and compatibility with earlier specs, rather than additional owner interview answers:

- Deactivation invalidates the existing token permanently; reactivation requires a fresh token. Revoking a nonexistent or expired credential is idempotent. Expiry uses elapsed days, not local calendar days.
- Administrators cannot provision MCP credentials, preserving the existing registered-user-only personal tracking boundary. Public community views remain available through the website as before.
- Date-range reads accept 1–366 inclusive dates and return whole overlapping weekly periods, matching existing history semantics. Attempt-specific and multi-goal reads are additional read capabilities where not already available; personal consistency remains per goal/attempt. The new period-specific consistency query is distinct from the existing full report and must not change it.
- Use the existing public Consistency Bands projection instead of the colloquial leaderboard wording from the interview. No below-threshold values or new personal/account fields are exposed.
- The acceptance translator should use deterministic, concrete synthetic scenarios for the new behaviours, reuse existing coverage where suitable, and list host/page-only scenarios as outside the Application AC surface. Before locking, review FR coverage and run the actual installed checker. No change to Speckit-AC is intended.

No known earlier product decision is intentionally superseded. If a conflict with SPEC.md, ARCHITECTURE.md, an existing ADR or a locked scenario is identified during the spec critic pass, raise it with the owner instead of silently changing earlier behaviour.

## Assumptions

- The selected clients support Streamable HTTP and bearer authorization; the selected local model supports tool calling. Actual interoperability must be demonstrated, not assumed from documentation alone.
- Existing Application read operations are reused wherever sufficient. Extend them only for the agreed scope; no direct persistence shortcut or duplication of domain evaluation is permitted.
- Historical information is limited to retained data and existing permissions. The feature does not introduce a new retention policy.
- AI-generated interpretations may be incorrect; only tool results and their authorization are Habit Tracker's verification responsibility.
- This is an input draft for the Spec Kit / Speckit-AC workflow, not a locked acceptance artifact. No implementation, generated acceptance.md, Gherkin or test run is claimed by this document.
