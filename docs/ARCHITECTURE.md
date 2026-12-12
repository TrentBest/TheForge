# The Forge — Architecture

The Forge is a **fully diegetic Experience**.

It is the Experience through which Experiences and MicroBundles can be authored, composed, inspected, configured, validated, and published from within an Experience. The authored world remains around the creator; the Forge is a tetherable place within that world, not an external editor with an optional in-world skin.

**Implementation status:** the current provider-neutral core establishes authoring contracts and artifact groundwork. It does not yet implement the complete diegetic environment, tethering, or in-world interaction loop.

That distinction is fundamental:

> The Forge is not merely an editor for the Workshop. The Forge is itself a composable Workshop Experience.

## Ecosystem position

```
                         THE FORGE EXPERIENCE
                  author / compose / inspect / publish
                               |
                +--------------+--------------+
                |                             |
          MicroBundle definitions       Experience definitions
                |                             |
                +--------------+--------------+
                               |
                         published artifact
                               |
                               v
                         FSM_COS
                  MicroBundle composition
                               |
                               v
                        RuntimeAssembly
                               |
                               v
                       FSM_Execution
                    workflow execution
                               |
                               v
                  Host manifestation / UI
```

The Forge owns **authoring knowledge**.

FSM_COS owns **MicroBundle composition and RuntimeAssembly construction**.

FSM_Execution owns **workflow execution**. It consumes the composed runtime/workflow definition; it is not the authoring environment.

A host owns the platform facilities and manifestation required to make the executing RuntimeAssembly observable and interactive.

## Runtime modification: FSM_API is the reference implementation

When Forge work concerns changing behavior in a live runtime, use the Workshop's actual [FSM_API](https://github.com/TrentBest/FSM_API) as the reference—not a generic state-machine model.

FSM_API supports runtime-modifiable FSM definitions and instances, POCO-backed contexts, named processing groups, and deferred structural mutation so changes can be safely processed after an update cycle. Forge must preserve those semantics and use the public API rather than bypassing safety checks through internal machinery.

Keep these boundaries distinct:

- **Forge authoring model:** proposed Experience composition and deliberate configuration edits.
- **FSM_COS:** resolves MicroBundle requests, composes runtime manifests, and constructs the RuntimeAssembly according to its own contract.
- **FSM_Execution:** owns workflow execution/orchestration after composition; Forge must prepare definitions and artifacts rather than duplicate this lifecycle.
- **FSM_API:** the state-machine substrate used by runtime workflows; its actual mutation and lifecycle capabilities govern live FSM changes.
- **Host:** provides platform facilities and presentation/manifestation for the executing assembly; do not silently assign workflow ownership to a presentation host.

A Forge action that changes a draft is not automatically a live runtime change. A manifest or compilation result is not proof that an active FSM has been modified. When a structural change is deferred by FSM_API, the authoring/runtime UI should represent it as pending until the public API's lifecycle makes the result observable. This repository's current schema inspector is read-only; it does not yet apply configuration edits or perform live FSM mutation.

## The Forge is not the only author

The authoring boundary must remain broader than the Forge UI.

An author may:

- use the Forge directly;
- generate an Experience with another application;
- write an artifact programmatically;
- transform an existing format into a Workshop artifact;
- create MicroBundles independently;
- compose capabilities outside the Workshop and submit the result.

The Workshop should not become the reason an author cannot create an Experience.

Therefore the important boundary is a **portable authoring artifact**, not a particular editor.

```
external author
      |
      v
portable Experience artifact
      |
      v
Forge validation / normalization / publication
      |
      v
FSM_COS composition contract and FSM_Execution workflow
```

The Forge UI is one authoring client.

It is not the definition of authorship.

## MicroBundles

A MicroBundle represents a reusable capability composition.

The current domain package describes:

- identity;
- version;
- dependencies;
- providers.

The Forge can author those descriptions and bind opaque configuration without taking ownership of runtime implementation.

MicroBundle granularity is responsibility, not byte size.

Recursive composition remains possible: a provider may itself describe or expose another MicroBundle composition.

## Experiences

An Experience is a composition of capabilities with its own identity and context.

The Forge should eventually allow an Experience to be:

- assembled from MicroBundles;
- nested inside another Experience;
- assigned a Dynamic Environment;
- selected by ontology;
- configured without embedding runtime implementation;
- published as an immutable artifact;
- revised by publishing a new artifact/version.

The Experience itself therefore becomes a reusable building block.

## Ontology

Ontology belongs at authoring time.

The Forge can present human-readable semantic selections and translate those selections into the compact machine representation consumed by runtime composition.

The current scaffold preserves an ontology coordinate list on the editor-side Experience without making ontology a runtime object model.

This keeps the distinction clear:

