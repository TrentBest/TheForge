# The Forge Workshop — Pages Experience Candidate

> **Status:** Review candidate only. The browser artifact is not deployed, and StoryBuilder has not assigned a canonical destination ID or visitor route. The spatial foundry shell is illustrative; the interactive stations are bounded browser teaching instruments backed by exact source/test links.

## Visitor promise

**The Forge is the Workshop's place of making and composition: an Experience that creates Experiences.**

The visitor is invited into an authoring institution rather than a conventional package landing page. Four stations tell one technical story:

1. **Capability Inspection** — inspect identity, version, dependencies, providers, nested fields, defaults, and bounds. The page uses an explicitly labelled fixture, not a live MicroBundle consumer.
2. **Authoring Bench** — exercise an integer-bound validation example, including the precision boundary above 2^53. The browser instrument uses BigInt so its own teaching behavior does not repeat JavaScript Number precision loss. The production .NET implementation and tests remain the authority.
3. **Artifact Vault** — distinguish the portable Experience artifact v1 from the Forge-owned draft document v1. The latter preserves baseline/current Experience artifacts, revision, and typed editor values as separate versioned documents. The browser download remains an illustrative sample, not output from either .NET serializer. The draft serializer is not a storage backend and does not revalidate values against a MicroBundle schema that is not embedded.
4. **Assembly Observatory** — follow the ownership boundary: Forge authors; FSM_COS composes; FSM_Execution executes; the host manifests the result. This is an architecture view, not live runtime execution.

## Truth labels and authority

| Presentation | Status | Authority |
|---|---|---|
| .NET schema inspection, typed values, validation, revisioned draft edits, flat Experience artifact serializer, and versioned draft-document serializer | Implemented; exact-head validation pending for the latest draft-document increment | TheForge source and tests |
| Browser-side integer validation and downloadable example envelope | Illustrative teaching model | This page's source; not a substitute for .NET execution |
| Spatial gantry/foundry appearance | Illustrative presentation | StoryBuilder owns authored scene/canon if adopted |
| Production MicroBundle configuration codec | Not established | Requires a versioned schema identity contract and a real consumer-owned payload contract |
| Runtime assembly/execution | Downstream ownership | FSM_COS and FSM_Execution |
| Destination identity, route, visitor pacing, narrative continuity | Not assigned here | StoryBuilder |

## Evidence links

