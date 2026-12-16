# Forge Continuation Brief — Documentation-to-Working-Experience Plan

> **Purpose:** This is The Forge's own continuation / reprimer. Update it as work proceeds so a reset can resume from repository evidence instead of relying on chat history.
>
> **Scope boundary:** Maintain this document in **TheForge**. FSM_COS has its own independently maintained reprimer; do not edit FSM_COS as part of this work.

## Resume immediately

1. Confirm the live branch head and open pull requests before changing files. The initial snapshot was `ca8283b67266d30580a681fdedde1dc6066bb24d`; most recently observed before this brief update was `a54e64d37dcfd0e5f513c1da791aa8875e0d9d4e`. Re-check because another contributor/LLM may have advanced it.
2. Work only in `TrentBest/TheForge` unless the user explicitly redirects the task. Do not make further FSM_COS changes.
3. Review the documentation inventory and source/tests together. Treat prose as a claim to verify, not proof that a feature exists.
4. Choose one small, observable vertical slice at a time. Implement it in the provider-neutral .NET core first, add tests, then connect it to a host/UI.
5. Keep progress and unresolved choices here. Report repository, branch, commit/PR, evidence, and the next step.
6. Do not merge a PR or publish a NuGet package without the user's explicit approval. Keep any package-publishing workflow safely disabled by default; never publish as a side effect of documentation work.

## Product north star

**The Forge authors. FSM_COS composes. FSM_Execution executes. The host manifests the result.**

The Forge is itself an Experience: a provider-neutral authoring environment for assembling, configuring, inspecting, validating, and eventually publishing portable Experiences from versioned MicroBundles. It must not become a mandatory authoring client. External tools and programmatic authors must be able to submit portable artifacts through the same validation path.

The product requirement is a **fully diegetic Forge**: Forge is a place inside the authored Experience, with the authored world around it and authoring tools encountered in-world. Tethering/relocation and diegetic interaction are core product behavior, not an optional mode or merely a future visual layer. Build toward that through small, testable vertical slices; do not pretend the current provider-neutral .NET core already implements the spatial experience, and do not let renderer-first work substitute for a functioning authoring loop.

## Ownership boundaries

- **Forge:** authored Experience and drafts; typed authoring values; composition intent; authoring configuration documents; revision/history; diagnostics; portable artifact preparation; authoring UI/session state.
- **MicroBundleDomain:** neutral MicroBundle identity, descriptors, dependency/provider declarations, and field/schema descriptions. No Forge UI, host geometry, renderer, or runtime-composition dependency.
- **MicroBundleRepository:** immutable artifact storage, identity/integrity, retrieval and publication concerns.
- **FSM_COS:** runtime manifest, version/dependency resolution, arbitration/composition, and RuntimeAssembly under its released contract. Do not modify FSM_COS in this workstream.
- **FSM_API:** real runtime FSM definitions, contexts, lifecycle, processing groups, and deferred mutation semantics; use its actual public API when implementing live behavior changes.
- **Host (WebPage/AnyApp/other):** execution loop, presentation, platform facilities, and manifestation of RuntimeAssembly.

Do not blur authored source, runtime configuration payload, runtime manifest, repository artifact, or host presentation. Do not imply that a draft edit or successful manifest compilation changed a live runtime.

## Latest verified checkpoint — 2026-12-08

- PR #9 targets `development`; head `01a254f777ea1aa2efff06448400125456c4c463`; comparison reports 168 commits ahead / 5 behind and `mergeable=false`. Do not merge or retarget as part of this work.
- PR #14 remains a draft documentation-only proposal targeting `development`; head `7b914d0160fba8cdd9c7ec575af3cad1fe79f7c6`; 2 commits ahead / 5 behind.
- The architecture wording is aligned: Forge authors; FSM_COS composes; FSM_Execution executes; host manifests the result.
- MicroBundleDomain 1.0.1 field schema has names, kinds, nested children, defaults, and numeric bounds, but no stable parameter IDs or payload codec contract. Forge's fixture codec is not evidence of a production MicroBundle codec. Keep typed edits editor-only until an owning contract and real consumer-acceptance test exist.
- No Pages deployment, package publication, merge, branch deletion, or `master` change has been performed.

## Repository snapshot at time of writing

