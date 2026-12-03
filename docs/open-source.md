---
title: Open source
description: The open-source .NET libraries and tools Glenn Watson leads and maintains, from ReactiveUI and Refit to Roslyn analyzers, code signing and agent tooling.
hide:
  - navigation
---

# Open source

<p class="gw-lede">Packages I maintain have been downloaded more than <span data-stat="nuget-total-words">570 million</span> times on NuGet. I lead the ReactiveUI family and build tools that make .NET code faster, safer and easier to ship. If my work helps you or your team, please consider <a href="https://github.com/sponsors/glennawatson">sponsoring me on GitHub</a>.</p>

<ul class="gw-pills">
<li><a class="gw-pill" href="https://www.nuget.org/profiles/glennawatson"><i class="gw-glyph gw-c-nuget">:material-cube:</i>My NuGet packages<b data-stat="nuget-packages:glennawatson">166</b></a></li>
<li><a class="gw-pill" href="https://www.nuget.org/profiles/reactiveui"><i class="gw-glyph gw-c-rx">:material-lightning-bolt:</i>ReactiveUI packages<b data-stat="nuget-packages:reactiveui">182</b></a></li>
<li><a class="gw-pill" href="https://github.com/sponsors/glennawatson"><i class="gw-glyph">:material-heart-outline:</i>Sponsor</a></li>
</ul>

Download counts are each project's main NuGet package.

## ReactiveUI family

I have led ReactiveUI since 2018. I run the releases, the shared build system and each move to a new .NET version.

<div class="gw-cards gw-cards--three">
<a class="gw-card" href="https://github.com/reactiveui/refit"><img class="gw-project-logo" src="/images/projects/refit.png" alt="" width="40" height="40" loading="lazy"><h3>Refit</h3><p>Type-safe REST: turns a REST API into a C# interface and generates the HttpClient code.</p><ul class="gw-pills"><li><span class="gw-pill"><i class="gw-glyph">:material-download:</i><b data-stat="nuget:Refit">213.5M</b></span></li><li><span class="gw-pill"><i class="gw-glyph gw-c-star">:material-star:</i><b data-stat="stars:reactiveui/refit">9.6k</b></span></li></ul></a>
<a class="gw-card" href="https://github.com/reactiveui/splat"><img class="gw-project-logo" src="/images/projects/splat.png" alt="" width="40" height="40" loading="lazy"><h3>Splat</h3><p>Service location, logging and cross-platform building blocks.</p><ul class="gw-pills"><li><span class="gw-pill"><i class="gw-glyph">:material-download:</i><b data-stat="nuget:Splat">42.1M</b></span></li><li><span class="gw-pill"><i class="gw-glyph gw-c-star">:material-star:</i><b data-stat="stars:reactiveui/splat">992</b></span></li></ul></a>
<a class="gw-card" href="https://github.com/reactiveui/ReactiveUI"><img class="gw-project-logo" src="/images/projects/reactiveui.png" alt="" width="40" height="40" loading="lazy"><h3>ReactiveUI</h3><p>Composable, cross-platform MVVM inspired by functional reactive programming.</p><ul class="gw-pills"><li><span class="gw-pill"><i class="gw-glyph">:material-download:</i><b data-stat="nuget:ReactiveUI">21.4M</b></span></li><li><span class="gw-pill"><i class="gw-glyph gw-c-star">:material-star:</i><b data-stat="stars:reactiveui/ReactiveUI">8.6k</b></span></li></ul></a>
<a class="gw-card" href="https://github.com/reactiveui/Akavache"><img class="gw-project-logo" src="/images/projects/akavache.png" alt="" width="40" height="40" loading="lazy"><h3>Akavache</h3><p>An async, persistent key-value store on SQLite.</p><ul class="gw-pills"><li><span class="gw-pill"><i class="gw-glyph">:material-download:</i><b data-stat="nuget:Akavache">16.2M</b></span></li><li><span class="gw-pill"><i class="gw-glyph gw-c-star">:material-star:</i><b data-stat="stars:reactiveui/Akavache">2.5k</b></span></li></ul></a>
<a class="gw-card" href="https://github.com/reactiveui/Primitives"><img class="gw-project-logo" src="/images/projects/primitives.png" alt="" width="40" height="40" loading="lazy"><h3>Primitives</h3><p>An allocation-conscious reactive library on <code>IObservable&lt;T&gt;</code>, built for trimming and Native AOT. Includes ObservableEvents, which exposes .NET events as observables generated at compile time.</p><ul class="gw-pills"><li><span class="gw-pill"><i class="gw-glyph">:material-download:</i><b data-stat="nuget:ReactiveUI.Primitives">6.9M</b></span></li><li><span class="gw-pill">Native AOT</span></li></ul></a>
<a class="gw-card" href="https://github.com/reactiveui/ReactiveUI.Validation"><img class="gw-project-logo" src="/images/projects/reactiveui-validation.png" alt="" width="40" height="40" loading="lazy"><h3>ReactiveUI.Validation</h3><p>Validation helpers for ReactiveUI apps.</p><ul class="gw-pills"><li><span class="gw-pill"><i class="gw-glyph">:material-download:</i><b data-stat="nuget:ReactiveUI.Validation">863k</b></span></li></ul></a>
<a class="gw-card" href="https://github.com/reactiveui/ReactiveUI.SourceGenerators"><img class="gw-project-logo" src="/images/projects/reactiveui-sourcegenerators.png" alt="" width="40" height="40" loading="lazy"><h3>ReactiveUI.SourceGenerators</h3><p>Generates reactive properties, commands and views, plus compile-time bindings with no expression trees.</p><ul class="gw-pills"><li><span class="gw-pill"><i class="gw-glyph">:material-download:</i><b data-stat="nuget:ReactiveUI.SourceGenerators">840k</b></span></li><li><span class="gw-pill">Source generator</span></li></ul></a>
<a class="gw-card" href="https://github.com/reactiveui/punchclock"><img class="gw-project-logo" src="/images/projects/punchclock.png" alt="" width="40" height="40" loading="lazy"><h3>Punchclock</h3><p>Priority-based scheduling for async operations.</p><ul class="gw-pills"><li><span class="gw-pill"><i class="gw-glyph">:material-download:</i><b data-stat="nuget:Punchclock">698k</b></span></li></ul></a>
<a class="gw-card" href="https://github.com/reactiveui/fusillade"><img class="gw-project-logo" src="/images/projects/fusillade.png" alt="" width="40" height="40" loading="lazy"><h3>Fusillade</h3><p>HTTP request prioritisation, de-duplication and rate limiting.</p><ul class="gw-pills"><li><span class="gw-pill"><i class="gw-glyph">:material-download:</i><b data-stat="nuget:fusillade">504k</b></span></li></ul></a>
<a class="gw-card" href="https://github.com/reactiveui/Splat.DI.SourceGenerator"><img class="gw-project-logo" src="/images/projects/splat-di-sourcegenerator.png" alt="" width="40" height="40" loading="lazy"><h3>Splat.DI.SourceGenerator</h3><p>Dependency injection registrations for Splat, generated at compile time.</p><ul class="gw-pills"><li><span class="gw-pill">Source generator</span></li></ul></a>
</div>