```
human semantic selection
        |
        v
Forge
        |
        v
machine identity / capability membership
        |
        v
MicroBundle composition
        |
        v
FSM_COS
```

## External Experiences

The long-term goal is interoperability, not editor lock-in.

A user should be able to build an Experience elsewhere and send it to the Workshop ecosystem.

The server-side publication path can eventually look like:

```
Author application
      |
      | artifact upload
      v
Experience endpoint
      |
      +--> validate
      +--> resolve MicroBundles
      +--> verify dependencies
      +--> verify integrity
      +--> classify ontology
      +--> publish
      |
      v
catalogued Experience
      |
      v
FSM_COS host
```

The first server implementation should remain provider-neutral and runnable locally.

## Visual architecture

The Forge should explain itself visually because its job is to expose composition.

![Forge ecosystem architecture](assets/forge-ecosystem.svg)

The intended presentation is a connected map rather than a conventional form-heavy editor:

```
[ONTOLOGY] ---> [CAPABILITIES] ---> [MICROBUNDLES]
      |                |                    |
      +----------------+--------------------+
                       |
                  [EXPERIENCE]
                       |
                [MANIFEST / PLAN]
                       |
                  [FSM_COS]
                       |
          +------------+-------------+
          |            |             |
       [ANYAPP]    [WEBFORGE]   [SERVER]
```

The visual representation is not merely decoration. It should become an operational view of what the Forge is composing.

## Current migration

The historical Forge repository was built around Unity and contains substantial prior work.

That work remains valuable as design history, but Unity is no longer the runtime foundation.

The new direction is:

1. preserve the useful architecture;
2. move authoring contracts into provider-neutral .NET;
3. consume published Workshop NuGet packages;
4. establish CI independently of Unity;
5. build the Forge as an Experience;
6. add a portable artifact boundary;
7. connect publication to the MicroBundle/Experience repositories;
8. let AnyApp, WebForge, and future server hosts execute the resulting compositions.

The migration should happen incrementally so the architectural decisions are testable at every step.

## Implementation status: current versus intended

The architecture above describes both the direction of the project and capabilities the project intends to provide. They are not all implemented in the current provider-neutral core.

### Present in the current core

- A .NET 10 ForgeExperience editor-side model with an identity, name, ontology coordinates, and a flat collection of MicroBundles.
- MicroBundle descriptors and opaque configuration bytes.
- A strict, versioned v1 portable Experience JSON artifact serializer with read/write round-trip coverage for the flat Experience model. The envelope carries ordered MicroBundle identity/version/dependency/provider metadata and opaque configuration bytes; it does not persist the draft's typed editor-value dictionary.
- A revisioned in-memory ForgeExperienceDraft for Experience metadata, composition, opaque payloads, and schema-validated typed field edits, including nested object paths.
- Compilation of the current editor model into the currently referenced FSM_COS RuntimeManifest contract; this remains a deliberately limited bridge and does not preserve all authored descriptor metadata in the manifest.
- A read-only MicroBundleSchemaInspector that projects the published MicroBundleDefinition contract into a detached, recursively inspectable snapshot.
- An immutable typed ForgeFieldValue model for String, Integer, Float, Boolean, and nested Object values.
- ForgeFieldValueValidator tests for kind mismatches, inclusive numeric bounds, non-finite floats, nested diagnostic paths, unknown fields, and invariant numeric behavior. Missing values are allowed and defaults are not applied.
- Automated tests for schema projection, nested fields, bounds, default-value display, and read-only collection behavior.
- A basic ForgeSubmission validation boundary that does not require a Forge UI.
- Automated restore, build, and test checks for the provider-neutral core.

### Still design work or future implementation

- Durable Forge project and draft persistence beyond the portable flat Experience artifact v1 envelope, including persistence of typed editor values before codec encoding.
- Nested Experience composition and dependency resolution.
- Complete artifact validation, normalization, integrity verification, and publication.
- A production codec for a real MicroBundle and consumer-acceptance proof; the versioned codec interface/registry and draft integration exist, but only a fixture codec has been exercised.
- Durable typed-value persistence, field-edit provenance, and revision-scoped live preview.
- Optional bespoke authoring-tool providers and their lifecycle, compatibility, and permission rules.
- Diegetic presentation, spatial tethering, and host-rendered authoring tools.

The current flat-list model and manifest compiler are a foundation, not proof that the full artifact or publication pipeline exists. In particular, a runtime manifest is not yet a substitute for a portable, versioned authoring artifact.

The implementation sequence is therefore: prove schema inspection against the published domain contract; establish typed values and schema validation; integrate validation into revision-safe draft edits (implemented); establish a portable flat Experience artifact v1 (implemented); prove a production MicroBundle codec against a real consumer contract; then extend durable project/draft persistence, nested composition, provider tooling, spatial presentation, and publication as independently verifiable capabilities.