- Repository: [TrentBest/TheForge](https://github.com/TrentBest/TheForge)
- Default branch: `master`
- Active working branch: `forge/native-experience-authoring`
- Last observed branch head before this continuation-brief update: `07bb19e50b219290be4221cc191022b3ec543b17`; re-check live head and Actions before resuming.
- Existing pull request: [#9 — feat: establish Forge as provider-neutral Experience authoring](https://github.com/TrentBest/TheForge/pull/9) (verify current status and head before acting)
- Current core targets .NET 10 and contains an Experience model, revisioned in-memory draft, read-only MicroBundle schema inspection, immutable typed field values, schema-value validation, and a minimal external-submission wrapper. Typed values/validation are integrated into revision-safe draft edits; runtime payload encoding remains unavailable without a compatible codec.
- The Forge core currently has direct package references to FSM_COS `0.1.0-alpha.3` and MicroBundleDomain `1.0.1`. Unused GUI.Core and FSM_Serialization references were removed from the core project because no current source uses them; add them back only when a tested capability requires their APIs. Do not target an unpublished API/package.
- At the time this brief was created, the branch was focused on a provider-neutral authoring core; do not assume a browser/desktop Forge UI is already connected to it.
- The repository includes a legacy Unity project. Preserve useful design history, but do not treat Unity as the new runtime foundation or let legacy files obscure the provider-neutral path.

## Systematic work queue

Keep statuses honest: **Implemented** requires code and relevant tests; **Partial** means a working subset with explicit limitations; **Proposed** is design only; **Decision required** means a semantic choice blocks safe implementation; **Deferred** is intentionally later.

### P0 — Make the repository's story trustworthy

- [x] Re-check live branch/PR state: PR #9 targets `development`, not `master`. At the 2026-12-08 checkpoint its head is `01a254f777ea1aa2efff06448400125456c4c463`, 168 commits ahead and 5 behind `development`; GitHub reports it as not mergeable. Keep it open and unmerged pending reconciliation.
- [ ] Read every current documentation file and compare every implementation-status claim against source and tests.
- [ ] Make the README, documentation index, architecture note, composition design, configuration boundary, and vertical-slice documents agree on current contracts and status.
- [x] Add this continuation brief and link it from the documentation index.
- [ ] Record decisions and unresolved questions rather than silently inventing behavior.
- [x] Confirm `.github/workflows/forge.yml` runs restore/build/test for the .NET 10 test project and has no package-publish job. Exact-commit CI passed for the documentation commits (PR run [37985504308](https://github.com/TrentBest/TheForge/actions/runs/37985504308), commit `0121b20aded4e83eafa1124f0803bd0f89179a31`).

### P1 — Complete a useful, testable authoring core
- [ ] Adopt MicroBundleDomain's upstream explicit `ParameterId` contract through a distinct versioned package or an explicit source pin; Forge currently consumes the published 1.0.1 package and must not assume the newer development-source API is present. Then migrate durable authored overrides to stable IDs and define rename/removal/version-migration semantics; keep display-name paths for diagnostics only.
- [ ] Evaluate ProtocolAi as an optional name-to-integer identity adapter, without adding a mandatory dependency until the parameter-ID ownership/versioning contract is explicit.


- [x] Introduce an immutable typed field-value model for String, Integer, Float, Boolean, and Object; values do not round-trip through display strings.
- [x] Establish schema-value rules for type matching, inclusive numeric bounds, non-finite floats, nested diagnostic paths, unknown supplied fields, and read-only detached object values. Missing values are allowed; defaults are not silently applied.
- [ ] Define stable field-path identity and decide how duplicate/invalid schema field names are reported.
- [x] Integrate validation-before-acceptance into ForgeExperienceDraft: rejected edits preserve the previous valid state and revision; no-op edits do not advance revision; clearing an edit restores baseline while revision remains monotonic.
- [x] Define `IForgeMicroBundleConfigurationCodec` and an exact-ID/version registry; codecs own payload format, decode behavior, and merge semantics. The draft uses them only when an exact matching codec is supplied.
- [ ] Implement a production codec for a real MicroBundle and prove its emitted payload is accepted by that MicroBundle. Never guess JSON, binary layout, or field order from schema metadata.
- [x] Add tests for culture independence, bounds, nested paths, detached snapshots, unknown fields, rejected edits, no-op edits, identity mismatch, revision preservation, clear-to-baseline, and refusing to compile typed edits without a codec.
- [x] Keep opaque byte-payload editing separate from typed editing; when typed edits exist, require an exact-ID/version codec and refuse silent loss.
- [ ] Define a portable Forge project/Experience artifact format and round-trip persistence only after its schema/version and compatibility semantics are explicit.
- [ ] Preserve provenance and diagnostics through parse → validate → resolve → compile.

### P2 — Prove the composition path end to end

- [ ] Define stable artifact identity/version and explicit resolution policy; never silently substitute versions.
- [ ] Validate duplicate entries, conflicting versions, dependencies, and nested-Experience graph cycles with actionable paths.
- [ ] Keep portable authored artifact separate from the FSM_COS runtime manifest.
- [ ] Migrate the Forge compiler only when the intended released FSM_COS contract is actually available; adapt versioned roots and configuration delivery as separate concerns if the published contract requires it. Do not modify FSM_COS to make Forge fit.
- [ ] Demonstrate one deterministic path: author MicroBundle/Experience → validate → save artifact → publish/store immutable artifact → retrieve and verify identity/hash → compile/compose → observe RuntimeAssembly at a host.
- [ ] Use a small fixture capability and test every boundary. Avoid a broad multi-package migration without a passing vertical-slice proof.

### P3 — Make the Forge an actual usable Experience

- [ ] Identify the intended first host and the smallest runnable entry point; prefer an existing host/Workshop path rather than inventing a second architecture.
- [ ] Connect a minimal non-spatial composition inspector to the provider-neutral core.
- [ ] Show Experience identity, selected MicroBundles, dependencies, schema inspection, configuration/edit validity, and compilation diagnostics from real model state—not hard-coded marketing copy.
- [ ] Provide a clear unsupported/error state when schemas, codecs, artifacts, or providers are absent/incompatible.
- [ ] Add optional tooling-provider discovery only after the non-spatial authoring/edit seam is proven.
- [ ] Prototype the diegetic/tethered Forge after core authoring semantics are sound; keep tether, transforms, selection, focus, and other session presentation separate from portable Experience content.
- [ ] Connect live preview only with explicit revision scoping and a safe host/FSM_API lifecycle. Do not claim preview or live mutation before it is demonstrated.
- [ ] Later: external submissions, durable publication workflow, permissions/security, provenance, provider sandboxing, spatial tool placement, and multi-host portability.

## Documentation audit inventory

Audit in small batches, then update this table as each file is checked against source/tests.

| File | Main question | Initial status |
|---|---|---|
| `README.md` | Does the front door clearly separate vision, current implementation, and next working path? | First pass updated; deeper review remains |
| `DOCUMENTATION_INDEX.md` | Does every major document have a useful entry and status? | Updated with continuation brief; first pass complete |
| `docs/ARCHITECTURE.md` | Are package ownership and current-vs-proposed behavior accurate? | Updated with typed-value milestone; deeper source audit remains |
| `docs/diegetic-experience-authoring.md` | Which in-world authoring ideas are decisions, open questions, or implementable slices? | First pass complete; design-only status is explicit |
| `docs/experience-composition-design.md` | Are portable artifact, graph, validation, and runtime compilation boundaries explicit? | Updated for typed draft validation and lossy compiler limitation; first pass complete |
| `docs/forge-owned-configuration-boundary.md` | Does the draft/typed-value/codec/persistence boundary match code? | Updated with typed values, validation, and revision-safe draft edits; codecs remain open |
| `docs/live-authoring-ontology-and-cloning.md` | What is the smallest safe revision/clone/preview increment? | First pass complete; preview/clone remain proposed |
| `docs/microbundle-assembly-adventure.md` | Which metaphorical assembly stages map to tested contracts? | First pass complete; proposed pipeline is explicit |
| `docs/tooling-provider-contract.md` | Are provider/tool semantics distinguished from runtime MicroBundle providers? | First pass complete; proposed API status is explicit |
| `docs/tooling-provider-first-vertical-slice.md` | Is the read-only inspector accurately described and is the next slice concrete? | Updated: typed value validator and revision-safe draft editing are implemented; codecs remain open |
| `src/**`, `tests/**` | Do all public behaviors and stated claims have relevant tests? | Current core/tests inspected; full claim-by-claim audit remains |
| `.github/workflows/**` | Are build/test jobs active and package publication explicitly gated? | Build/test workflow verified; no publish job exists in this workflow |

## First-pass audit notes (2026-10-09)

- `DOCUMENTATION_INDEX.md`: updated to link this brief; CI passed on the resulting commit.
- `docs/forge-owned-configuration-boundary.md`: updated to reflect typed-value editing, exact-ID/version codec resolution, and codec-backed compilation; production codec and persistence remain open.
- `docs/experience-composition-design.md`: first-pass review correctly labels the portable artifact/nested graph pipeline as proposed and distinguishes it from the currently flat editor model. Current compiler output still only emits `BundleRequest` ID/configuration; descriptor version, dependencies/providers, and ontology are not represented by that legacy runtime manifest. Treat this as a real integration limitation, not as successful end-to-end composition.
- `docs/live-authoring-ontology-and-cloning.md`: updated to distinguish the implemented revision-safe typed field-edit seam from still-proposed preview, published-source cloning, provenance, publication gate, and diegetic vending.
- `docs/experience-composition-design.md`: updated to describe the typed draft-edit seam without overstating the still-missing portable artifact, graph resolution, or codec stages.
- `docs/diegetic-experience-authoring.md`: correctly labeled design exploration; spatial model, authoring lifecycle, nested composition, and publication/trust concerns are not presented as complete implementation.
- `docs/microbundle-assembly-adventure.md`: correctly labeled proposed pipeline; the claw, assembly show, integer-backed mapping, and publication flow are not claimed to exist.
- `docs/tooling-provider-contract.md`: correctly labeled proposed; no public diegetic tooling-provider API is claimed to exist.
- `docs/tooling-provider-first-vertical-slice.md`: updated to record typed values and revision-safe draft editing while distinguishing them from codec support, providers, and spatial behavior.
- `docs/ARCHITECTURE.md`: updated to record typed values and revision-safe draft editing; full line-by-line source verification remains open.
- `README.md`: updated to link the continuation brief and major design documents, expose the lossy legacy compiler limitation, list only current direct package dependencies, and distinguish the new typed validator from not-yet-integrated draft editing.
- `src/TheSingularityWorkshop.Forge/TheSingularityWorkshop.Forge.csproj`: removed unused GUI.Core and FSM_Serialization direct dependencies; current code only uses FSM_COS and MicroBundleDomain.
- Typed value implementation: `aae363f1ef2378bf2e71e9d6fb5c6fc4d504610a`; tests: `b1d41a753c2bcdf7b786f9635a703a9ca48b9157`. CI passed on the test commit via [PR run 37986169800](https://github.com/TrentBest/TheForge/actions/runs/37986169800) and [push run 37986162045](https://github.com/TrentBest/TheForge/actions/runs/37986162045). Subsequent documentation updates are being checked on their exact commit; the workflow is build/test only and contains no publish job.

## Earlier typed-value implementation (2026-10-09)

- Added `src/TheSingularityWorkshop.Forge/ForgeFieldValue.cs`: immutable typed values for String, Integer, Float, Boolean, and nested Object; schema validator emits machine-readable diagnostics with dotted field paths, enforces numeric bounds and finite floats, rejects unknown supplied fields, and deliberately neither fills defaults nor serializes runtime bytes.
- Added `tests/TheSingularityWorkshop.Forge.Tests/ForgeFieldValueTests.cs`: checks detached/read-only object values, duplicate/blank keys, kind mismatch, bounds, culture-independent numeric validation, non-finite floats, nested paths, unknown fields, and omitted values.
- CI passed on `f76a28dced931025b9dcce04aa970eccdb051e03` via [PR run 37986541190](https://github.com/TrentBest/TheForge/actions/runs/37986541190) and [push run 37986537112](https://github.com/TrentBest/TheForge/actions/runs/37986537112), including the revision-safe draft edit implementation and tests. Later documentation commits are still being verified on exact HEAD; check latest status before calling the branch green.
- Integrated typed values into `ForgeExperienceDraft.TrySetFieldValue` with exact schema identity/version matching, validation-before-acceptance, no-op handling, monotonic revision changes, clear-to-baseline support, and an explicit refusal to compile typed edits without a codec. Tests cover accepted/rejected/no-op edits, revision safety, identity mismatch, and the codec boundary.
- Corrected a compile issue found by CI (explicit diagnostic constructors) and removed a test that tried to construct duplicate schema fields, which MicroBundleDomain correctly forbids. The validator retains defensive duplicate handling.
- Added `IForgeMicroBundleConfigurationCodec`, exact-ID/version `ForgeConfigurationCodecRegistry`, and `ForgeExperienceDraft.ToExperience(codecResolver)`. Typed edits now require an exact codec; encode/decode is tested with a test-only fixture codec, not a real MicroBundle implementation. Architecture review also confirmed that MicroBundleDomain 1.0.1 exposes field names but no stable parameter IDs. Next priority is to settle the parameter-ID contract (ID ownership, nesting, version compatibility) and evaluate ProtocolAi as an optional identity adapter before implementing a production codec. Do not mistake the fixture format for a production wire format.

## Latest incremental implementation (2026-10-09)

- `ForgeExperienceDraft.TrySetFieldValue` validates schema-backed edits before mutation; rejection preserves draft values/revision, no-op edits do not advance revision, and clearing an edit can restore baseline without rewinding revision.
- Added `IForgeMicroBundleConfigurationCodec` and `IForgeMicroBundleConfigurationCodecResolver`, plus `ForgeConfigurationCodecRegistry` with exact MicroBundle ID/version matching and duplicate-registration rejection.
- `ToExperience(codecResolver)` now uses a matching codec for typed edits and refuses missing/mismatched codecs rather than silently discarding values. The codec owns its payload format and merge semantics.
- Tests cover exact-version lookup, missing/wrong-version refusal, and a deterministic encode/decode round trip using a **test-only fixture codec**. No production MicroBundle codec exists yet.
- Codec implementation commits: `b847bdc088ee19a73bbb5a08bbb0875f5e4de65b`, `c353825be740a18bfb6642c2f4ccfe615fa6bf20`, `7f97882041327216308279cdd91432a4a617491b`. Documentation has been aligned; check exact-HEAD Actions before calling the slice green.

## Acceptance rule for every increment

A slice is not complete until it has:
1. a clearly bounded responsibility and explicit owner;
2. code in the correct layer;
3. tests that fail before and pass after the change;
4. a build/test result on the exact commit;
5. documentation updated to say what is implemented and what remains;
6. no accidental dependency inversion, package publication, or unapproved merge.

Prefer one coherent, reviewable change over many speculative abstractions. Keep the default branch stable; do not merge work merely because it exists.

## Resume report format

At the end of each work session, update this brief with:
- current branch and exact HEAD;
- commits/PRs touched;
- files changed and observable behavior;
- exact CI/build/test evidence (or explicitly say not verified);
- newly discovered risks or decisions;
- next one to three actions, ordered by dependency.

## Workshop footer

<p align="center"><em>The Singularity Workshop — Tools for the curious, the bold, and the systemically inclined.</em><br><strong>Because state shouldn't be a mess.</strong></p>


## Direction pivot captured — HeadlessAi and the living Forge (2026-10-09)

- Added [HeadlessAi and the Living Forge](headless-ai-and-living-forge.md) as a **proposed direction note**, and linked it from DOCUMENTATION_INDEX.md. This captures the user's new concept without misrepresenting it as implemented.
- **HeadlessAi** is proposed as a standalone, provider-neutral NuGet package for configured HTTP-agent communication with AI endpoints. It is not an AI model. GPT, Gemini, Claude, and other providers require explicit request/response contract handling; do not assume one universal body format.
- **ProtocolAi and GrammarAi are optional integrations**, not required dependencies. The basic HeadlessAi package must remain useful without either one and must not depend on The Forge or FSM_COS.
- **Horsemen/riders** describe configurable endpoint profiles and agent instances metaphorically. Keep reusable provider profile identity distinct from running agent/session identity, permissions, context, budget, and lifecycle.
- **Living Forge vision:** Hermit is a full-size humanoid guide/agent that explores tools and demonstrates possible parameter changes. It may be playful, but exploratory activity must remain sandboxed and must not silently commit authored changes or mutate a live runtime.
- **Visual scale language:** Minions are 1/3 Hermit size; Titans are 3× Hermit size. These are presentation metaphors, not permissions or measures of intelligence. Dramatic staging should be driven by actual task/impact state, not fake progress.
- **Visible consequence pipeline:** intent → impact analysis → preview/approval → staged work → observable change → verification. Example: changing a distant mountain range's age can dispatch a swarm of small visual workers and a few Titans toward the affected range, with the result grounded in real work states and a verifiable outcome.
- **Safety/ownership rules:** secrets stay outside ordinary config/artifacts/logs; tool permissions are explicit; model output is not executable by default; consequential changes require approval; distinguish proposal, draft edit, accepted authored change, and live runtime mutation.
- **Recommended first HeadlessAi slice:** credential-safe provider profile plus one HTTP adapter, injected transport, fixture-based tests, cancellation/timeouts, structured diagnostics, and secret redaction. Validate a second provider before over-generalizing the abstraction.
- **Recommended first Forge visual slice:** Hermit inspects one real schema parameter, proposes one typed edit, presents impact/preview, and waits for accept/reject. Add theatrical Minion/Titan staging only after task-state mapping is real.
- **Unresolved HeadlessAi decisions:** generic request vs provider-profile/session API; first provider set; stable identity/version; ownership of conversation history and cost accounting; tool authorization; secure secret resolution; host-independent proposal/task contracts; mapping visual worker counts to real work.
- Prior exact-head run for 6e9d7e3097fc3ed3279176b6a03c51492f7c5cfd completed successfully: [GitHub Actions run 37987648451](https://github.com/TrentBest/TheForge/actions/runs/37987648451). The new documentation commits still require exact-head CI verification; do not claim them green until checked.
- Current working branch remains forge/native-experience-authoring; PR #9 remains open against master. No merge, NuGet publication, or FSM_COS edit was performed.
- **Next actions after this pivot:** (1) verify CI on the new documentation head; (2) pause Forge's earlier parameter-ID/codec implementation queue unless the user redirects back to it; (3) start HeadlessAi contract/provider research in a separate short-lived branch or repository only after checking whether a HeadlessAi repository already exists and agreeing the first provider slice.



## Continuation update — Forge-time preparation boundary (2026-10-11)

- Reconciled the current Forge authoring work with the Forge-time/runtime split documented in [PR #14](https://github.com/TrentBest/TheForge/pull/14) and tracked by [issue #13](https://github.com/TrentBest/TheForge/issues/13). This is a proposed architecture direction; no compiler, prepared artifact pipeline, or MetaDev driver is claimed implemented.
- The existing Forge core remains an in-memory authoring model. `ForgeExperience.Compile()` currently emits the current FSM_COS `RuntimeManifest`, but the current projection carries only MicroBundle ID and configuration bytes; ontology, version, dependencies, and providers are not represented in that runtime manifest. Do not describe this as a complete portable artifact or complete composition pipeline.
- Read-only inspection of MicroBundleDomain 1.0.1 confirms `MicroBundleField` exposes a name, kind, default, numeric bounds, and nested children, but no stable parameter ID. Names are validated as non-empty and unique among siblings. The current Forge typed editor therefore addresses fields by names and paths; those are not safe substitutes for stable parameter identities.
- **Still blocked:** a production configuration codec that writes parameter-ID/value overrides needs a clear parameter-ID owner and cross-version compatibility rule. Keep ProtocolAi optional; do not add it as a required dependency or invent IDs from display names.
- Next implementation sequence: (1) keep the portable authoring/artifact contract separate from FSM_COS's runtime manifest; (2) resolve stable parameter identity ownership before changing typed-value keys or writing a production codec; (3) implement deterministic preparation only after the artifact schema and invalidation rules are explicit; (4) validate with tests on the exact branch head.
- Constraints remain unchanged: work in TheForge for this task; do not modify FSM_COS; no merge, package publication, or release-gate changes without explicit authorization.


## Incremental implementation — portable Experience artifact v1 (2026-10-11)

- Added `ForgeExperienceArtifactSerializer` in `src/TheSingularityWorkshop.Forge/ForgeExperienceArtifactSerializer.cs`. Schema version 1 is a strict UTF-8 JSON envelope for a flat Experience: ID, name, ontology, ordered MicroBundle IDs/versions/dependencies/providers, and opaque configuration bytes (Base64 in JSON). Unsupported schema versions and unknown JSON properties are rejected. Array order is preserved.
- Added `ForgeExperienceArtifactSerializerTests.cs` for metadata/configuration round-trip, deterministic serialization, unsupported schema version, unknown properties, and empty input.
- Updated README, `docs/experience-composition-design.md`, and `docs/forge-owned-configuration-boundary.md` to state the exact implemented scope and limitations. This artifact is separate from FSM_COS's current RuntimeManifest; it does not serialize the draft's typed field dictionary, stable parameter-ID/value overrides, nested Experiences, or provenance.
- Commits for this increment: serializer `2224f251ea37a1d05226a3c77319aecb368f5b94`; tests `2547aa838e0ecde0a85dc52833eea8ebeac72378`; docs `903d82f99f888194c9997d7ce75cd215fe062e34`, `4fed27a1c475ed59c3da2b4a0d95dbd5d8af3211`, `581e004d75ad2e0cf53b65ed9b7fc8f634f6cd00`; this continuation update follows them.
- **Verification update:** the initial status above was superseded by exact-head GitHub Actions run [38181453923](https://github.com/TrentBest/TheForge/actions/runs/38181453923) (run 267), which completed Restore, Build, and Test successfully on commit `4cbd902bdb2562682942d39e0bf105de2ae3fac5`. No merge, publish, or release-gate change was made.
- Next: perform a focused artifact round-trip compatibility review and continue toward the separate parameter-ID ownership decision. Keep parameter-ID ownership as a separate explicit decision before changing typed value keys or creating a production codec.


### Artifact envelope clarification — format identity

- Added the explicit format identifier `thesingularityworkshop.experience` alongside schema version 1, and a test that rejects a different format identifier. The artifact reader remains strict about unknown properties and schema versions.
- Follow-up source/test/documentation commits: `0c363a9050d7b0f2cd6f556e9b90c1976b5679a3`, `33780fe5842ed16eeab19282e617483be05c604b`, `080318bf1e3e892dfe994b9c087cb01749d3d458`, `7b1ac62fa897ed25abaff965bd2ef4cd3097eb6f`, `96f443469445df9c5b5251187acec7a92faefd97`, and `77b1f53aaf62dee2778c8000870202adbae8e222`.
- Verification is green on commit `4cbd902bdb2562682942d39e0bf105de2ae3fac5`: [GitHub Actions run 38181453923](https://github.com/TrentBest/TheForge/actions/runs/38181453923) completed Restore, Build, and Test successfully.


## Latest verification — portable artifact golden contract (2026-10-11)

- Added a golden JSON contract test for the exact version-1 envelope shape, including the format identifier and Base64 configuration representation. This complements round-trip/determinism and invalid-format/version/property tests.
- Exact PR-head commit `d70f4341675075f5111223594376ce3eedd401ac` passed GitHub Actions run [38181527942](https://github.com/TrentBest/TheForge/actions/runs/38181527942), run 273: Restore, Build, and Test all succeeded.
- PR #9 remains open and unmerged, base `master`; no NuGet publication or release-gate change was made. The serializer is still an initial flat artifact envelope, not a full composition/submission pipeline.


## External artifact submission entry point — 2026-10-11

- Added `ForgeExperienceArtifactSerializer.DeserializeSubmission`. It parses only the supported format/schema, wraps the result in `ForgeSubmission`, records format ID and schema version, and runs the wrapper's basic validation. It deliberately does **not** claim dependency resolution, source trust, publication, or full submission diagnostics.
- Added a test proving a portable artifact can enter that submission boundary without using a Forge UI, and updated README/composition docs to distinguish the entry point from the full future pipeline.
- Exact PR-head commit `7d2ef545af6c18bbdf26ab878ca9731078bf2a47` passed GitHub Actions run [38181620265](https://github.com/TrentBest/TheForge/actions/runs/38181620265), run 282: Restore, Build, and Test all succeeded.
- The PR remains open/unmerged; no publication or release-gate change was made. The next substantive blocker is still stable parameter-ID ownership and cross-version semantics, not JSON serialization.


## Continuation update — nested authoring and real MicroBundle pilot audit (2026-12-08)

- Added an overload of `ForgeExperienceDraft.TrySetFieldValue` that accepts `IReadOnlyList<string>` schema path segments. This supports nested object edits without making dotted field names ambiguous. The implementation resolves the path against the exact-ID/version schema, rejects unknown/ambiguous paths and traversal through scalar fields, validates the rebuilt top-level object, and only then mutates the draft.
- Added tests for nested object edits, a legal field name containing a dot, numeric-bound rejection preserving the previous value/revision, and scalar-path rejection.
- Updated `docs/forge-owned-configuration-boundary.md` to reflect nested path support and the remaining distinction between editor-time names and durable parameter identity.
- Real consumer audit: inspected `TheSingularityWorkshop.Experiences`'s `ForgeMicroBundle` and `ElementMicroBundle`. Both implement `IMicroBundle`, but neither currently declares a configurable `MicroBundleDefinition` nor consumes a configuration payload. ForgeMicroBundle builds a GUI portal in `Load`; ElementMicroBundle exposes an Element definition. Neither is a valid production codec pilot today.
- The production codec blocker is therefore refined: choose a domain MicroBundle that actually reads configuration from `IMicroBundleLoadContext`, and obtain its owning schema/payload contract. Do not add fake configuration to the Forge portal merely to satisfy a fixture test.
- Changes on `forge/native-experience-authoring`: `8709aa99798f7af8b63d105e25139bba379784c9` (nested path API), `0791f65b4a62b3437706ad17de0fa9ae8508cd37` (tests), `1e219bd1099fb68f6dd657e217b8b9a55b11d2e7` (configuration boundary documentation), and `87be73f09a01c39dbd59249805e9160cab8d9398` (continuation record).
- Verification: exact documentation head `87be73f09a01c39dbd59249805e9160cab8d9398` passed GitHub Actions run [48223100853](https://github.com/TrentBest/TheForge/actions/runs/48223100853), run 301. The `build-test` job completed Restore, Build, and Test successfully.
- Next: (1) verify exact-head CI; (2) find a genuinely configurable MicroBundle and its owner; (3) keep PR #9 currently compares 173 commits ahead / 5 behind `development` and remains non-mergeable; PR #14 remains a separate draft docs proposal. TheForge repository Pages are currently disabled (`has_pages: false`), so the StoryBuilder scene handoff is a design coordination effort, not a live TheForge deployment. No merge, Pages enablement, or deployment was performed.


## Continuation update — exact-head verification and documentation correction (2026-12-09)

- Verified commit `3a381ba42a601a0c19d375ec188bd5b88d562358` with GitHub Actions run [48223252895](https://github.com/TrentBest/TheForge/actions/runs/48223252895), run 302: Restore, Build, and Test all succeeded.
- Corrected a stale sentence in `docs/forge-owned-configuration-boundary.md` that still described typed draft integration as future work. The document now correctly records that the revisioned draft stores typed values, supports exact nested path-segment edits, validates before mutation, and exposes detached snapshots; durable persistence remains future work.
- Documentation correction commit: `801626aa97d3085800acebd283c835fbd3951946`. Exact-head workflow run [48228481253](https://github.com/TrentBest/TheForge/actions/runs/48228481253) was queued when this brief was updated; verify its completion before calling this new head green.
- Current PR #9 head is `801626aa97d3085800acebd283c835fbd3951946`; comparison against `development` reports 175 commits ahead / 5 behind and remains diverged. Do not merge, rebase, retarget, or delete branches without approval. PR #14 remains a separate draft documentation proposal.
- Code-search attempts did not identify an additional configurable MicroBundle pilot in Experiences or MicroBundleDomain; the previously inspected ForgeMicroBundle and ElementMicroBundle remain unsuitable. A real owner-defined schema/payload contract is still required before a production codec can be implemented.
- StoryBuilder coordination remains on issue [#21](https://github.com/TrentBest/StoryBuilder/issues/21); TheForge technical boundary remains tracked in [issue #13](https://github.com/TrentBest/TheForge/issues/13). Pages remain disabled; no enablement or deployment was performed.


## Continuation update — architecture/README truth alignment (2026-12-09)

- Exact-head CI run [48228522030](https://github.com/TrentBest/TheForge/actions/runs/48228522030), run 304, passed Restore, Build, and Test on commit `7bc53ce8e46f287f4bbe0bf5299ffa70d23b16a`.
- Re-read the implementation and architecture status. Corrected `docs/ARCHITECTURE.md`: the versioned portable flat Experience artifact v1 serializer and read/write round-trip are implemented; durable project/draft persistence (including typed editor-value persistence), nested composition, and publication remain future work. The architecture note now also calls out the current FSM_COS manifest compiler as a deliberately limited bridge.
- Corrected `README.md` so it no longer implies nested Experience composition, live capability discovery, or production configuration codecs are already available. It now distinguishes the current flat model, revisioned in-memory draft, typed validation, and artifact v1 from the unimplemented product direction.
- Architecture correction commit: `7e410963830a6e5d512c925ec3d453315241aab2`; exact-head run [48245573720](https://github.com/TrentBest/TheForge/actions/runs/48245573720), run 305, passed Restore, Build, and Test.
- README correction commit: `206bf74789133164eba0747c3b4db031c6f15514`; run [48245632226](https://github.com/TrentBest/TheForge/actions/runs/48245632226), run 306, was in progress at this update. Verify its completion before calling the latest head green.
- PR #9 remains open and targets `development`; current comparison is 176 commits ahead / 5 behind, status `diverged`. Do not merge, rebase, retarget, or delete branches without approval. PR #14 remains a separate draft design/documentation proposal.
- StoryBuilder's shared narrative coordination remains [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21); TheForge's bounded destination and evidence contract remain [TheForge #17](https://github.com/TrentBest/TheForge/issues/17). The truthful showcase is **The Forge Workshop**: inspect schema, make valid/invalid typed draft edits, inspect the flat artifact, then show the FSM_COS → FSM_Execution handoff as an architecture boundary—not live execution.
- The production codec gate remains open: no inspected real MicroBundle has yet supplied both an actual configuration consumer and an owner-defined schema/payload contract. Do not infer wire format from display names or fabricate a pilot.
- Pages remain disabled. No Pages enablement, deployment, package publication, merge, release, branch deletion, or `master` change was performed.


## Continuation update — nested draft clearing and latest verification (2026-12-09)

- Added `ClearFieldValue(ulong, IReadOnlyList<string>)` alongside the existing top-level overload. Nested clears use exact path segments, reject absent paths without mutation, prune empty parent objects, and advance the revision only when a value is actually removed.
- Added regression coverage for nested clear, absent-path no-op behavior, revision preservation, and restoration of the unmodified baseline.
- Implementation commit: `fb06f6b32e1bcbb449e29dd3ebc5e46628ad1301`; test commit: `ff8bee612f1cf942b4d7b0507a82517e25f8f44b`. Exact-head run [48245945544](https://github.com/TrentBest/TheForge/actions/runs/48245945544), run 309, passed Restore, Build, and Test.
- Updated `docs/forge-owned-configuration-boundary.md` to describe nested clearing and empty-parent pruning. Documentation commit: `477a7e52fb054da96569bdf56d687757e8dd95e7`. Exact-head run [48245993790](https://github.com/TrentBest/TheForge/actions/runs/48245993790), run 310, passed Restore, Build, and Test.
- Latest branch comparison against `development`: 182 commits ahead / 5 behind, status `diverged`. PR #9 remains open and non-mergeable; do not reconcile or merge without owner approval.
- The README/architecture truth corrections and StoryBuilder/TheForge coordination comments are recorded above and in TheForge #17 / StoryBuilder #21. The public-readiness blockers remain: no production MicroBundle codec with owner-defined payload contract and consumer acceptance, no durable project/draft persistence, no full diegetic experience, and no Pages enablement. No publication, merge, or deployment was performed.


## Continuation update — public visibility and branch inventory audit (2026-12-09)

- GitHub now reports `TrentBest/TheForge` as **public**. This is a visibility observation only; no deployment, Pages enablement, merge, package publication, or release was performed. Pages configuration has not been verified in this checkpoint.
- Rechecked the live branch inventory: eight branches total, including six noncanonical branches. Added [Branch Reconciliation](BRANCH_RECONCILIATION.md) with exact ahead/behind comparisons against `development`.
- `forge/native-experience-authoring` now compares 185 commits ahead / 5 behind `development` and remains diverged. PR #9 remains open and unmerged. PR #14 remains a separate draft design/documentation proposal.
- Two branches (`InitialExperienceBuildoutDefinition`, `feature/about-workshop-people-education`) are behind-only with zero branch-only commits, but are **not** marked ready for owner deletion until CI and workflow/consumer-reference checks are complete.
- `UnityServices` and `blazor-assimilation` each contain unique legacy commits; preserve them pending file-level review. `master` remains the immutable published baseline and is not to be modified.
- Corrected README wording so diegetic authoring is stated as the intended product experience rather than a feature already implemented. The build badge now targets the active authoring branch. Fixed malformed footer markup in the documentation index.
- Documentation commits: README `9198db26a02e8fc5e062a043ce4d94fa93a2bf7a`; index `fe8c5410b6946f12615389f74f2839976d8358ee`; branch audit `1ad517bb7ba22be634c71048d846cba7f837d936`.
- Exact-head CI for `fe8c5410b6946f12615389f74f2839976d8358ee` was still running as workflow run [48248894727](https://github.com/TrentBest/TheForge/actions/runs/48248894727) when first checked. Verify the final latest head after the subsequent audit/index/brief commits before reporting it green.
- Next: complete behind-only branch CI/reference checks, review unique legacy branch commits, and continue the real MicroBundle owner-contract investigation. The production codec, durable authoring persistence, and complete diegetic authoring loop remain public-readiness blockers.


### Reconciliation snapshot correction — after audit documentation commits (2026-12-09)

- The prior entry's 185-ahead / 5-behind comparison was taken before the branch-audit document, continuation update, and index link were committed. The current `forge/native-experience-authoring` head is now 188 ahead / 5 behind `development`, still diverged; PR #9 remains open and unmerged.
- Behind-only branch CI checks returned no push workflow runs for the observed branch-tip SHAs. This is not a passing CI result; those branches remain deletion candidates only, not READY FOR OWNER DELETION.
- Latest exact-head CI for `8d82b2a1a505ee15e5f3c530820f9fff2b151784` was in progress as run [48249200876](https://github.com/TrentBest/TheForge/actions/runs/48249200876). Verify completion on the final head before reporting green.


## Continuation update — tooling vertical-slice documentation reconciled (2026-12-09)

Reviewed the actual Forge draft implementation and the current Experiences candidates before updating the tooling-provider vertical-slice note.

- Updated `docs/tooling-provider-first-vertical-slice.md` to remove the stale statement that typed-value validation was not connected to revisioned draft edits.
- The note now accurately records the implemented read-only schema inspector, immutable typed values, schema validation, revisioned in-memory draft, nested path-segment set/clear behavior, empty-parent pruning, and the portable flat Experience artifact serializer.
- It explicitly distinguishes typed editor values from opaque runtime configuration bytes: the artifact serializer does not persist the typed editor-value dictionary, and durable draft/project persistence remains future work.
- It records that the codec is exact-ID/version, owns payload encoding/merge semantics, and currently has only a test fixture—not a production codec/consumer acceptance test.
- Re-inspected the current Experiences implementations: ForgeMicroBundle builds its GUI portal in Load; ElementMicroBundle exposes an Element definition. Neither currently declares configurable schema fields or consumes a configuration payload, so neither is an honest production codec pilot.
- No provider API, spatial host, permission model, or public tooling lifecycle is claimed as implemented.

Documentation commit: `8ede8ced3fce669bcb3c10ea60c4718ea594fafe`.
Exact-head push workflow run #318 was queued when this brief was updated: https://github.com/TrentBest/TheForge/actions/runs/48254019952. Recheck its conclusion before treating this documentation change as verified.
Branch comparison immediately before this documentation commit: `forge/native-experience-authoring` was 189 ahead / 5 behind `development`; the latest documentation commit adds one further branch-only commit. No merge, rebase, retarget, branch deletion, release, publication, or Pages deployment was performed.



## Continuation update — upstream parameter identity discovery and consumer audit (2026-12-10)

A deeper audit of the current MicroBundleDomain and Experiences development sources refined the production configuration blocker.

- Forge still references the published `TheSingularityWorkshop.MicroBundleDomain` package `1.0.1`.
- Upstream MicroBundleDomain `development` now defines optional author-assigned `MicroBundleField.ParameterId`, `MicroBundleDefinition.HasStableParameterIds`, and `MicroBundleFieldBuilder.WithId(...)`. The implementation validates globally unique IDs across nested fields and explicitly forbids deriving identity from display names or paths.
- The upstream project file still declares package version `1.0.1`; the public NuGet listing reports `1.0.1` as latest, last updated 2026-10-03. Do not assume the newer development-source API is present in the published binary or consume it silently under the same version. A distinct versioned package or explicit source-pinned dependency is required before Forge integrates those members.
- This is a schema-identity improvement only. `IMicroBundleLoadContext.TryGetConfiguration` supplies opaque bytes; `IMicroBundleResolvedConfiguration` requires deterministic, reloadable effective configuration bytes. Neither defines a universal wire format.
- Expanded the Experiences audit to include Forge, Element, CastleSiege, Drone Construction, Moniker, and MonikerWave MicroBundles. None of the inspected implementations reads configuration through `TryGetConfiguration`; Moniker and MonikerWave export empty resolved-configuration payloads. No honest production codec pilot has been identified.
- Added [MicroBundle Configuration Contract Audit](microbundle-configuration-contract-audit.md) with source links, consumer findings, and the required next vertical slice.
- Reconciled [Forge-Owned Configuration Boundary](forge-owned-configuration-boundary.md) and [Tooling Provider: First Vertical Slice](tooling-provider-first-vertical-slice.md) so they distinguish the pinned package from upstream development source and do not overstate payload support. Added the audit to [DOCUMENTATION_INDEX.md](../DOCUMENTATION_INDEX.md).
- Documentation commits: audit `238cff0d7469cf86729eb86ce89a9a842b69afc8`; configuration boundary `4dbd7a8d00e20c392b1a7d658d5e6c5615c1863d`; vertical-slice note `3e9078a94e90b7e2f427c9a38153c2629aa27d87`; index `3001c5eb8fc70db83405f298035dd81714f475f5`.
- GitHub's PR repository metadata now reports `has_pages: true`, superseding earlier continuation notes that Pages were disabled. This does not prove that the intended artifact is deployed or that the public site is correct; no deployment was initiated. The current TheForge workflow in the working branch is build/test only.
- StoryBuilder's latest coordination still leaves destination identity/placement for owner confirmation. Do not invent a canonical destination ID or scene references.
- PR #9 remains open, unmerged, and non-mergeable; the working branch remains diverged from `development`. Re-check the exact comparison and Actions result after this continuation update.
- No package publication, merge, rebase, retarget, branch deletion, release, Pages deployment, or `master` change was performed.


### Follow-up — composition caveat and exact-head verification (2026-12-10)

- Updated `docs/experience-composition-design.md` so its parameter-ID caveat reflects the newer upstream development API while preserving the published-package/version boundary. Commit: `b51b0f388cbf1131150d13eda296694fe5379c3c`.
- Updated the active P1 queue above: the next step is to adopt the upstream explicit `ParameterId` contract through a distinct versioned package or explicit source pin, then define durable ID-based overrides and migration semantics. Commit: `73b0c897cd3f490e9b9b084e1d27e54d2c501cf0`.
- Posted the expanded source/package/consumer findings to [TheForge issue #13](https://github.com/TrentBest/TheForge/issues/13), comment [7571759547](https://github.com/TrentBest/TheForge/issues/13#issuecomment-7571759547).
- Comparison after these changes: `forge/native-experience-authoring` is 198 commits ahead / 5 behind `development`, status `diverged`. PR #9 remains open and non-mergeable.
- Exact-head Forge Actions run #326 is currently in progress on `73b0c897cd3f490e9b9b084e1d27e54d2c501cf0`: https://github.com/TrentBest/TheForge/actions/runs/48448994160. Verify before reporting the docs checkpoint green.


## Continuation update — strict artifact parsing hardening (2026-12-10)

- Reviewed `ForgeExperienceArtifactSerializer` and its current tests. The version-1 envelope already rejects unknown properties and unsupported versions, but System.Text.Json's default handling does not reject duplicate known properties.
- Added a pre-deserialization UTF-8 token pass that rejects duplicate property names within each JSON object, including nested objects, before the artifact is interpreted. This prevents ambiguous duplicate-key input from being silently accepted.
- Added a regression test that duplicates the root `schemaVersion` property and expects `JsonException`.
- Implementation commit: `80914e67f4299d4c2cff4f512551b4e29a694bbd`; initial test commit: `78004565f90fedede210d928788779c86e0585ef`; corrected test fixture commit: `3c7689e60c8ea94cd4d1d84e44f0cadfefb672cc`.
- The documentation-only predecessor `73b0c897cd3f490e9b9b084e1d27e54d2c501cf0` passed exact-head Actions run #326 (Restore, Build, Test): https://github.com/TrentBest/TheForge/actions/runs/48448994160. No Actions run has yet appeared for the duplicate-property implementation/test commits; verify the exact latest head before calling this code change green.
- The workflow is configured for pushes to `forge/**` and runs Restore, Build, and Test only; it contains no publication or Pages deployment job.
- No package publication, merge, rebase, retarget, branch deletion, release, Pages deployment, or `master` change was performed.


### Follow-up — exact-head CI and StoryBuilder handoff (2026-12-10)

- Exact-head Forge Actions run #331 passed Restore, Build, and Test on continuation commit `8666f5918546691df0254e7cd36aef6649e316db`: https://github.com/TrentBest/TheForge/actions/runs/48449202070.
- The duplicate-property parser/test commit also passed run #330: https://github.com/TrentBest/TheForge/actions/runs/48449160905.
- StoryBuilder issue #21 received comment [7571793643](https://github.com/TrentBest/StoryBuilder/issues/21#issuecomment-7571793643) with the upstream parameter-ID distinction, expanded consumer audit, and Pages metadata correction. TheForge issue #17 received comment [7571800584](https://github.com/TrentBest/TheForge/issues/17#issuecomment-7571800584) with implementation/CI evidence and the same handoff boundaries.
- GitHub repository metadata currently reports `has_pages: true`; this supersedes earlier "Pages disabled" notes, but no deployment of the intended Workshop artifact has been verified or initiated. The authoring branch's workflow remains build/test only.
- The latest observed comparison before this continuation update was 203 commits ahead / 5 behind `development`, status `diverged`; re-check after this commit. PR #9 remains open and non-mergeable.
- No merge, rebase, retarget, release, package publication, branch deletion, Pages deployment, or `master` change was performed.


### Follow-up — nested duplicate-property regression (2026-12-10)

- Added a second regression test proving duplicate property rejection also applies inside nested MicroBundle artifact objects, not only the root document.
- Test commit: `ebbdff73edcf60bea2ace31dc9ea7368650c16db`.
- Exact-head Forge Actions run #333 passed Restore, Build, and Test: https://github.com/TrentBest/TheForge/actions/runs/48449441925.
- The parser now has regression coverage for duplicate root properties and duplicate nested MicroBundle properties. The version-1 artifact remains a flat Experience envelope; this hardening does not add typed-value persistence or a production configuration codec.


### Follow-up — pin cross-repository audit evidence (2026-12-10)

- Pinned the MicroBundle configuration audit to exact source revisions rather than moving branch URLs:
  - MicroBundleDomain: `45a355251591ad2c679cbaa019e3ad5e322f7409`
  - Experiences: `6b78ff7f5f40f304b01a2ab9f0789f4d9450a595`
  - Forge dependency declaration: `c357c9ead93a91ca7a3599e0b14168ec13f0f28f`
- The audit now links each inspected Experiences candidate to its exact source file at the pinned revision.
- Documentation commit: `865925834c0f4fd3b777f341a85cc6789baee504`.
- Exact-head CI run #334 passed Restore, Build, and Test on the preceding continuation commit `b166917f55cce90279dbb5a86f8d5c875c2f67f3`: https://github.com/TrentBest/TheForge/actions/runs/48449564700. The pinned-source documentation update is awaiting its own exact-head run.


### Follow-up — exact Int64 schema-bound validation (2026-12-10)

- A code review found that integer field validation converted long values to double before comparing them with MicroBundle numeric bounds. Distinct Int64 values above 2^53 can round to the same double and cause an out-of-range edit to be accepted.
- Replaced that lossy comparison with an exact integer-to-double-bound comparison using the integral portion of the IEEE-754 bound and explicit fractional handling. NaN or reversed numeric bounds are now rejected as invalid schema defensively; the MicroBundleDomain constructor already rejects reversed bounds and requires numeric bounds as a pair.
- Added regression coverage for both sides of the 2^53 precision boundary, positive/negative fractional bounds, and NaN schema bounds.
- Implementation commit: 155535a7bc9242e9e4ddb1bab2392b4e9c6e626c.
- Initial test fixtures did not honor MicroBundleDomain's requirement that numeric bounds be supplied as a pair; CI run #339 correctly failed those tests after a successful build. The fixtures were corrected without weakening the implementation.
- Exact-head CI run #340 passed on bd74c1f095bdad84a618c7c2a073748f83a19077: Restore, Build (0 warnings/errors), and all 43 tests passed. Evidence: https://github.com/TrentBest/TheForge/actions/runs/48459218288.
- Documentation now records the numeric validation guarantee in docs/tooling-provider-first-vertical-slice.md.
- Current branch comparison after the code/test/doc commits: forge/native-experience-authoring is 212 commits ahead / 5 behind development, status diverged. PR #9 remains open, unmerged, and non-mergeable. PR #14 remains a separate draft design proposal.
- The Forge workflow still validates Restore/Build/Test only. GitHub repository metadata reports Pages enabled, but no Forge Workshop Pages artifact/deployment has been verified or initiated; StoryBuilder still owns canonical destination identity and placement.
- No merge, rebase, retarget, release, package publication, branch deletion, Pages deployment, or master change was performed.


### Follow-up — Forge Workshop review artifact (2026-12-10)

- Added a four-station static browser candidate at site/index.html: Capability Inspection, Authoring Bench, Artifact Vault, and Assembly Observatory. The schema is an explicit fixture; the Authoring Bench is a browser teaching model; the envelope download is example JSON rather than .NET serializer output; and the FSM_COS → FSM_Execution view is architecture, not live execution. The spatial foundry shell is illustrative.
- Added docs/PAGES_EXPERIENCE.md, indexed it, and linked the candidate from README. StoryBuilder issue #21 received the technical correction and the first Pages artifact handoff; latest candidate provenance was posted in the same thread.
- Added scripts/validate_pages.py and .github/workflows/forge-pages-artifact.yml. The workflow validates HTML identity/accessibility/truth labels/local references and uploads a short-lived review artifact only; it has no Pages deployment permission or deploy step.
- The first artifact run #1 passed at source 716e01beec002a14ba1fd551352f926c3b4e3b19. The page's station evidence links were then pinned to implementation/documentation snapshot e325074f0077e331d9feae1cb06df457bbc6d2fe.
- Link-pinned Pages artifact run #2 passed at page commit 3d231b89f78adb3fd61fd4cf4622382f49861372: https://github.com/TrentBest/TheForge/actions/runs/48460788227. Artifact forge-workshop-pages-candidate: 6,764 bytes; SHA-256 f10cc97b65a59a56f556ce543c096da61041b9d36250b5cf41e2ec096420ab3f. No deployment occurred.
- Forge .NET run #351 passed Restore, Build, and Test at page-link commit 3d231b89f78adb3fd61fd4cf4622382f49861372: https://github.com/TrentBest/TheForge/actions/runs/48460788281. The prior continuation-brief update also passed run #341 at 42096404d02a1aaec808bf1925fec0f599d87d29: https://github.com/TrentBest/TheForge/actions/runs/48459466951.
- The Pages candidate's source links point to the pinned source snapshot; StoryBuilder still owns destination identity, scene canon, visitor route, and placement. No destination ID has been invented or assigned.
- No merge, rebase, retarget, release, package publication, branch deletion, Pages deployment, or master change was performed.


### Final exact-head check — Pages provenance and continuation record (2026-12-10)

- The updated Pages experience brief passed the artifact-only workflow again: [Forge Workshop Pages Artifact run #3](https://github.com/TrentBest/TheForge/actions/runs/48460889272), exact source commit c6891448fbc9fb421f88cb9f58dcb3b1da49261e. The same 6,764-byte site artifact was validated and uploaded; no deploy occurred.
- The continuation record including the Pages provenance passed [Forge .NET run #353](https://github.com/TrentBest/TheForge/actions/runs/48460940896): Restore, Build, and Test all succeeded.
- Latest observed branch comparison before this record: 225 commits ahead / 5 behind development, status diverged. PR #9 remains open, unmerged, and non-mergeable. PR #14 remains a separate draft.
- The static candidate is now build-validated and source-linked, but not a public deployment. StoryBuilder has the artifact handoff and retains canonical destination authority. The production codec and broader Forge-time preparation acceptance criteria remain unfulfilled.
- No merge, rebase, retarget, release, package publication, branch deletion, Pages deployment, or master change was performed.


### Follow-up — .NET 10 alignment and exact-head verification (2026-12-12)

- The provider-neutral Forge library and its test project now target `net10.0`; the Forge build/test workflow installs the .NET 10 SDK (`10.0.x`). This follows the Workshop's current .NET 10 direction and removes the previous .NET 8 mismatch between the active engineering standard and this repo's CI.
- Project updates: [library project](../src/TheSingularityWorkshop.Forge/TheSingularityWorkshop.Forge.csproj), [test project](../tests/TheSingularityWorkshop.Forge.Tests/TheSingularityWorkshop.Forge.Tests.csproj), and [Forge workflow](../.github/workflows/forge.yml).
- The previous .NET 8 exact-head checks remain historical evidence only. The .NET 10 change requires a fresh restore/build/test run at the new exact commit before it is called validated.
- Before these changes, the latest verified source/test commit was `2aac5f852cf2390e0bc8fba6fbf1e9a6af1e312d`; Pages artifact run [#6](https://github.com/TrentBest/TheForge/actions/runs/48947063409) validated the review-only static candidate (6,762 bytes; SHA-256 `54a9909d1f446f77dab5830bcec851d195e77ed369e2de897ba50da4318fac15`). The prior exact-head Forge build/test run [#357](https://github.com/TrentBest/TheForge/actions/runs/48947063426) passed under .NET 8; it does not validate this target-framework migration.
- PR [#9](https://github.com/TrentBest/TheForge/pull/9) remains open and non-mergeable against `development`; its latest observed head before the .NET 10 changes was `2aac5f852cf2390e0bc8fba6fbf1e9a6af1e312d`. No rebase, retarget, merge, release, package publication, branch deletion, or Pages deployment was performed.


### Follow-up — dependency contract re-check (2026-12-12)

- Rechecked MicroBundleDomain `development`: its current source project targets `.NET 10`; the schema still exposes explicit author-assigned `ParameterId`, `HasStableParameterIds`, and global nested-ID uniqueness. The current source snapshot is pinned at [`18029ff`](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/commit/18029ff6ed4123ad0641b32e9a394b60f451bdc5).
- Rechecked the published package separately: NuGet still lists MicroBundleDomain `1.0.1` as the latest package and identifies the published binary as targeting .NET 8. The development source API must not be assumed to exist in that binary. Forge continues to pin the released package and does not consume `ParameterId` yet.
- A current Experiences repository code search for `TryGetConfiguration` returned no matches. This does not establish that no consumer exists anywhere in the ecosystem, but it provides no new production consumer acceptance target. No codec/wire format is invented.
- Updated [MicroBundle Configuration Contract Audit](microbundle-configuration-contract-audit.md) and [Forge-Owned Configuration Boundary](forge-owned-configuration-boundary.md) with the refreshed distinction.
- Latest observed PR #9 head: [`24ef570`](https://github.com/TrentBest/TheForge/commit/24ef570225c54592a4ba558f8edd6951fd9faa96). It remains open and non-mergeable against `development`. No exact-head .NET 10 workflow run or commit status is visible yet; local container has no .NET SDK, so the migration remains unverified. Do not treat prior .NET 8 run #357 as validation of this head.
- No merge, rebase, retarget, release, package publication, branch deletion, Pages deployment, FSM_COS edit, or `master` change was performed.


### Follow-up — .NET 10 and Pages candidate validation (2026-12-12)

- Exact-head Forge run [#363](https://github.com/TrentBest/TheForge/actions/runs/49016095230) passed SDK setup, Restore, Build, and Test at `4ad4e53583bbaa8c74ec6b8c5e336bdbae8781c1`, which includes the .NET 10 project and workflow changes. This closes the initial .NET 10 validation gate; it is not being inferred from the earlier .NET 8 run #357.
- Pages artifact run [#7](https://github.com/TrentBest/TheForge/actions/runs/49016095224) passed at the same source commit. Artifact `forge-workshop-pages-candidate`: 6,762 bytes; SHA-256 `58ff8f2940a0376d5ef78e6e66b0d036003232a0d8258422adad186f69bc0417`. This is a review artifact only, not a public deployment.
- The Pages brief was updated to record those exact results. Current PR head has since advanced through documentation-only dependency-audit updates; exact-head Forge run [#366](https://github.com/TrentBest/TheForge/actions/runs/49016214676) is in progress and must be checked before calling the newest documentation head green.
- StoryBuilder issue #21 received the .NET 10/dependency gate update and remains the owner of canonical destination identity, scene/beat, route, pacing, and map placement. No canon was self-assigned.


### Final validation refresh — 2026-12-12

- [Forge run #367](https://github.com/TrentBest/TheForge/actions/runs/49016258132) passed Restore, Build, and Test at `6f97f5997a20fa834914e90f497ba7138c62bfa4`.
- [Pages artifact run #9](https://github.com/TrentBest/TheForge/actions/runs/49016303297) passed the static validation/package job at current review candidate commit `2b0abd4b659befa6dfdc1f1e9b8a685706725f8e`. Artifact `forge-workshop-pages-candidate`: 6,762 bytes; SHA-256 `0489884e0358c5e043e33b4bfe687ed89c0370a6f7f660f4b0aee13c7cbb7176`. It is not deployed.
- Exact-head Forge run [#369](https://github.com/TrentBest/TheForge/actions/runs/49016303289) is still in progress on `2b0abd4b659befa6dfdc1f1e9b8a685706725f8e`; Restore was in progress at last check. Run #366 already passed at the preceding docs head and run #363 already passed the .NET 10 migration itself.
- The source branch remains PR #9, open and non-mergeable against `development`. No rebase, retarget, merge, package publication, branch deletion, Pages deployment, or `master` change was performed.

### Exact-head validation refresh — 2026-12-12

- The previously pending exact-head .NET 10 run [#370](https://github.com/TrentBest/TheForge/actions/runs/49016349155) completed successfully on `f3b90c82914cb4d2d869324c4108714481abec7c`: SDK setup, Restore, Build, and Test all passed.
- This supersedes the earlier in-progress note for run #370. The Pages artifact run #9 remains valid for its own source commit `2b0abd4b659befa6dfdc1f1e9b8a685706725f8e`; it is not an exact-head Pages package for `f3b90c8` and is not a public deployment.
- PR [#9](https://github.com/TrentBest/TheForge/pull/9) remains open, unmerged, and non-mergeable against `development`. Its description has been aligned to the .NET 10 implementation and current limitations.
- No merge, rebase, retarget, release, package publication, branch deletion, Pages deployment, FSM_COS edit, or `master` change was performed.


### Follow-up — typed field-value document primitive (2026-12-13)

- Added `ForgeFieldValueSerializer`, a strict, standalone, version-1 JSON representation for immutable Forge editor values (String, Int64 Integer, finite Float, Boolean, nested Object). It is intentionally separate from `ForgeExperienceArtifactSerializer` v1 and from any MicroBundle runtime payload contract.
- The parser rejects duplicate properties at every depth, unknown/missing members, unsupported format/schema versions, malformed kind/value combinations, integers outside Int64, and non-finite floats. Serialization preserves nested object insertion order.
- Added focused round-trip and rejection tests, including Int64 extremes, nested and empty objects, deterministic output, malformed shapes, duplicate properties, and non-finite floats.
- Implementation commit: `ed1499a337214ae0a44542e05d3da2d17d475a99`; test commit: `bee565146032126d69eb5388e73b92e55677dce0`. Exact-head .NET 10 CI for the test commit must be checked before this increment is called green.
- This is a serialization primitive, **not yet durable draft persistence**. It does not capture baseline, Experience identity, revision, bundle association, or provenance. The next increment should define and test a Forge-owned draft envelope without changing portable Experience artifact v1 or pretending display-name paths are stable MicroBundle parameter IDs.
- Latest observed PR #9 state before this increment: open, unmerged, and non-mergeable against `development`; re-check exact head and comparison. No rebase, retarget, merge, publication, Pages deployment, branch deletion, FSM_COS edit, credential change, or `master` change was performed.


### Follow-up — reject lossy UTF-16 serialization (2026-12-13)

- Code review of `ForgeFieldValueSerializer` identified that a .NET string can contain an unpaired UTF-16 surrogate. Encoding such a value as JSON can replace malformed text, violating lossless authoring-value preservation.
- The serializer now validates well-formed UTF-16 before writing string values and rejects malformed text with `JsonException`. Added a regression test for an unpaired high surrogate.
- Implementation commit: `f0ebdcfe9be9ca636d9cef644fd4a2ad50477a99`; corrected/expanded test-suite commit: `181429c8c476009b9808b17ae5f490f5d747c865`.
- The test commit's exact-head .NET 10 workflow is queued as [run #382](https://github.com/TrentBest/TheForge/actions/runs/49210893024); verify before marking this hardening green.
- The Pages Artifact Vault links now pin the serializer source and test file to these exact commits. A fresh artifact-only package is pending after the source-link refresh; it remains non-deploying.


### Follow-up — Forge-owned draft-document v1 (2026-12-13)

- Added `ForgeExperienceDraftSerializer`, a strict versioned document separate from portable Experience artifact v1. It preserves the original baseline artifact, current opaque Experience state, monotonic revision, and typed editor values grouped by MicroBundle ID/field name; each typed value uses its standalone versioned value document.
- Added internal detached snapshot/restore seams on `ForgeExperienceDraft`. Round-trip tests cover modified drafts, clean drafts, reverted drafts with a non-zero revision, opaque configuration bytes, nested typed values, duplicate field entries, unsupported versions, unknown/duplicate members, and references to absent MicroBundles.
- The format is deliberately a serializer, not a storage subsystem. Atomic file writes/locking, provenance/history, stable parameter IDs, schema migration, and schema revalidation on reload remain open. The schema is not embedded; callers must reacquire the exact MicroBundle ID/version schema and revalidate restored typed values before accepting them for further authoring or compilation.
- Implementation commits: snapshot/restore `bdf14bb751bef556baf7b4a8a16b5045bc6bbd91`; serializer `cae3c3d2aaf20d1927f9bcec87afa3f8c324334b`; tests `4825224f880c34dca6957ff009917127c47ef3f5`. Exact-head .NET 10 validation [#392](https://github.com/TrentBest/TheForge/actions/runs/49211412819) is queued; verify before marking the increment green.


### Follow-up — normalize invalid typed-object names (2026-12-13)

- Hardened `ForgeFieldValueSerializer.Deserialize` so blank nested object-field names are reported as `JsonException`, consistent with the strict document parser, rather than leaking the value factory's lower-level `ArgumentException`.
- Added a regression test for a whitespace-only nested object property.
- Implementation commit: `95d27e4fef555afcb2663eb60561ed2747789a46`; test commit: `e0041c221e1910f0cb275d00d4b994c0ac806f24`. Exact-head .NET 10 run [#400](https://github.com/TrentBest/TheForge/actions/runs/49211906820) is queued.
- The Artifact Vault source links are refreshed to these exact commits; the new Pages artifact run will be checked separately and remains non-deploying.


### Follow-up — bind persisted typed values to exact MicroBundle versions (2026-12-13)

- Draft-document v1 now stores `bundleVersion` alongside each MicroBundle ID's typed field values and verifies that the group matches the current Experience's exact ID/version before restoring.
- Added a regression test proving a typed-value group cannot be restored against another version of the same MicroBundle ID.
- Implementation commit: `077c7a28a21e861f99724d02037083fb7972a539`; test commit: `246ac900806a0f51416273b30620f0851339b717`. Exact-head .NET 10 run [#405](https://github.com/TrentBest/TheForge/actions/runs/49212129986) is queued.
- This is bundle-level compatibility validation, not stable per-field identity or schema validation. Field names remain editor-side keys; callers still need to reacquire the exact schema and validate the restored value tree.


## Validation repair checkpoint — 2026-12-15

- Latest observed .NET run [#409](https://github.com/TrentBest/TheForge/actions/runs/49212222548) failed during compilation: `ForgeFieldValueSerializerTests.cs` had an over-escaped JSON string in the blank nested-field-name regression. Corrected in [`d85a2e5`](https://github.com/TrentBest/TheForge/commit/d85a2e5c334c21306c53c7f4f220906a522dca62); rerun exact-head validation before claiming green.
- Latest observed Pages artifact runs [#20](https://github.com/TrentBest/TheForge/actions/runs/49212174054) and [#21](https://github.com/TrentBest/TheForge/actions/runs/49212214382) failed the static truth-marker check because the Artifact Vault did not contain the required explicit phrase `does not persist`. The page now explicitly states that the draft document does not persist files or provide atomic writes, locking, provenance, or schema revalidation. This is a documentation clarification, not an implementation change.
- New .NET and Pages checks are required for the corrected source. No deployment, merge, rebase, retarget, package publication, or master update was performed.
