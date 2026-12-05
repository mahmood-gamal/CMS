# CMS Platform

A headless CMS built as a **.NET 10 modular monolith**: one deployable API host, with the
business capabilities split into modules that have strict boundaries between them.

## Getting started

Requirements: the .NET 10 SDK (see `global.json`).

```bash
dotnet build Cms.slnx          # builds everything; warnings fail the build
dotnet test Cms.slnx           # unit + architecture tests
dotnet run --project src/Cms.Api
curl http://localhost:5080/health
```

The admin UI lives in `src/Cms.Admin` (Vite + React + TypeScript, Node.js 22.22+):

```bash
cd src/Cms.Admin
npm install
npm run dev                    # http://localhost:5173, proxies API calls to :5080
```

See [`src/Cms.Admin/README.md`](src/Cms.Admin/README.md) for its scripts and how the typed API
client is generated from the API's OpenAPI document.

## Repository layout

```
Cms.slnx                         Solution (XML .slnx format)
global.json                      Pins the .NET SDK (10.0.x, latest feature band)
Directory.Build.props            Shared build settings for every project
Directory.Packages.props         Central package management: all NuGet versions live here
.editorconfig                    Code style and analyzer severities

src/
  Cms.Admin/                     Admin UI (React SPA, npm project; not part of Cms.slnx)
  Cms.Api/                       The host. Composes the modules, owns cross-cutting HTTP setup
    ModuleCatalog.cs             The list of modules the host loads
  Cms.SharedKernel/              Small set of building blocks every module may use
    Modules/IModule.cs           Contract each module implements (services + endpoints)
    Results/                     Result / Error types for expected failures
  Modules/
    Directory.Build.props        Shared settings for all modules (see "Module rules")
    Identity/                    Users, roles, permissions, authentication
    ContentModeling/             Content types, fields and schemas
    Entries/                     Content entries, versions and references
    Media/                       Assets, storage, image processing
    Publishing/                  Publish/unpublish, review workflow, scheduling
    Delivery/                    Read-only delivery APIs for published content
    Webhooks/                    Outgoing webhooks and event dispatch
      Cms.Modules.<Name>/        One project per module (for now)

tests/
  Directory.Build.props          Shared test settings (xUnit, test SDK)
  Cms.ArchitectureTests/         Enforces the module boundaries below
  Cms.SharedKernel.Tests/        Unit tests for the shared kernel
```

## Module rules

The point of the modular monolith is that modules can evolve (or later be extracted)
independently. These rules keep that possible, and `tests/Cms.ArchitectureTests` fails if
any of them is broken:

1. **A module depends only on `Cms.SharedKernel`.** It never references another module or
   the API host. The single allowed reference is added for every module by
   `src/Modules/Directory.Build.props`; module `.csproj` files declare no `ProjectReference`s.
2. **The shared kernel depends on nothing in the solution.**
3. **A module's only public type is its entry point** — the class implementing `IModule`.
   Everything else is `internal` (tests get access through `InternalsVisibleTo`).
4. **Every type in a module lives under the module's namespace** (`Cms.Modules.<Name>`).
5. **Every module folder is wired into the host**: referenced by `Cms.Api` and registered
   exactly once in `ModuleCatalog`, with `IModule.Name` matching the folder name.

Modules that need to talk to each other will do so through explicit contracts (for example
a future `Cms.Modules.<Name>.Contracts` project or integration events), never by reaching
into another module's internals. When that is introduced, the architecture tests are
updated in the same change.

### Adding a module

1. Create `src/Modules/<Name>/Cms.Modules.<Name>/Cms.Modules.<Name>.csproj` (an empty SDK
   project is enough; shared settings come from `src/Modules/Directory.Build.props`).
2. Add a public `<Name>Module : IModule` class with `Name => "<Name>"`.
3. Reference the project from `src/Cms.Api/Cms.Api.csproj`, add it to `ModuleCatalog`,
   and add it to `Cms.slnx` (`dotnet sln add ...`).
4. Run `dotnet test` — the architecture tests confirm the wiring.

## Build settings

Set once in `Directory.Build.props`:

- Target framework `net10.0`, latest C# language version
- Nullable reference types and implicit usings enabled
- Built-in .NET analyzers at `latest-recommended`, code style enforced in build
- **Warnings are errors** — the solution must build with zero warnings
- XML documentation file generated (needed to enforce unused-`using` checks; doc comments
  themselves are optional)

Package versions are managed centrally in `Directory.Packages.props`; project files
reference packages without a version.
