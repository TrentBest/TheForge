# Forge-Owned Configuration and Manifest Boundary

> **Status:** Partial implementation. The revisioned draft, immutable typed field-value model, schema validator, and version-1 portable Experience JSON envelope are implemented. The published MicroBundleDomain 1.0.1 dependency currently consumed by Forge does not provide the newer stable-parameter-ID API now present in upstream development source; adopting it requires an explicitly versioned dependency. A versioned Forge draft-document serializer is now implemented, but file-system storage, atomic writes, provenance, stable parameter identity, schema revalidation on reload, a production MicroBundle codec, and lossless compilation into a newer runtime contract remain future work.

## Decision

**Forge owns the authored Experience, its configuration documents, and the manifest source from which runtime-facing artifacts are produced.** FSM_COS does not become the editor or the owner of Forge project files.

A creator's edits to an Experience belong in Forge even when the resulting configuration will eventually be consumed by another package. Forge is responsible for maintaining the draft, tracking semantic changes, validating what it can validate, and preparing the artifact that crosses the runtime boundary.

Ownership of the authored data does not mean Forge should invent the meaning of every domain field or the byte representation expected by every MicroBundle. Those meanings and representation rules must be explicit contracts.

## Responsibilities by boundary

| Boundary | Owns | Does not own |
|---|---|---|
| **Forge** | Experience drafts; authored configuration documents; composition; manifest source; edit history/revision; authoring validation; artifact preparation | Hidden assumptions about a MicroBundle's private payload encoding; live runtime execution |
| **MicroBundleDomain** | Neutral MicroBundle identity, descriptors, provider/dependency declarations, and inspectable field descriptions | Forge UI, Forge project files, a universal configuration wire format |
| **Domain-specific configuration codec** | Mapping between typed, schema-backed values and the representation a particular MicroBundle actually consumes; validation that requires domain semantics | The Forge draft lifecycle or overall Experience manifest |
| **FSM_COS** | Its runtime manifest contract, composition, dependency resolution, loading/arbitration and runtime-facing responsibilities | Editing Forge project/configuration files or becoming the canonical authoring workspace |
| **FSM_API** | The state-machine definitions, contexts, lifecycle, processing groups, and runtime modification semantics it actually exposes | Forge's authored project model or FSM_COS's composition policy |
| **Host** | Hosting/execution environment and host-specific effects or resources | Silent mutation of the creator's canonical draft |

## Three things that must not be conflated
## Parameter identity is the next schema decision

The current typed-edit API addresses fields through exact schema-name path segments. Nested paths are represented as a sequence rather than a dotted string, so names containing dots remain unambiguous. Forge's pinned MicroBundleDomain 1.0.1 dependency does not expose stable parameter IDs. Upstream MicroBundleDomain development source has since added optional author-assigned `ParameterId`, `HasStableParameterIds`, and a `WithId` builder; those IDs are unique across nested definitions and are not inferred from display names or paths. The package project still declares version 1.0.1, so Forge must not assume the newer source API is present in the published 1.0.1 binary. See [MicroBundle Configuration Contract Audit](microbundle-configuration-contract-audit.md). Until a distinct package release or explicit source-pinned dependency is adopted, names remain authoring-time addressing, not final durable configuration identity.

The intended configuration shape should be **parameter identity + typed override value**. A human-readable field name is useful for authoring and diagnostics, but should not silently become the durable wire identity. Before implementing a production codec or portable configuration file, settle:

- who assigns and owns a parameter ID;
- whether IDs are stable across MicroBundle versions or version-scoped;
- how nested parameters are addressed without ambiguous display-name paths;
- how removed, renamed, unknown, or incompatible parameter IDs are reported;
- whether the MicroBundle schema owns IDs directly or an optional semantic vocabulary maps names to IDs.

[ProtocolAi](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi) is a promising candidate for an optional name-to-integer identity adapter: it provides application-owned vocabularies and deterministic resolution while leaving domain meaning with the owning application. Do not add it as a mandatory Forge dependency or assume its protocol identity is the final parameter contract until these questions are answered. The Forge core remains provider-neutral.

ForgeConfigurationCodecRegistry currently keys codecs by exact MicroBundle ID/version; that is codec compatibility identity, not a substitute for stable parameter IDs inside a configuration document.



