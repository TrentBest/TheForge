# Forge Tooling Provider: First Vertical Slice

> **Status:** The provider API and spatial host remain design work. The provider-neutral authoring core has advanced beyond the original read-only prototype: schema inspection, immutable typed values, schema validation, revisioned in-memory draft edits (including nested set/clear), a versioned portable flat Experience artifact serializer, and an exact-ID/version codec seam are implemented and tested. Codec acceptance currently uses a test-only fixture; no production MicroBundle codec or real consumer integration has been established.

## Purpose

Prove that Forge can host optional MicroBundle authoring tools without hard-coding domain-specific UI and without introducing renderer dependencies into MicroBundleDomain. Start in a conventional, non-spatial host. A spatial Forge can later present the same contributions inside its tethered authoring space.

This note separates the implemented authoring foundation from the still-proposed provider and presentation architecture. The existence of an authoring model does not imply that providers can already be discovered, hosted, permissioned, or rendered.

## Participants

1. **Schema-only capability:** provides a MicroBundle description/schema but no bespoke authoring tool. The implemented generic inspection adapter projects supported fields into a detached, read-only snapshot.
2. **Tool-enabled capability:** may eventually provide a schema and an optional domain-specific authoring contribution. No public provider contract or discovery lifecycle is implemented.
3. **Tool host:** would discover contributions, check compatibility and permissions, manage lifecycle, and route edits through a narrow authoring boundary. This host is proposed, not implemented.
4. **Authoring model:** implemented as a revisioned in-memory draft with typed field values. It validates edits against the supplied schema, supports exact nested path-segment set/clear operations, and preserves prior state when an edit is rejected. This model is not durable project persistence and does not establish a production MicroBundle payload format.
5. **Session state:** selection, tethering, spatial placement, and presentation preferences should remain separate from the portable Experience. This separation is a design requirement; a spatial session model is not implemented.

The existing MicroBundleDomain description contract can inform generic inspection. It is not, by itself, a spatial representation or interaction contract. The exact provider API remains undecided until these participants can be tested against real package types.

## Acceptance checks and current evidence

| Scenario | Current state | Evidence / remaining gap |
|---|---|---|
| Capability has no bespoke tool | **Partial** | Read-only schema inspection exists. A complete interactive generic inspector is not implemented. |
| Capability has a bespoke tool | **Proposed** | No provider discovery or hosting API exists. |
| Provider is incompatible or unavailable | **Proposed** | Compatibility and provider-failure lifecycle remain undefined. |
| Requested permission is denied | **Proposed** | No provider permission model exists. |
| Provider proposes an invalid edit | **Core behavior implemented** | Schema-invalid typed edits are rejected without changing the draft or revision. Provider-origin attribution is not implemented. |
| Creator selects, moves, or closes a tool | **Proposed** | No spatial tool/session implementation exists. |
| Creator accepts a configuration edit | **Core behavior implemented** | Revisioned in-memory draft accepts validated typed values, including nested edits. Durable persistence and production payload encoding remain open. |
| Spatial presentation is unavailable | **Design requirement** | A non-spatial authoring core exists; there is no spatial presentation to fall back from yet. |

These checks do not prove spatial tethering, cross-host portability, sandboxing, provider permissions, or publication security. Those need separate evidence.

## Implemented authoring foundation

The current core provides these distinct pieces:

- MicroBundleSchemaInspector.Inspect(MicroBundleDefinition) creates a detached, read-only inspection snapshot of identity, descriptor metadata, nested fields, bounds, and display-form defaults. It does not load or execute the described IMicroBundle.
- ForgeFieldValue represents typed authoring values independently of the schema's display-default projection.
- ForgeExperienceDraft maintains revisioned in-memory authoring state and validates candidate values against the supplied schema before accepting a change.
- Nested edits use a sequence of field-name path segments, not a dotted path string. This keeps a field whose literal name contains a dot unambiguous.
- Nested set operations rebuild and validate the containing object before mutation. Nested clear operations remove the selected value and prune empty parent objects; absent paths are no-ops.
- Accepted changes advance the draft revision; rejected or no-op operations do not.
- Integer values are compared to numeric schema bounds without first converting the Int64 value to double. This preserves exact comparisons above the IEEE-754 integer precision boundary (2^53); NaN or reversed numeric bounds are reported as invalid schema rather than silently disabling validation.
- ForgeExperienceArtifactSerializer reads and writes the versioned portable flat Experience JSON artifact. It preserves MicroBundle identity/version/dependency/provider metadata and opaque configuration bytes.
- The artifact serializer does **not** persist the draft's typed editor-value dictionary. Durable project/draft persistence is future work.
- IForgeMicroBundleConfigurationCodec is an exact MicroBundle ID/version extension seam. The codec owns the payload format and the meaning of combining typed edits with existing opaque bytes. The current round-trip test uses a local fixture codec, not a production consumer.