## Code quality and documentation

<div class="gw-cards gw-cards--three">
<a class="gw-card" href="https://github.com/glennawatson/RoslynCommonAnalyzers"><img class="gw-project-logo" src="/images/projects/roslyncommonanalyzers.png" alt="" width="40" height="40" loading="lazy"><h3>RoslynCommonAnalyzers</h3><p>Fast Roslyn analyzers and code fixes: StyleSharp, PerformanceSharp and SecuritySharp.</p><ul class="gw-pills"><li><span class="gw-pill"><i class="gw-glyph">:material-download:</i><b data-stat="nuget:StyleSharp.Analyzers+PerformanceSharp.Analyzers+SecuritySharp.Analyzers+Blazor.Common.Analyzers">293k</b></span></li><li><span class="gw-pill">Roslyn</span></li></ul></a>
<a class="gw-card" href="https://github.com/glennawatson/PublicApiRoslynGenerator"><img class="gw-project-logo" src="/images/projects/publicapisharp.png" alt="" width="40" height="40" loading="lazy"><h3>PublicApiSharp</h3><p>Keeps text baselines of a library's public API and fails the build when the API changes.</p><ul class="gw-pills"><li><span class="gw-pill"><i class="gw-glyph">:material-download:</i><b data-stat="nuget:PublicApiSharp.Analyzers">31.2k</b></span></li><li><span class="gw-pill">Roslyn</span></li></ul></a>
<a class="gw-card" href="https://github.com/glennawatson/NuStreamDocs"><img class="gw-project-logo" src="/images/projects/nustreamdocs.png" alt="" width="40" height="40" loading="lazy"><h3>NuStreamDocs</h3><p>A fast, MkDocs-compatible documentation site generator written in C#. This site is built with it.</p><ul class="gw-pills"><li><span class="gw-pill"><i class="gw-glyph">:material-download:</i><b data-stat="nuget:NuStreamDocs">17k</b></span></li></ul></a>
<a class="gw-card" href="https://github.com/glennawatson/SourceDocParserLib"><img class="gw-project-logo" src="/images/projects/sourcedocparser.png" alt="" width="40" height="40" loading="lazy"><h3>SourceDocParserLib</h3><p>Generates Markdown API reference pages from C# assemblies.</p><ul class="gw-pills"><li><span class="gw-pill"><i class="gw-glyph">:material-download:</i><b data-stat="nuget:SourceDocParser">7.3k</b></span></li></ul></a>
<a class="gw-card" href="https://github.com/reactivemarbles/PropertyChanged"><img class="gw-project-logo" src="/images/projects/reactivemarbles-propertychanged.png" alt="" width="40" height="40" loading="lazy"><h3>ReactiveMarbles.PropertyChanged</h3><p>Observables for property changed events, with no expression-tree cost.</p><ul class="gw-pills"><li><span class="gw-pill"><i class="gw-glyph">:material-download:</i><b data-stat="nuget:ReactiveMarbles.PropertyChanged">111k</b></span></li></ul></a>
</div>