1. **The authored configuration document** is Forge-owned creator intent. It should preserve typed values, structure, identity, and versioning as the authoring contract requires.
2. **The runtime configuration payload** is the representation a particular MicroBundle expects. It may be bytes, but its encoding cannot safely be inferred from the display text of a schema default.
3. **The FSM_COS runtime manifest** is the machine-oriented composition contract Forge compiles toward. It is an output of authoring, not a replacement for the Forge project or its editable configuration documents.

These are related artifacts, not interchangeable files. Compilation may produce a runtime manifest and configuration payloads without transferring ownership of the authored source to FSM_COS.

## Portable Experience artifact v1

`ForgeExperienceArtifactSerializer` writes and reads a strict `thesingularityworkshop.experience` version-1 UTF-8 JSON envelope for a flat `ForgeExperience`: Experience ID, name, ontology, ordered MicroBundle IDs/versions/dependencies/providers, and opaque configuration bytes. It is UI-independent and distinct from `FSM_COS.RuntimeManifest`. Unsupported schema versions and unknown properties are rejected. This first envelope does not serialize the revisioned draft's typed field-value dictionary, nested Experiences, provenance, or stable parameter-ID/value overrides. Typed edits must be encoded through a compatible MicroBundle codec before they can appear in the artifact as runtime configuration bytes.

## Integration finding: published package versus development source

Forge currently references `TheSingularityWorkshop.FSM_COS` version `0.1.0-alpha.3`. Its existing compiler targets that package's `BundleRequest`-based manifest API and passes opaque configuration bytes through that request. **This is a deliberately limited bridge, not a lossless composition compiler:** `ForgeExperience.Compile()` currently emits only each MicroBundle's numeric ID and opaque configuration. It does not carry the authored descriptor version, dependencies, provider declarations, or the Experience's ontology into the resulting runtime manifest. Until Forge migrates to a released contract that can represent the required identity/version and configuration boundary, callers must not treat this output as proof that the complete authored composition has been preserved or resolved.

The FSM_COS `development` source has since clarified a different boundary: `RuntimeManifest` contains versioned `MicroBundleManifestEntry` roots, while configuration is supplied through a separate configuration-source contract. The manifest describes **which roots and versions** to compose; it is not the configuration document or the configuration payload.

These contracts must not be treated as interchangeable. Until Forge deliberately adopts a compatible released FSM_COS version, its build must continue targeting the package it actually references. When that migration is undertaken, Forge should compile its authored manifest source into the new versioned root entries and adapt configuration delivery separately. It must not silently depend on an unpublished development API, nor force Forge-owned editable configuration into the runtime manifest.

The FSM_COS development branch also records a passed correctness gate for duplicate roots and conflicting requested versions. Forge's authoring validation should report conflicting versions before runtime composition where possible; FSM_COS must still enforce its own runtime correctness rules.

## Typed editing without a guessed serializer

MicroBundleDefinition and MicroBundleField provide useful editor-time metadata: field kinds, defaults, numeric bounds, and nested children. Forge's MicroBundleSchemaInspector projects that information into a detached, read-only view. Its DefaultValueDisplay is formatted text for inspection; it is not a typed value store or a serialization contract. Forge now also has an immutable ForgeFieldValue model and ForgeFieldValueValidator for String, Integer, Float, Boolean, and nested Object values. The validator checks kind compatibility, numeric bounds, nested paths, and unknown supplied fields. Missing fields remain omitted; defaults are not silently injected. The draft accepts typed field edits through `TrySetFieldValue`, including nested object paths represented as name segments. It validates the resulting top-level object before acceptance and advances its revision only for a changed, valid value. It requires an exact MicroBundle ID/version schema match. `ToExperience(codecResolver)` now encodes typed edits only through a registered codec matching the exact MicroBundle ID/version; the no-argument path and missing/wrong-version codec paths refuse compilation rather than silently discarding values. The new `IForgeMicroBundleConfigurationCodec` contract requires implementations to define encode/decode behavior and owns the payload format and merge semantics. The registry rejects duplicate registrations for the same ID/version. The test suite currently uses a deliberately test-only fixture codec; there is not yet a production MicroBundle codec.

