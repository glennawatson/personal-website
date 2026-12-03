#!/usr/bin/env -S dotnet run --file
#:property TargetFramework=net11.0
#:property ImplicitUsings=disable
#:property GenerateDocumentationFile=true
#:property TreatWarningsAsErrors=true
#:property PublishAot=false
#:include SiteBuilder.cs
#:include ColorSchemeHeadScript.cs
#:package System.CommandLine
#:package Microsoft.Extensions.Logging.Console
#:package NuStreamDocs
#:package NuStreamDocs.Analytics
#:package NuStreamDocs.Audit
#:package NuStreamDocs.Blog
#:package NuStreamDocs.Components
#:package NuStreamDocs.Csp
#:package NuStreamDocs.ExternalLinks
#:package NuStreamDocs.Feed
#:package NuStreamDocs.Images
#:package NuStreamDocs.Highlight
#:package NuStreamDocs.Icons.MaterialDesign
#:package NuStreamDocs.Lightbox
#:package NuStreamDocs.LinkValidator
#:package NuStreamDocs.MarkdownExtensions
#:package NuStreamDocs.Nav
#:package NuStreamDocs.Optimize
#:package NuStreamDocs.Privacy
#:package NuStreamDocs.ReadingTime
#:package NuStreamDocs.Serve
#:package NuStreamDocs.Sitemap
#:package NuStreamDocs.SmartSymbols
#:package NuStreamDocs.Social
#:package NuStreamDocs.TableSort
#:package NuStreamDocs.Theme.Material3
#:package NuStreamDocs.Toc

// Copyright (c) Glenn Watson. All rights reserved.
// Glenn Watson licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

// Builds and previews glennwatson.net. Run from the repository root:
//   dotnet run --file build/BuildSite.cs -- build
//   dotnet run --file build/BuildSite.cs -- build --strict
//   dotnet run --file build/BuildSite.cs -- serve --port 8000
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace GlennWatson.Website;

/// <summary>Entry point for the glennwatson.net site builder.</summary>
internal static class BuildSite
{
    /// <summary>Entry point: parses the verb and runs it.</summary>
    /// <param name="args">Process arguments.</param>
    /// <returns>Process exit code.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task<int> Main(string[] args) => SiteBuilder.InvokeAsync(args);
}