## Releases and code signing

<div class="gw-cards gw-cards--three">
<a class="gw-card" href="https://github.com/glennawatson/SafeSign"><img class="gw-project-logo" src="/images/projects/safesign.png" alt="" width="40" height="40" loading="lazy"><h3>SafeSign</h3><p>A cross-platform code signing CLI and libraries with cloud KMS and HSM providers, shipped as Native AOT binaries.</p><ul class="gw-pills"><li><span class="gw-pill">Native AOT</span></li></ul></a>
<a class="gw-card" href="https://github.com/glennawatson/GitSMimeSign"><span class="gw-icon"><i class="gw-glyph">:material-key:</i></span><h3>GitSMimeSign</h3><p>Sign Git commits with an X.509 certificate.</p><ul class="gw-pills"><li><span class="gw-pill"><i class="gw-glyph">:material-download:</i><b data-stat="nuget:GitSMimeSign">11.6k</b></span></li></ul></a>
<a class="gw-card" href="https://github.com/glennawatson/GitReleaseNoteGenerator"><span class="gw-icon"><i class="gw-glyph">:material-flag:</i></span><h3>GitReleaseNoteGenerator</h3><p>Release notes from Git history, with Nerdbank.GitVersioning support.</p></a>
</div>

## Documents and media

<div class="gw-cards gw-cards--three">
<a class="gw-card" href="https://github.com/glennawatson/HyperPDF"><img class="gw-project-logo" src="/images/projects/hyperpdf.png" alt="" width="40" height="40" loading="lazy"><h3>HyperPDF</h3><p>A calm PDF viewer for Linux, Windows and macOS, designed for people with ADHD or autism and for low vision.</p></a>
<a class="gw-card" href="https://github.com/glennawatson/HyperPDFLibrary"><img class="gw-project-logo" src="/images/projects/hyperpdflibrary.png" alt="" width="40" height="40" loading="lazy"><h3>HyperPdfLibrary</h3><p>A managed PDF engine for .NET that reads, searches, annotates and renders PDF files. Trim and Native AOT safe.</p><ul class="gw-pills"><li><span class="gw-pill">Native AOT</span></li></ul></a>
<a class="gw-card" href="https://github.com/glennawatson/HyperCodecs"><img class="gw-project-logo" src="/images/projects/hypercodecs.png" alt="" width="40" height="40" loading="lazy"><h3>HyperCodecs</h3><p>Managed C# audio and video decoders, including AAC, MP3, FLAC, Opus, H.264 and H.265, with no native libraries.</p><ul class="gw-pills"><li><span class="gw-pill">No native code</span></li></ul></a>
</div>

## AI and agents

<div class="gw-cards gw-cards--three">
<a class="gw-card" href="https://github.com/glennawatson/CSharpAgentSkills"><span class="gw-icon"><i class="gw-glyph">:material-robot:</i></span><h3>CSharpAgentSkills</h3><p>Agent skills for C# and .NET: performance, async, TUnit, Roslyn analysis and rewriting, and verification.</p></a>
<a class="gw-card" href="https://github.com/glennawatson/dotnet-mtp-coverage-mcp"><span class="gw-icon"><i class="gw-glyph">:material-power-plug:</i></span><h3>dotnet-mtp-coverage-mcp</h3><p>An MCP server that lets agents analyse code coverage from Microsoft.Testing.Platform test projects.</p></a>
<a class="gw-card" href="https://github.com/glennawatson/ClaudeConverter"><span class="gw-icon"><i class="gw-glyph">:material-sync:</i></span><h3>ClaudeConverter</h3><p>A Native AOT compatibility layer that runs coding agents on other model providers.</p></a>
</div>