The next authoring implementation should therefore stay Forge-owned and separate these responsibilities:

1. Keep editable values typed in the draft rather than round-tripping through formatted display strings. **Implemented:** the revisioned draft stores typed values, supports exact nested path-segment edits, validates the rebuilt top-level object before mutation, and exposes detached typed-value snapshots. Durable persistence of those values remains future work.
2. Validate a proposed edit before accepting it. **Implemented:** `TrySetFieldValue` validates before mutation; a rejected edit preserves values and revision, a no-op does not advance revision, and `ClearFieldValue` can remove either a top-level value or an exact nested path; empty parent objects are pruned, restoring the omitted-field baseline without rewinding revision.
3. Let Forge own the document, edit lifecycle, and artifact preparation.
4. Use an explicit codec/adapter when a schema-backed value must become a MicroBundle's runtime payload. The codec must define validation, encoding, decoding (where supported), and compatibility/version behavior.
5. Refuse to claim that a typed edit is ready for runtime use when no compatible codec exists. Opaque payload editing remains available as a separate, honest capability.
6. Keep Forge's manifest compiler pinned to the actual referenced FSM_COS package contract. Treat the newer development manifest/configuration-source contract as a deliberate compatibility migration, not an implicit assumption.

The schema description alone does not supply enough information to invent the codec. In particular, a generic binary package provides byte-stream primitives, not automatic semantics for every schema. Forge must not silently assume JSON, a universal binary layout, or a field order that the consuming MicroBundle never declared.

## Implementation status

- **Implemented, limited:** ForgeExperience owns the editor-side model and emits a minimal manifest against the FSM_COS API version currently referenced by Forge. The output currently omits descriptor versions, dependencies/providers, and ontology; it is not a lossless composition artifact.
- **Implemented:** ForgeExperienceDraft provides revisioned in-memory edits to Experience name, ontology, composition, and opaque configuration payloads.
- **Implemented:** MicroBundleSchemaInspector exposes detached read-only field metadata, including nested fields and bounds.
- **Not implemented:** a durable Forge project/configuration file format and round-trip persistence workflow.
- **Implemented:** immutable typed values, schema validation, and revision-safe draft field edits at top-level and nested object paths. Rejected edits do not change the draft; accepted semantic changes advance the revision.
- **Implemented:** versioned codec contract, exact-ID/version in-memory registry, and draft integration for codec-backed payload generation.
- **Not implemented:** a production codec for a real MicroBundle, durable typed-value persistence, edit provenance, or proof that a real consumer accepts an encoded payload.
- **Not implemented:** migration to the newer FSM_COS development manifest and separate configuration-source contract.
- **Not implemented:** a revision-scoped live preview pipeline or publication workflow.

Do not describe these future capabilities as complete merely because the schema can be inspected or a manifest can be compiled.


## Nested authoring increment — exact path segments

- `ForgeExperienceDraft.TrySetFieldValue` now has an overload that accepts `IReadOnlyList<string>` path segments. This supports nested object fields without using a dotted-string convention that would become ambiguous when a legal field name itself contains a dot.
- The implementation resolves every segment against the supplied exact-ID/version `MicroBundleDefinition`, rejects unknown or ambiguous segments and traversal through non-object fields, rebuilds the immutable object value tree, validates the containing top-level object, and mutates the draft only after validation succeeds.
- Tests cover a nested path containing a dotted field name, accepted nested value retrieval, rejection above the numeric maximum without revision/value mutation, and traversal through a scalar field.
- This does **not** solve stable parameter identity or runtime serialization. It is a safe improvement to editor-time coverage only.

## Real MicroBundle pilot audit

- The Experiences audit now includes `ForgeMicroBundle`, `ElementMicroBundle`, `CastleSiegeMicroBundle`, the Drone Construction MicroBundles, `MonikerMicroBundle`, and `MonikerWaveMotionMicroBundle`.
- The inspected `Load` methods either build a static GUI/domain surface or only validate the supplied context; none reads configuration bytes through `IMicroBundleLoadContext.TryGetConfiguration`. Moniker and MonikerWave export empty resolved-configuration payloads in repository-source mode.
- These are real MicroBundles, but none of the inspected candidates is a production configuration consumer. Select a domain capability whose implementation actually reads configuration, then obtain its owner's schema and payload contract before implementing a codec. Do not retrofit configuration into the Forge portal merely to make it a fixture. See [MicroBundle Configuration Contract Audit](microbundle-configuration-contract-audit.md) for the source-by-source findings.

