# Changelog

All notable changes to this project will be documented in this file.

---
# Release - published

## [1.0.3] - 2026-12-05
### Added
- `InjectDependency` now carries the `IncludeInactive` (default `true`) and `IncludeSelf` (default `false`) flags from the component attributes, exposed through a backward-compatible constructor overload. This lets build-time tooling reproduce the exact runtime `[Parent]`/`[Child]` lookup semantics instead of guessing.

## [1.0.2] - 2026-12-01
### Added
- New `[Service]` marker attribute. Apply it to a DI-created class (typically one with a private constructor) to tell ReSharper/Rider the type is instantiated by the container, suppressing the "Class is never instantiated" / "Class cannot be instantiated" inspections. It is a pure analysis marker and does not change code generation.
### Changed
- `[Service]` and `[Injectable]` are now decorated with JetBrains `[MeansImplicitUse(InstantiatedNoFixedConstructorSignature, WithMembers)]`, so either attribute marks the type and its members as implicitly used by the container.
- The implementation type parameters of `Register<TImpl>` / `Register<TContract, TImpl>` / `AddEntryPoint<T>` / `RegisterIfMissing<...>` in `ContainerBuilderExtensions` are annotated with `[MeansImplicitUse]` as a best-effort safety net for source (non-compiled) usage.

## [1.0.1] - 2026-11-22
### Added
- `IncludeSelf` option on `[Parent]`/`[Child]` component attributes (default `false`); the `ComponentInjection.Resolve` indirection now carries the flag through to the runtime resolver.

## [1.0.0] - 2026-09-07
- First stable release, aligned with AceLand Injection 1.0.0 (Open Core & Paid Editor Tools).

---
# Exp - published

## [0.3.0] - 2026-08-24
- exp publish

--- 
# Beta - published

## [0.2.1] - 2026-08-13
- add models for graph

## [0.2.0] - 2026-08-13
- beta published
- 
---
# Dev - unpublished

## [0.1.1] - 2026-08-12
- dev optimize and bug fix

## [0.1.0] - 2026-08-11
Repo created, project in dev level, not published.   
For detail please visit and bookmark our [GitBook](https://aceland-workshop.gitbook.io/aceland-unity-packages/)
