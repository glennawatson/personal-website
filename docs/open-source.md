---
title: Open source
description: The open-source .NET libraries and tools Glenn Watson leads and maintains, from ReactiveUI and Refit to Roslyn analyzers, code signing and agent tooling.
hide:
  - navigation
---

# Open source

<p class="gw-lede">Packages I maintain have been downloaded more than 550 million times on NuGet. I lead the ReactiveUI family and build tools that make .NET code faster, safer and easier to ship. If my work helps you or your team, please consider <a href="https://github.com/sponsors/glennawatson">sponsoring me on GitHub</a>.</p>

## ReactiveUI family

I have led ReactiveUI since 2018. I run the releases, the shared build system and each move to a new .NET version.

<div class="gw-cards">
<a class="gw-card" href="https://github.com/reactiveui/ReactiveUI"><span class="gw-icon">Rx</span><h3>ReactiveUI</h3><p>Composable, cross-platform MVVM inspired by functional reactive programming.</p></a>
<a class="gw-card" href="https://github.com/reactiveui/refit"><span class="gw-icon">&#x21C4;</span><h3>Refit</h3><p>Type-safe REST: turns a REST API into a C# interface and generates the HttpClient code.</p></a>
<a class="gw-card" href="https://github.com/reactiveui/splat"><span class="gw-icon">S</span><h3>Splat</h3><p>Service location, logging and cross-platform building blocks.</p></a>
<a class="gw-card" href="https://github.com/reactiveui/Akavache"><span class="gw-icon">A</span><h3>Akavache</h3><p>An async, persistent key-value store on SQLite.</p></a>
<a class="gw-card" href="https://github.com/reactiveui/Primitives"><span class="gw-icon">P</span><h3>Primitives</h3><p>An allocation-conscious reactive library on <code>IObservable&lt;T&gt;</code>, built for trimming and Native AOT. Includes ObservableEvents, which exposes .NET events as observables generated at compile time.</p></a>
<a class="gw-card" href="https://github.com/reactiveui/ReactiveUI.SourceGenerators"><span class="gw-icon">{ }</span><h3>ReactiveUI.SourceGenerators</h3><p>Generates reactive properties, commands and views, plus compile-time bindings with no expression trees.</p></a>
<a class="gw-card" href="https://github.com/reactiveui/ReactiveUI.Validation"><span class="gw-icon">&#x2713;</span><h3>ReactiveUI.Validation</h3><p>Validation helpers for ReactiveUI apps.</p></a>
<a class="gw-card" href="https://github.com/reactiveui/Splat.DI.SourceGenerator"><span class="gw-icon">DI</span><h3>Splat.DI.SourceGenerator</h3><p>Dependency injection registrations for Splat, generated at compile time.</p></a>
</div>

## Code quality and documentation

<div class="gw-cards">
<a class="gw-card" href="https://github.com/glennawatson/RoslynCommonAnalyzers"><span class="gw-icon">{ }</span><h3>RoslynCommonAnalyzers</h3><p>Fast Roslyn analyzers and code fixes: StyleSharp, PerformanceSharp and SecuritySharp.</p></a>
<a class="gw-card" href="https://github.com/glennawatson/PublicApiRoslynGenerator"><span class="gw-icon">API</span><h3>PublicApiSharp</h3><p>Keeps text baselines of a library's public API and fails the build when the API changes.</p></a>
<a class="gw-card" href="https://github.com/glennawatson/NuStreamDocs"><span class="gw-icon">&#x25A4;</span><h3>NuStreamDocs</h3><p>A fast, MkDocs-compatible documentation site generator written in C#. This site is built with it.</p></a>
<a class="gw-card" href="https://github.com/glennawatson/SourceDocParserLib"><span class="gw-icon">MD</span><h3>SourceDocParserLib</h3><p>Generates Markdown API reference pages from C# assemblies.</p></a>
</div>

## Releases and code signing

<div class="gw-cards">
<a class="gw-card" href="https://github.com/glennawatson/SafeSign"><span class="gw-icon">&#x1F512;&#xFE0E;</span><h3>SafeSign</h3><p>A cross-platform code signing CLI and libraries with cloud KMS and HSM providers, shipped as Native AOT binaries.</p></a>
<a class="gw-card" href="https://github.com/glennawatson/GitReleaseNoteGenerator"><span class="gw-icon">&#x2691;</span><h3>GitReleaseNoteGenerator</h3><p>Release notes from Git history, with Nerdbank.GitVersioning support.</p></a>
</div>

## Documents and media

<div class="gw-cards">
<a class="gw-card" href="https://github.com/glennawatson/HyperPDF"><span class="gw-icon">PDF</span><h3>HyperPDF</h3><p>A calm PDF viewer for Linux, Windows and macOS, designed for people with ADHD or autism and for low vision.</p></a>
<a class="gw-card" href="https://github.com/glennawatson/HyperPDFLibrary"><span class="gw-icon">PDF</span><h3>HyperPdfLibrary</h3><p>A managed PDF engine for .NET that reads, searches, annotates and renders PDF files. Trim and Native AOT safe.</p></a>
<a class="gw-card" href="https://github.com/glennawatson/HyperCodecs"><span class="gw-icon">&#x25B6;</span><h3>HyperCodecs</h3><p>Managed C# audio and video decoders, including AAC, MP3, FLAC, Opus, H.264 and H.265, with no native libraries.</p></a>
</div>

## AI and agents

<div class="gw-cards">
<a class="gw-card" href="https://github.com/glennawatson/CSharpAgentSkills"><span class="gw-icon">AI</span><h3>CSharpAgentSkills</h3><p>Agent skills for C# and .NET: performance, async, TUnit, Roslyn analysis and rewriting, and verification.</p></a>
<a class="gw-card" href="https://github.com/glennawatson/dotnet-mtp-coverage-mcp"><span class="gw-icon">MCP</span><h3>dotnet-mtp-coverage-mcp</h3><p>An MCP server that lets agents analyse code coverage from Microsoft.Testing.Platform test projects.</p></a>
<a class="gw-card" href="https://github.com/glennawatson/ClaudeConverter"><span class="gw-icon">&#x21BA;</span><h3>ClaudeConverter</h3><p>A Native AOT compatibility layer that runs coding agents on other model providers.</p></a>
</div>