## Acceptance criteria for the next increment

- [ ] Forge can represent a field edit as a typed value without converting it to display text first.
- [ ] Supported field kinds have explicit type and range validation, including nested object structure.
- [ ] Invalid edits leave the last valid draft and its revision intact.
- [ ] The codec contract is explicit and associated with the intended MicroBundle identity/version.
- [ ] Encode/decode round trips are tested for codecs that support both directions; unsupported or malformed payloads fail visibly.
- [ ] Culture changes do not alter numeric encoding or validation results.
- [ ] A missing or incompatible codec is reported as a limitation, not hidden behind a guessed format.
- [ ] Runtime-manifest compilation remains a separate step from saving the Forge-owned source document.
- [ ] Any migration to the newer FSM_COS manifest contract is explicit and targets a compatible package version.
- [ ] No change requires FSM_COS to own or edit Forge project files.

---

<p align="center"><em>The Singularity Workshop — Tools for the curious, the bold, and the systemically inclined.</em><br><strong>Because state shouldn't be a mess.</strong></p>


## Versioned typed-value document v1

`ForgeFieldValueSerializer` now serializes the immutable editor-side value tree independently of the portable Experience artifact. Its strict `thesingularityworkshop.forge-field-value` version-1 document represents String, Int64 Integer, finite Float, Boolean, and recursively nested Object values. Serialization preserves object insertion order; deserialization rejects unsupported format/version, unknown or missing members, duplicate JSON properties at any depth, malformed kind/payload combinations, non-Int64 integer values, and non-finite floats.

This is a reusable serialization primitive for the next Forge-owned draft-persistence increment. It is **not yet a durable project/draft store**: it does not capture Experience identity, baseline artifact, draft revision, bundle membership, or the association between typed values and MicroBundle identity. It also deliberately does not use display-name paths as stable parameter IDs, does not alter portable Experience artifact v1, and does not encode runtime configuration bytes. Those semantics remain blocked on the explicit parameter-identity contract and future draft-envelope design.

Tests cover all supported kinds, nested/empty objects, Int64 extremes, deterministic round trips, strict version/format handling, duplicate and unknown members, malformed values, and non-finite float rejection.


## Forge draft-document v1

`ForgeExperienceDraftSerializer` now writes a strict version-1 Forge-owned draft document, separate from `ForgeExperienceArtifactSerializer` v1. It preserves the original baseline Experience artifact, current opaque Experience state, monotonic revision, and typed editor values grouped by exact MicroBundle ID/version and field name. Each typed value is carried as its own versioned `ForgeFieldValueSerializer` document. This keeps typed authoring intent separate from opaque runtime configuration bytes.

The draft serializer restores clean, modified, and reverted draft states, including a non-zero revision after a semantic revert. It rejects duplicate JSON properties, duplicate field/bundle entries, unsupported versions, unknown/missing members, malformed Base64, invalid MicroBundle references, empty value groups, and modified content with revision zero.

The document currently uses schema field names as editor-side keys because the published MicroBundleDomain package pinned by Forge does not expose the newer stable `ParameterId` API. Those names are not claimed as durable cross-version identities. The serializer does not embed the MicroBundle schema, so deserialization cannot revalidate values against current schema definitions. Consumers must reacquire the exact ID/version schema and validate before accepting restored values for further authoring or compilation.

This is a **document serializer**, not a storage subsystem. Atomic file writes, locking/concurrency, provenance/history, schema migration, stable parameter-ID adoption, and runtime codec integration remain open. The format does not change portable Experience artifact v1 or define a MicroBundle payload format.


The v1 draft envelope also records the exact MicroBundle version beside each typed-value group and rejects restoration if that version does not match the current Experience artifact. This is a compatibility guard at the bundle level, not stable identity for individual fields. Field names remain temporary editor-side keys until Forge adopts a released stable-parameter-ID contract. The document does not embed schema definitions and therefore does not revalidate restored values.
