# Changelog
All notable changes to Monify will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

# [Unreleased]

# [2.0.0] - 2026-12-28

## Changed

- **Breaking change** The minimum compiler is now Roslyn 5.6 (Visual Studio 2026 version 18.6 or .NET SDK 10.0.300). Generated code can still target earlier frameworks.
- Lock build dependencies and test the packed generator with the minimum supported .NET SDK.
- Update `MooVC.Syntax.CSharp` to `11.0.3` and preserve type names ending in `Attribute` without rewriting generated source.

## Fixed

- Generate separate `where` clauses for passthrough methods with multiple constrained type parameters.

# [1.9.2] - 2026-12-28

## Fixed

- Prevent [MONFY03](docs/rules/MONFY03.md) from reporting the generated `_value` field as additional state when nullable reference types are enabled.
- Report MONFY03 for additional instance fields and auto-properties even when the wrapper already contains its value field.

# [1.9.1] - 2026-12-10

## Changed

- Update build-time dependencies to Fluentify `3.1.2`, Graphify `1.3.2`, and Valuify `1.11.2`.
- Raise the `System.Collections.Immutable` minimum to `10.0.16`, retaining the exclusive `11.0.0` upper bound.
- Update `SonarAnalyzer.CSharp` to `10.38.0.16364` and `TUnit` to `1.90.6`.

# [1.9.0] - 2026-12-03

## Added

- Add opt-in component type converters for supported scalar wrappers with `TypeConverter = true`, enabling configuration binding from text while preserving custom converters, conversion operators, and existing default behavior.

## Fixed

- Honor boolean attribute options when Monify's attribute is generated in the same compilation.
- Avoid forwarding unsupported inherited interfaces from enum values.

# [1.8.1] - 2026-11-24

## Fixed

- Reverted and pinned `System.Collections.Immutable` to `10.0.15`.

# [1.8.0] - 2026-11-23

## Changed

- Updated `System.Collections.Immutable` from `10.0.15` to `11.0.0`.

## Fixed

- Kept `System.Collections.Immutable` private to the generator so installing Monify no longer adds it as a consumer dependency.

# [1.7.0] - 2026-11-12

## Changed

- Generated source now uses fully qualified types to avoid build failures when consumers declare types that can potentially be ambigious.

## Fixed

- Updated `System.Collections.Immutable` from `10.0.14` to `10.0.15`.

# [1.6.3] - 2026-10-28

## Fixed

- Updated [System.Collections.Immutable](https://github.com/dotnet/dotnet) from `10.0.13` to `10.0.14`.

# [1.6.2] - 2026-10-14

## Fixed

- Updated [System.Collections.Immutable](https://github.com/dotnet/dotnet) from `10.0.12` to `10.0.13`.

# [1.6.1] - 2026-10-06

## Fixed

- Generated JSON converters and factories use fully qualified framework type names, avoiding build failures when consumers declare types named `Type` or `Activator`.

# [1.6.0] - 2026-10-05

## Added

- Types annotated with `Monify` now generate a nested `Converter` and a `JsonConverter` attribute when `System.Text.Json` is available. Values serialize using the encapsulated type's JSON representation, and existing converter attributes are preserved.
- Generic wrappers, including wrappers nested inside generic types, use a generated converter factory to support JSON serialization.

# [1.5.2] - 2026-09-09

## Fixed

- Updated `System.Collections.Immutable` from `10.0.11` to `10.0.12`.

# [1.5.1] - 2026-06-18

## Fixed

- Equality for the encapsulated now uses the `Equals` method for the type instead of the default equality comparer, which addresses issues where string values where deemed not equal even when they were.

# [1.5.0] - 2026-06-17

## Added

- `MonifyAttribute` now includes a `DebuggerDisplay` option that can disable generated debugger display support.
- Public and internal members and supported interfaces declared by the top-level encapsulated type are now propagated to generated `Monify` types.
- `MonifyAttribute` now includes a `Passthrough` option that can disable generated passthrough interfaces, methods, and properties.

## Changed

- Generated `ToString` overrides now return the encapsulated value's `ToString` result, or `string.Empty` when the value is null.

# [1.4.1] - 2026-05-16

## Fixed

- Nullable preprocessor directives are now correctly tied to the language version instead of the target framework.

# [1.4.0] - 2026-05-14

## Changed

- Stateful types annotated with `Monify` will now support code generation, with the onus on the engineer to ensure that the state is properly assigned, either by default or via the single parameter constructor for the encapsulated type.

# [1.3.5] - 2026-05-13

## Fixed

- Implicit conversion operators are no longer duplicated when explicitly defined.

# [1.3.4] - 2026-03-13

## Fixed

- Applied latest hotfix for `System.Collections.Immutable`.

# [1.3.3] - 2026-03-11

## Fixed

- Applied latest hotfix for `System.Collections.Immutable`.

# [1.3.2] - 2025-12-31

## Fixed

- Self conversion operators from passthrough instances are no longer duplicated when the encapsulated type is located in a separate project.

# [1.3.1] - 2025-12-07

## Fixed

- Nested partial classes are now ordered correctly (#49).

# [1.3.0] - 2025-11-29

## Added

- Binary operators supported by the encapsulated type are now propagated to the `Monify` type (#44).
- Conversions supported by the encapsulated type are now propagated to the `Monify` type (#44).
- Unary operators supported by the encapsulated type are now propagated to the `Monify` type (#44).

## Fixed

- MONFY03 should no longer be raised for types that do not explicitly capture state (#22).

# [1.2.0] - 2025-11-16

## Added

- When the encapsulated type is for a type that also uses `Monify`, constructors, equality checks and implicit conversion operators to enable conversion directly to the nested encapsulated type (#34).

## Fixed

- Equality checks now correctly handle null values for reference types.

# [1.1.4] - 2025-11-03

## Fixed

- Instances of `ImmutableArray<>` are now explicitly checked for default as part of the equality checks (#29).

# [1.1.3] - 2025-10-31

## Fixed

- MONFY03 is no longer raised if the encapsulated type cannot be determined (#22).
- Equality checks involing an encapsulated array containing identical values now yield true (#19).
- `ToString` no longer throws a `FormatException`.

# [1.1.2] - 2025-10-20

## Fixed

- ConvertFrom now uses `ReferenceEquals` instead of `==` to avoid ambiguity when the encapsulated type is a reference type (#17).

# [1.1.1] - 2025-10-17

## Fixed

- Set **Valuify** to Version **1.7.0** instead of **1.7.0-rc.1**.

# [1.1.0] - 2025-10-17

## Changed

- Reverted **Microsoft.CodeAnalysis.Analyzers** to Version **3.11.0** to maximize compatibility with Visual Studio 2022.
- Reverted **Microsoft.CodeAnalysis.CSharp** to Version **4.4.0** to maximize compatibility with Visual Studio 2022.
- Reverted **Microsoft.CodeAnalysis.CSharp.Workspaces** Version **4.4.0** to maximize compatibility with Visual Studio 2022.
- Reverted **Microsoft.CodeAnalysis.Workspaces.Common** Version **4.4.0** to maximize compatibility with Visual Studio 2022.

# [1.0.0] - 2025-08-22

- Initial Release