- [Schema inspection implementation](../src/TheSingularityWorkshop.Forge/MicroBundleSchemaInspector.cs)
- [Schema inspection tests](../tests/TheSingularityWorkshop.Forge.Tests/MicroBundleSchemaInspectorTests.cs)
- [Typed values and validation](../src/TheSingularityWorkshop.Forge/ForgeFieldValue.cs)
- [Typed value tests, including exact Int64 bounds](../tests/TheSingularityWorkshop.Forge.Tests/ForgeFieldValueTests.cs)
- [Revisioned draft implementation](../src/TheSingularityWorkshop.Forge/ForgeExperienceDraft.cs)
- [Portable Experience artifact serializer](../src/TheSingularityWorkshop.Forge/ForgeExperienceArtifactSerializer.cs)
- [Versioned Forge draft-document serializer](../src/TheSingularityWorkshop.Forge/ForgeExperienceDraftSerializer.cs)
- [Draft-document round-trip and rejection tests](../tests/TheSingularityWorkshop.Forge.Tests/ForgeExperienceDraftSerializerTests.cs)
- [Standalone typed-value document serializer](../src/TheSingularityWorkshop.Forge/ForgeFieldValueSerializer.cs)
- [Artifact serializer tests](../tests/TheSingularityWorkshop.Forge.Tests/ForgeExperienceArtifactSerializerTests.cs)
- [MicroBundle configuration contract audit](microbundle-configuration-contract-audit.md)
- [Latest exact-head authoring validation](https://github.com/TrentBest/TheForge/actions/runs/49016349155)

## Host and accessibility notes

- The page is static HTML/CSS/JavaScript with no external runtime dependencies.
- Station navigation is keyboard-operable; the validation result is announced through a live region.
- Reduced-motion preferences disable the decorative orbit animation and smooth scrolling.
- The interactive bench uses BigInt and rejects values outside signed Int64 before applying the fixture's inclusive bounds.
- The download is an example envelope only. It does not invoke the .NET serializers, write a draft to durable storage, or create a runtime-ready package.
- The draft document preserves the saved baseline/current state and revisioned typed-value tree, but atomic file writes, provenance, and schema revalidation on reload remain outside this serializer.

## StoryBuilder handoff

StoryBuilder remains the authority for canonical destination identity, visitor route, scene pacing, continuity, and placement in the shared Workshop. This candidate intentionally assigns no destination ID and invents no scene canon. TheForge owns the technical claims and evidence links.

## Publication gate

This branch may build and validate a review artifact. It must not deploy. A public route requires StoryBuilder's canonical destination decision and the Workshop's authorized CiAi publication path. No package release, merge, or master update is part of this candidate.


## Exact candidate provenance

- Station source/test links are now pinned to the verified PR head `c5bc7b3195f524b43a09a3adf190bd44b472db8b`, and the authoring evidence points to exact-head build/test run #354. The source links no longer stop at the earlier `e325074` snapshot.
- The link-pinned static candidate passed [Forge Workshop Pages Artifact run #2](https://github.com/TrentBest/TheForge/actions/runs/48460788227) at page commit `3d231b89f78adb3fd61fd4cf4622382f49861372`.
- Uploaded artifact: `forge-workshop-pages-candidate`, 6,764 bytes, SHA-256 `f10cc97b65a59a56f556ce543c096da61041b9d36250b5cf41e2ec096420ab3f`.
- The artifact workflow validates and uploads only. It does not deploy to GitHub Pages or call CiAi.


## Evidence refresh — 2026-12-12

- Refreshed every station source/test link in `site/index.html` to the verified PR head `c5bc7b3195f524b43a09a3adf190bd44b472db8b`.
- Updated the authoring validation link to exact-head Forge run [#354](https://github.com/TrentBest/TheForge/actions/runs/48461174297), which passed Restore, Release Build, and Tests.
- The earlier Pages artifact run #3 validates the previous site candidate. The refreshed candidate passed [Pages artifact run #5](https://github.com/TrentBest/TheForge/actions/runs/48947002891) at source commit `ddfe86a037f69d93faaf2c6c65fdb393c87ff6e8`; the uploaded artifact is 6,762 bytes with SHA-256 `c6e22fbce8944584124290dec4052a42110d1ad8b886583cc901b59c51f55962`. The same source commit passed [Forge build/test run #356](https://github.com/TrentBest/TheForge/actions/runs/48947002909): Restore, Build, and Test succeeded. These are validation/artifact results only; no deployment is authorized or configured here.


## Framework alignment checkpoint — 2026-12-12

- The authoring library and test project now target `.NET 10` (`net10.0`), and the Forge build/test workflow installs SDK `10.0.x`. The framework change is recorded in commit [`4a2a4de`](https://github.com/TrentBest/TheForge/commit/4a2a4de2acaaaa0c98da5e7571c3b91b3d89f9cd); architecture wording was aligned in [`fac0257`](https://github.com/TrentBest/TheForge/commit/fac0257c814ce9d93af840c098affec811fa29bd).
- Exact-head .NET 10 Restore/Build/Test validation **passed** in [Forge run #363](https://github.com/TrentBest/TheForge/actions/runs/49016095230) at commit `4ad4e53583bbaa8c74ec6b8c5e336bdbae8781c1`: SDK setup, Restore, Build, and Test all succeeded. This supersedes the prior .NET 8-only run #357 as the framework migration proof.
- The updated static review candidate passed [Pages artifact run #7](https://github.com/TrentBest/TheForge/actions/runs/49016095224) at the same source commit. Uploaded artifact: 6,762 bytes; SHA-256 `58ff8f2940a0376d5ef78e6e66b0d036003232a0d8258422adad186f69bc0417`. It is still artifact-only, not a deployment.
- This remains a review candidate only. No Pages deployment, merge, rebase, retarget, package publication, branch deletion, or `master` change was performed.

- The follow-up Pages brief/evidence refresh passed [Pages artifact run #8](https://github.com/TrentBest/TheForge/actions/runs/49016258111) at documentation commit `6f97f5997a20fa834914e90f497ba7138c62bfa4`. The artifact remains 6,762 bytes; SHA-256 `474928bd7b2a27e44f8f73257f2ab11d925e8e7989d3e7a81ddb36a02a99fa97`. The static candidate is unchanged in behavior; this run verifies the refreshed evidence brief and packages the review candidate again.
- Exact-head Forge run [#366](https://github.com/TrentBest/TheForge/actions/runs/49016214676) passed Restore, Build, and Test at `36fd30810944a7581a0c6df023bb81862cdff82c`, including the refreshed MicroBundle contract audit and continuation record. Run #367 is separately validating the subsequent Pages-brief documentation update.


## Current candidate refresh — 2026-12-12

- Refreshed the four station source/test links in `site/index.html` to the current PR head `6d52566039ab159f9e84ca834ae163b217fb6acf`. This is a documentation-only head after the exact-head source/test validation below; implementation files are unchanged from that validated source snapshot.
- Exact-head .NET 10 authoring validation [Forge run #370](https://github.com/TrentBest/TheForge/actions/runs/49016349155) passed Restore, Build, and Test at `f3b90c82914cb4d2d869324c4108714481abec7c`.
- The refreshed static candidate is being revalidated by the artifact-only Pages workflow after this source-link update. Its result and artifact digest will be recorded only after the workflow completes.
- StoryBuilder issue [#21](https://github.com/TrentBest/StoryBuilder/issues/21) received the exact-head validation and destination/route ownership update. The canonical Forge Workshop destination ID, visitor route, scenes/beats, pacing, and map placement remain StoryBuilder decisions.
- No public deployment, merge, release, package publication, or master update is authorized or performed.


## Typed editor-value serialization evidence — 2026-12-13

- The Artifact Vault now distinguishes the portable Experience artifact v1 from the standalone typed editor-value document v1. It explicitly says that the typed-value document is not a durable draft envelope and that portable Experience artifact v1 still does not persist draft baseline, revision, or typed-value association.
- The station's source/test links are pinned to code/test commit [`bee5651`](https://github.com/TrentBest/TheForge/commit/bee565146032126d69eb5388e73b92e55677dce0), which adds `ForgeFieldValueSerializer` and its regression suite.
- Exact-head .NET 10 validation passed on that code/test commit in [Forge run #375](https://github.com/TrentBest/TheForge/actions/runs/49210428680). The subsequent documentation head [`f711083`](https://github.com/TrentBest/TheForge/commit/f711083689fc433cd8496ab03f8198d0e9f86352) also passed Restore/Build/Test in [Forge run #377](https://github.com/TrentBest/TheForge/actions/runs/49210497253).
- The updated site is being packaged through the artifact-only Pages workflow. The new artifact digest will be recorded after completion. No deployment is performed by that workflow.


### Follow-up — strict Unicode round-trip guard and source-link pin (2026-12-13)

- A final serializer review identified a potential lossy edge case: .NET strings can contain unpaired UTF-16 surrogates, which JSON encoding may replace rather than preserve. The serializer now rejects ill-formed UTF-16 explicitly instead of silently changing author data.
- The regression test suite covers that rejection. Implementation is pinned at [`f0ebdcf`](https://github.com/TrentBest/TheForge/commit/f0ebdcfe9be9ca636d9cef644fd4a2ad50477a99); tests are pinned at [`181429c`](https://github.com/TrentBest/TheForge/commit/181429c8c476009b9808b17ae5f490f5d747c865).
- The Artifact Vault source/test links have been updated to those exact commits. Exact-head .NET 10 validation for test commit `181429c` is queued as [Forge run #382](https://github.com/TrentBest/TheForge/actions/runs/49210893024); do not claim this additional hardening green until it completes.
- The preceding typed-value serializer test checkpoint passed [Forge run #375](https://github.com/TrentBest/TheForge/actions/runs/49210428680), and documentation head `f711083` passed [run #377](https://github.com/TrentBest/TheForge/actions/runs/49210497253). The latest Pages source-link refresh is being packaged separately; its artifact digest will be recorded after validation completes.


## Forge draft-document v1 — implementation handoff (2026-12-13)

- Added `ForgeExperienceDraftSerializer`, a strict version-1 Forge-owned draft document separate from portable Experience artifact v1. It stores the baseline and current Experience artifacts, monotonic draft revision, and per-MicroBundle typed editor values (each value uses the separately versioned typed-value document).
- Restore preserves whether the draft is modified relative to its original baseline, including a reverted draft whose revision remains non-zero. It rejects duplicate JSON properties, duplicate bundle/field entries, unknown or missing members, non-canonical Base64, unsupported versions, invalid bundle references, empty typed-value groups, and a modified revision-zero document.
- Internal draft snapshot/restore seams preserve opaque configuration bytes independently from typed editor values. No codec is guessed and no typed value is silently merged into runtime configuration.
- **Not included:** file-system storage, atomic replacement/locking, provenance, stable MicroBundle parameter IDs, migration tooling, or schema revalidation during deserialization. A caller must reacquire the exact MicroBundle schema and revalidate restored typed values before treating them as valid edits for a current schema.
- Source commits: draft snapshot seam [`bdf14bb`](https://github.com/TrentBest/TheForge/commit/bdf14bb751bef556baf7b4a8a16b5045bc6bbd91), draft serializer [`cae3c3d`](https://github.com/TrentBest/TheForge/commit/cae3c3d2aaf20d1927f9bcec87afa3f8c324334b), tests [`4825224`](https://github.com/TrentBest/TheForge/commit/4825224f880c34dca6957ff009917127c47ef3f5).
- Exact-head .NET 10 run [#392](https://github.com/TrentBest/TheForge/actions/runs/49211412819) is queued for the test checkpoint; do not mark the draft-document increment green until it completes.


### Final source-link refresh — strict typed-value parsing (2026-12-13)

- Artifact Vault now pins the typed-value serializer to [`95d27e4`](https://github.com/TrentBest/TheForge/commit/95d27e4fef555afcb2663eb60561ed2747789a46) and its regression tests to [`e0041c2`](https://github.com/TrentBest/TheForge/commit/e0041c221e1910f0cb275d00d4b994c0ac806f24). The added parser regression rejects blank nested object-field names as a structured JSON error instead of leaking a lower-level argument exception.
- The draft-document source/test links remain pinned to serializer [`cae3c3d`](https://github.com/TrentBest/TheForge/commit/cae3c3d2aaf20d1927f9bcec87afa3f8c324334b) and tests [`4825224`](https://github.com/TrentBest/TheForge/commit/4825224f880c34dca6957ff009917127c47ef3f5). The subsequent baseline snapshot refactor is [`79ee09c`](https://github.com/TrentBest/TheForge/commit/79ee09c4f37125ec5f27836e9d9cb1793479a21).
- Exact-head .NET 10 run [#400](https://github.com/TrentBest/TheForge/actions/runs/49211906820) is queued for the latest typed-value parser/test commits. The refreshed Pages artifact is queued after the new station links; its digest will be recorded only after it completes.


### Exact MicroBundle version binding in draft documents (2026-12-13)

- Draft-document v1 now records the exact MicroBundle version alongside each bundle's typed editor values. Deserialization verifies that the typed-value group matches the current Experience's exact bundle ID/version before restoring it.
- This closes an ambiguity in which a typed editor-value group could otherwise be associated with a different version of the same bundle ID. It does not replace stable parameter IDs inside the schema and does not validate the value tree against a schema that is not embedded.
- Implementation [`077c7a2`](https://github.com/TrentBest/TheForge/commit/077c7a28a21e861f99724d02037083fb7972a539); regression test [`246ac90`](https://github.com/TrentBest/TheForge/commit/246ac900806a0f51416273b30620f0851339b717). Exact-head .NET 10 run [#405](https://github.com/TrentBest/TheForge/actions/runs/49212129986) is queued.
- Artifact Vault links are refreshed to these exact serializer/test commits. The refreshed artifact digest will be recorded after its artifact-only workflow completes.


## Validation repair checkpoint — 2026-12-15

- The first exact-head .NET validation of the strict typed-value parser regression exposed malformed C# escaping in the blank nested-field-name test literal. Corrected the test to use a valid JSON document encoded as a C# string; the test still exercises a whitespace-only object-field key and expects a structured `JsonException`. Test correction: [`d85a2e5`](https://github.com/TrentBest/TheForge/commit/d85a2e5c334c21306c53c7f4f220906a522dca62).
- The Pages validator correctly rejected the candidate because the Artifact Vault described storage limitations without containing the validator's explicit truth marker. The page now states: “The draft document does not persist files or provide atomic writes, locking, provenance, or schema revalidation.” This is a clarification of the existing implementation boundary, not a claim that storage exists.
- The corrected test and page are committed on `forge/native-experience-authoring`. New exact-head .NET and Pages artifact validations must complete before either result is marked green. The Pages workflow remains artifact-only and does not deploy.
- No merge, rebase, retarget, deployment, package publication, or master update was performed.
