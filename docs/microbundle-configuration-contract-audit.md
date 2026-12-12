# MicroBundle Configuration Contract: Parameter Identity and Consumer Audit

> **Status:** Investigation complete; production configuration integration remains blocked. This note records the difference between the published dependency Forge consumes and newer upstream source, plus the consumer-side evidence checked before selecting a pilot.

## Executive finding

The Forge currently references `TheSingularityWorkshop.MicroBundleDomain` package version `1.0.1`. The upstream MicroBundleDomain `development` source now contains optional author-assigned parameter identities:

- `MicroBundleField.ParameterId`;
- `MicroBundleDefinition.HasStableParameterIds`, which checks the entire nested definition;
- `MicroBundleFieldBuilder.WithId(...)`, whose contract says IDs are not derived from display names, nesting paths, or array positions and should remain unchanged across renames/moves;
- validation that parameter IDs are unique across the complete MicroBundle definition, including nested fields.

The current upstream project file still declares package version `1.0.1`, the same version Forge references. NuGet's public package listing reports `1.0.1` as the latest version, last updated 2026-10-03. The newer source API therefore cannot be assumed to exist in the released binary simply because the repository's development branch contains it. Do not silently consume a different source contract under the same package version. A distinct package release or an explicitly source-pinned dependency is required before Forge compiles against the new members.

This is useful progress on schema identity, but it is not a configuration wire format, migration policy, or proof that any runtime MicroBundle reads authored values.

## Audited source revisions