Schema inspection is not payload decoding; typed draft editing is not durable persistence; an artifact envelope is not a MicroBundle configuration codec; and a test fixture is not evidence of a production integration.

## Verified MicroBundleDomain contract findings

The current source of TheSingularityWorkshop.MicroBundleDomain confirms:

- MicroBundleDefinition is an editor-time description with a human-readable name, a MicroBundleDescriptor, and recursively inspectable MicroBundleField entries.
- MicroBundleFieldKind currently defines String, Integer, Float, Boolean, and Object. Object fields can contain child fields; numeric fields can declare inclusive minimum and maximum bounds.
- Field defaults are exposed as object?; the schema does not provide a universal portable value-type, payload encoding, or edit-application contract. A generic inspector must not assume that a declared default alone defines all validation rules.
- MicroBundleDescriptor exposes identity, version, dependencies, and opaque provider identifiers. The domain preserves provider IDs without assigning them presentation or tooling semantics.
- IMicroBundle is an executable runtime contract. Forge authoring tools should not require loading or executing an IMicroBundle merely to inspect its MicroBundleDefinition.
- The domain schema has no host geometry, spatial anchor, rendering, input, lifecycle, permission, or authoring-session contract. Those remain Forge/host concerns unless a separately justified domain-neutral contract is designed.
- The runtime load context and description schema are separate concerns. The schema does not define the wire format of configuration bytes.

The schema contract supports detached inspection and Forge-owned validation of typed edits. It does **not** establish a production payload codec, stable field IDs, field rename/migration semantics, or an accepted producer-to-consumer configuration contract.

**Design consequence:** retain a separate validated authoring model and keep payload encoding owned by the actual MicroBundle domain. Do not infer a wire format from field names or reinterpret MicroBundleProvider as a tooling-provider contract without an explicit compatibility design.

## Production codec / consumer decision gate

A production codec cannot be honestly implemented by inventing JSON or binary conventions inside Forge. The next vertical slice needs a real domain MicroBundle whose owner defines how its configuration is represented and consumed.

The current Experiences repository implementations were reviewed:

- ForgeMicroBundle builds a GUI portal during Load; it does not declare configurable schema fields or consume a configuration payload.
- ElementMicroBundle exposes an Element definition and accepts the load context, but it does not declare configurable schema fields or consume a configuration payload.
- CastleSiegeMicroBundle builds a non-playable entry surface; Drone Construction MicroBundles expose typed factories but their shared Load only validates the context; Moniker and MonikerWave expose static content/presentation and empty resolved-configuration exports. None of these inspected candidates reads configuration bytes from the load context.

Neither is a valid production codec pilot in its current form. Do not retrofit arbitrary configuration into the Forge portal simply to satisfy the test.

Before the production payload path can be completed, the owning domain must establish:
1. stable field identity or an explicitly versioned field-path contract;
2. nested-field identity and diagnostic semantics;
3. rename and migration behavior, if fields can evolve;
4. the exact encoding/decoding contract for its configuration bytes;
5. a real consumer that reads the payload through the load boundary; and
6. an acceptance test proving producer encode -> consumer decode/use for the exact MicroBundle ID and version.

Until then, keep the codec registry exact-match, keep fixture codecs test-only, and do not claim production configuration compatibility.

## Spatial follow-up

Only after the non-spatial provider seam is demonstrated:

1. Define a host-neutral tether target and resolution status.
2. Begin with one stable host-supported anchor type.
3. Keep tether, relative transform, tool placement, selection, and focus in separately versioned session state.
4. Make unresolved targets visible; never silently attach the Forge to an unrelated location.
5. Let providers request layout constraints while the Forge retains placement and collision control.
6. Verify that relocating the Forge cannot mutate Experience identity, composition, or configuration.
7. Exercise the same tool through a non-spatial fallback.

## Dependency rule

MicroBundleDomain defines capability and description semantics. It must not depend on Forge, FSM_COS, or a renderer. Forge consumes domain contracts and hosts optional tooling. A concrete host renders the Forge. Tooling presence is not permission to access arbitrary data or perform privileged operations.

## Decision gate

Do not finalize public provider interfaces until a small prototype establishes:

- the exact description/schema types available in the current MicroBundleDomain package;
- whether the generic inspector can read those types without executing a capability;
- how accepted edits are validated and attributed;
- how provider compatibility, failure, and permission denial are represented;
- how the same authoring action works without spatial presentation; and
- which provider lifecycle guarantees are necessary across supported hosts.

---

<p align="center"><em>The Singularity Workshop — Tools for the curious, the bold, and the systemically inclined.</em><br><strong>Because state shouldn't be a mess.</strong></p>
