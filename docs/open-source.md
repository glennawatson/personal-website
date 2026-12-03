---
title: Open source
reading_time: false
description: The open-source .NET libraries and tools Glenn Watson leads and maintains, from ReactiveUI and Refit to Roslyn analyzers, code signing and agent tooling.
hide:
  - navigation
---

# Open source

<p class="gw-lede">Packages I maintain have been downloaded more than <span data-stat="nuget-total-words">570 million</span> times on NuGet. I lead the ReactiveUI family and build tools that make .NET code faster, safer and easier to ship. If my work helps you or your team, please consider <a href="https://github.com/sponsors/glennawatson">sponsoring me on GitHub</a>.</p>

/// pills
- [:material-cube:{ .gw-c-nuget } My NuGet packages **166**{ data-stat="nuget-packages:glennawatson" }](https://www.nuget.org/profiles/glennawatson)
- [:material-lightning-bolt:{ .gw-c-rx } ReactiveUI packages **182**{ data-stat="nuget-packages:reactiveui" }](https://www.nuget.org/profiles/reactiveui)
- [:material-heart-outline: Sponsor](https://github.com/sponsors/glennawatson)
///

Download counts are each project's main NuGet package.

## ReactiveUI family

I have led ReactiveUI since 2018. I run the releases, the shared build system and each move to a new .NET version.


//// cards | 3
/// card | Refit
    href: https://github.com/reactiveui/refit
    image: /images/projects/refit.webp
    image-size: 40
    pills:
      - :material-download: **213.5M**{ data-stat="nuget:Refit" }
      - :material-star:{ .gw-c-star } **9.6k**{ data-stat="stars:reactiveui/refit" }
Type-safe REST: turns a REST API into a C# interface and generates the HttpClient code.
///

/// card | Splat
    href: https://github.com/reactiveui/splat
    image: /images/projects/splat.webp
    image-size: 40
    pills:
      - :material-download: **42.1M**{ data-stat="nuget:Splat" }
      - :material-star:{ .gw-c-star } **992**{ data-stat="stars:reactiveui/splat" }
Service location, logging and cross-platform building blocks.
///

/// card | ReactiveUI
    href: https://github.com/reactiveui/ReactiveUI
    image: /images/projects/reactiveui.webp
    image-size: 40
    pills:
      - :material-download: **21.4M**{ data-stat="nuget:ReactiveUI" }
      - :material-star:{ .gw-c-star } **8.6k**{ data-stat="stars:reactiveui/ReactiveUI" }
Composable, cross-platform MVVM inspired by functional reactive programming.
///

/// card | Akavache
    href: https://github.com/reactiveui/Akavache
    image: /images/projects/akavache.webp
    image-size: 40
    pills:
      - :material-download: **16.2M**{ data-stat="nuget:Akavache" }
      - :material-star:{ .gw-c-star } **2.5k**{ data-stat="stars:reactiveui/Akavache" }
An async, persistent key-value store on SQLite.
///

/// card | Primitives
    href: https://github.com/reactiveui/Primitives
    image: /images/projects/primitives.webp
    image-size: 40
    pills:
      - :material-download: **6.9M**{ data-stat="nuget:ReactiveUI.Primitives" }
      - Native AOT
An allocation-conscious reactive library on `IObservable<T>`, built for trimming and Native AOT. Includes ObservableEvents, which exposes .NET events as observables generated at compile time.
///

/// card | ReactiveUI.Validation
    href: https://github.com/reactiveui/ReactiveUI.Validation
    image: /images/projects/reactiveui-validation.webp
    image-size: 40
    pills:
      - :material-download: **863k**{ data-stat="nuget:ReactiveUI.Validation" }
Validation helpers for ReactiveUI apps.
///

/// card | ReactiveUI.SourceGenerators
    href: https://github.com/reactiveui/ReactiveUI.SourceGenerators
    image: /images/projects/reactiveui-sourcegenerators.webp
    image-size: 40
    pills:
      - :material-download: **840k**{ data-stat="nuget:ReactiveUI.SourceGenerators" }
      - Source generator
Generates reactive properties, commands and views, plus compile-time bindings with no expression trees.
///

/// card | Punchclock
    href: https://github.com/reactiveui/punchclock
    image: /images/projects/punchclock.webp
    image-size: 40
    pills:
      - :material-download: **698k**{ data-stat="nuget:Punchclock" }
Priority-based scheduling for async operations.
///

/// card | Fusillade
    href: https://github.com/reactiveui/fusillade
    image: /images/projects/fusillade.webp
    image-size: 40
    pills:
      - :material-download: **504k**{ data-stat="nuget:fusillade" }
HTTP request prioritisation, de-duplication and rate limiting.
///

/// card | Splat.DI.SourceGenerator
    href: https://github.com/reactiveui/Splat.DI.SourceGenerator
    image: /images/projects/splat-di-sourcegenerator.webp
    image-size: 40
    pills:
      - Source generator
Dependency injection registrations for Splat, generated at compile time.
///

////


## Code quality and documentation


//// cards | 3
/// card | RoslynCommonAnalyzers
    href: https://github.com/glennawatson/RoslynCommonAnalyzers
    image: /images/projects/roslyncommonanalyzers.webp
    image-size: 40
    pills:
      - :material-download: **293k**{ data-stat="nuget:StyleSharp.Analyzers+PerformanceSharp.Analyzers+SecuritySharp.Analyzers+Blazor.Common.Analyzers" }
      - Roslyn
Fast Roslyn analyzers and code fixes: StyleSharp, PerformanceSharp and SecuritySharp.
///

/// card | PublicApiSharp
    href: https://github.com/glennawatson/PublicApiRoslynGenerator
    image: /images/projects/publicapisharp.webp
    image-size: 40
    pills:
      - :material-download: **31.2k**{ data-stat="nuget:PublicApiSharp.Analyzers" }
      - Roslyn
Keeps text baselines of a library's public API and fails the build when the API changes.
///

/// card | NuStreamDocs
    href: https://github.com/glennawatson/NuStreamDocs
    image: /images/projects/nustreamdocs.webp
    image-size: 40
    pills:
      - :material-download: **17k**{ data-stat="nuget:NuStreamDocs" }
A fast, MkDocs-compatible documentation site generator written in C#. This site is built with it.
///

/// card | SourceDocParserLib
    href: https://github.com/glennawatson/SourceDocParserLib
    image: /images/projects/sourcedocparser.webp
    image-size: 40
    pills:
      - :material-download: **7.3k**{ data-stat="nuget:SourceDocParser" }
Generates Markdown API reference pages from C# assemblies.
///

/// card | ReactiveMarbles.PropertyChanged
    href: https://github.com/reactivemarbles/PropertyChanged
    image: /images/projects/reactivemarbles-propertychanged.webp
    image-size: 40
    pills:
      - :material-download: **111k**{ data-stat="nuget:ReactiveMarbles.PropertyChanged" }
Observables for property changed events, with no expression-tree cost.
///

////


## Releases and code signing


//// cards | 3
/// card | SafeSign
    href: https://github.com/glennawatson/SafeSign
    image: /images/projects/safesign.webp
    image-size: 40
    pills:
      - Native AOT
A cross-platform code signing CLI and libraries with cloud KMS and HSM providers, shipped as Native AOT binaries.
///

/// card | GitSMimeSign
    href: https://github.com/glennawatson/GitSMimeSign
    icon: :material-key:
    pills:
      - :material-download: **11.6k**{ data-stat="nuget:GitSMimeSign" }
Sign Git commits with an X.509 certificate.
///

/// card | GitReleaseNoteGenerator
    href: https://github.com/glennawatson/GitReleaseNoteGenerator
    icon: :material-flag:
Release notes from Git history, with Nerdbank.GitVersioning support.
///

////


## Documents and media


//// cards | 3
/// card | HyperPDF
    href: https://github.com/glennawatson/HyperPDF
    image: /images/projects/hyperpdf.webp
    image-size: 40
A calm PDF viewer for Linux, Windows and macOS, designed for people with ADHD or autism and for low vision.
///

/// card | HyperPdfLibrary
    href: https://github.com/glennawatson/HyperPDFLibrary
    image: /images/projects/hyperpdflibrary.webp
    image-size: 40
    pills:
      - Native AOT
A managed PDF engine for .NET that reads, searches, annotates and renders PDF files. Trim and Native AOT safe.
///

/// card | HyperCodecs
    href: https://github.com/glennawatson/HyperCodecs
    image: /images/projects/hypercodecs.webp
    image-size: 40
    pills:
      - No native code
Managed C# audio and video decoders, including AAC, MP3, FLAC, Opus, H.264 and H.265, with no native libraries.
///

////


## AI and agents


//// cards | 3
/// card | CSharpAgentSkills
    href: https://github.com/glennawatson/CSharpAgentSkills
    icon: :material-robot:
Agent skills for C# and .NET: performance, async, TUnit, Roslyn analysis and rewriting, and verification.
///

/// card | dotnet-mtp-coverage-mcp
    href: https://github.com/glennawatson/dotnet-mtp-coverage-mcp
    icon: :material-power-plug:
An MCP server that lets agents analyse code coverage from Microsoft.Testing.Platform test projects.
///

/// card | ClaudeConverter
    href: https://github.com/glennawatson/ClaudeConverter
    icon: :material-sync:
A Native AOT compatibility layer that runs coding agents on other model providers.
///

////