- MicroBundleDomain `development` snapshot: [`18029ff6ed4123ad0641b32e9a394b60f451bdc5`](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/commit/18029ff6ed4123ad0641b32e9a394b60f451bdc5).
- Experiences `development` snapshot: [`6b78ff7f5f40f304b01a2ab9f0789f4d9450a595`](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/commit/6b78ff7f5f40f304b01a2ab9f0789f4d9450a595).
- TheForge dependency declaration: [`TheSingularityWorkshop.Forge.csproj` at commit `c357c9e`](https://github.com/TrentBest/TheForge/blob/c357c9ead93a91ca7a3599e0b14168ec13f0f28f/src/TheSingularityWorkshop.Forge/TheSingularityWorkshop.Forge.csproj).

## Source evidence

- Forge dependency: [TheForge project file](../src/TheSingularityWorkshop.Forge/TheSingularityWorkshop.Forge.csproj) pins `TheSingularityWorkshop.MicroBundleDomain` `1.0.1`.
- Upstream schema: [MicroBundleDefinition.cs](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/blob/18029ff6ed4123ad0641b32e9a394b60f451bdc5/MicroBundleDefinition.cs) declares optional `ParameterId`, stable-ID completeness, and global uniqueness checks.
- Upstream builder: [MicroBundleFieldBuilder.cs](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/blob/18029ff6ed4123ad0641b32e9a394b60f451bdc5/MicroBundleFieldBuilder.cs) requires an explicit `WithId` assignment; it does not infer identity from presentation.
- Runtime input boundary: [IMicroBundleLoadContext.cs](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/blob/18029ff6ed4123ad0641b32e9a394b60f451bdc5/IMicroBundleLoadContext.cs) exposes `TryGetConfiguration(bundleId, out ReadOnlyMemory<byte>)`.
- Resolved-output boundary: [IMicroBundleResolvedConfiguration.cs](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/blob/18029ff6ed4123ad0641b32e9a394b60f451bdc5/IMicroBundleResolvedConfiguration.cs) requires deterministic bytes that reproduce effective configuration when supplied to a later load, including defaults and arbitration-derived decisions.
- Published package listing: [The Singularity Workshop on NuGet](https://www.nuget.org/profiles/TheSingularityWorkshop) reports MicroBundleDomain `1.0.1` as latest, last updated 2026-10-03.

The load-context interface deliberately leaves byte interpretation to the MicroBundle. The resolved-configuration interface constrains determinism and round-trip meaning, but neither interface defines a universal encoding. The actual consumer must own its schema-to-payload mapping.

## Consumer audit

The following concrete Experiences implementations were inspected on `TheSingularityWorkshop.Experiences/6b78ff7f5f40f304b01a2ab9f0789f4d9450a595`:

| Candidate | Observed behavior | Codec-pilot verdict |
|---|---|---|
| [`ForgeMicroBundle`](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/blob/6b78ff7f5f40f304b01a2ab9f0789f4d9450a595/src/Forge/ForgeMicroBundle.cs) | Builds a semantic GUI portal in `Load`; does not read configuration bytes. | Not a pilot. Do not retrofit fake configuration into the Forge portal. |
| [`ElementMicroBundle`](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/blob/6b78ff7f5f40f304b01a2ab9f0789f4d9450a595/src/Elements/ElementMicroBundle.cs) | Exposes the atomic Element definition; `Load` only validates the context. | Not a pilot. |
| [`CastleSiegeMicroBundle`](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/blob/6b78ff7f5f40f304b01a2ab9f0789f4d9450a595/src/CastleSiege/CastleSiegeMicroBundle.cs) | Builds an explicitly non-playable entry surface; `Load` does not consume configuration. | Not a pilot. |
| [Drone Construction MicroBundles](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/blob/6b78ff7f5f40f304b01a2ab9f0789f4d9450a595/src/DroneConstruction.MicroBundles/DroneConstructionMicroBundles.cs) | Expose typed domain factories; their shared `Load` currently only validates the context. | Not a pilot until an owner-defined configurable capability actually reads bytes. |
| [`MonikerMicroBundle`](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/blob/6b78ff7f5f40f304b01a2ab9f0789f4d9450a595/src/Moniker/MonikerMicroBundle.cs) | Builds static semantic GUI content; repository-source resolved configuration export is empty. | Not a configurable pilot. |
| [`MonikerWaveMotionMicroBundle`](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/blob/6b78ff7f5f40f304b01a2ab9f0789f4d9450a595/src/Moniker.Motion.Wave/MonikerWaveMotionMicroBundle.cs) | Applies static presentation behavior; repository-source resolved configuration export is empty. | Not a configurable pilot. |

These are real MicroBundles, but the inspected implementations do not establish a production configuration consumer. A method accepting `IMicroBundleLoadContext` is not proof that it reads the configuration supplied by that context.

## Consequences for Forge

1. Keep the existing typed editor model and exact MicroBundle ID/version codec registry. The fixture codec remains test-only.
2. Do not infer a durable parameter identity from a display name or nested path.
3. Once the stable-ID API is available through an explicit, versioned dependency, expose IDs in the detached schema-inspection model and migrate durable authored overrides to stable IDs. Keep display-name paths for human diagnostics, not as the durable key.
4. Do not claim that adding `ParameterId` defines how values are encoded, decoded, defaulted, migrated, or consumed.
5. Do not compile typed editor values into runtime payload bytes until a real MicroBundle owner defines the payload semantics and the actual consumer accepts them.

## Required next vertical slice

- [ ] Adopt a versioned MicroBundleDomain contract that exposes stable parameter IDs to Forge.
- [ ] Add tests proving schema inspection preserves stable IDs and reports incomplete identity without substituting names.
- [ ] Select a domain-owned MicroBundle whose runtime implementation reads `TryGetConfiguration`.
- [ ] Have that owner define defaults, nested-value semantics, encoding/decoding, compatibility, and rename/removal migration behavior.
- [ ] Implement the exact-ID/version Forge codec against that contract.
- [ ] Prove the complete path: author typed override → encode → pass bytes through the load context → real consumer decodes and uses the value → deterministic resolved export/reload where supported.

Until all those steps pass, the production codec gate remains open.


## Current dependency re-check — 2026-12-12

The upstream `development` source was rechecked after the original audit. Its current project targets `.NET 10` and still declares package version `1.0.1`; `MicroBundleDefinition` exposes `HasStableParameterIds`, `MicroBundleField` carries optional `ParameterId`, and `MicroBundleFieldBuilder.WithId(...)` assigns an explicit author-owned ID. The definition validates uniqueness across the full nested schema. The source does not derive IDs from field names or paths.

The published NuGet profile was also rechecked: `TheSingularityWorkshop.MicroBundleDomain` remains at published version `1.0.1`, and the gallery reports that package targets `.NET 8.0`. This is still not the same thing as the newer `.NET 10` development source. Forge must not compile against `ParameterId` while referencing the published 1.0.1 binary, nor assume a package with a newer API has been released merely because the source project retains the same version string.

The current `Experiences/development` README and a repository code search did not surface a `TryGetConfiguration` consumer. This does not replace a complete source audit, but it provides no new production consumer candidate and does not unblock a codec. The acceptance gate remains: an owner-defined parameter/schema contract, a real MicroBundle that consumes configuration bytes, and a passing consumer-owned acceptance test. No wire format is inferred.
