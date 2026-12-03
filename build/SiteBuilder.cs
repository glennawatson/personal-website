// Copyright (c) Glenn Watson. All rights reserved.
// Glenn Watson licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.CommandLine;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using NuStreamDocs.Analytics;
using NuStreamDocs.Audit;
using NuStreamDocs.Blog;
using NuStreamDocs.Building;
using NuStreamDocs.Common;
using NuStreamDocs.Components;
using NuStreamDocs.Csp;
using NuStreamDocs.ExternalLinks;
using NuStreamDocs.Feed;
using NuStreamDocs.Highlight;
using NuStreamDocs.Icons.MaterialDesign;
using NuStreamDocs.Images;
using NuStreamDocs.Lightbox;
using NuStreamDocs.LinkValidator;
using NuStreamDocs.Links;
using NuStreamDocs.MarkdownExtensions;
using NuStreamDocs.Nav;
using NuStreamDocs.Optimize;
using NuStreamDocs.Privacy;
using NuStreamDocs.ReadingTime;
using NuStreamDocs.Serve;
using NuStreamDocs.Sitemap;
using NuStreamDocs.SmartSymbols;
using NuStreamDocs.Social;
using NuStreamDocs.TableSort;
using NuStreamDocs.Theme.Material3;
using NuStreamDocs.Toc;

namespace GlennWatson.Website;

/// <summary>The build and serve verbs for glennwatson.net.</summary>
internal static class SiteBuilder
{
    /// <summary>Folder holding the Markdown pages and assets.</summary>
    private const string DocsFolder = "docs";

    /// <summary>Folder the rendered site is written to.</summary>
    private const string SiteFolder = "site";

    /// <summary>Folder under <see cref="DocsFolder"/> holding the articles.</summary>
    private const string PostsFolder = "posts";

    /// <summary>Default port for the preview server.</summary>
    private const int DefaultPort = 8000;

    /// <summary>The width and height in pixels of the square portrait used as the header logo; twice its displayed size for high-density screens.</summary>
    private const int LogoSize = 80;

    /// <summary>Gets the site and author name.</summary>
    private static ReadOnlySpan<byte> SiteName => "Glenn Watson"u8;

    /// <summary>Gets the public site address.</summary>
    private static ReadOnlySpan<byte> SiteUrl => "https://www.glennwatson.net"u8;

    /// <summary>Gets the Cloudflare Web Analytics beacon token. It identifies the site and is public by design.</summary>
    private static ReadOnlySpan<byte> CloudflareAnalyticsToken => "fecee1ab74db4f9397c983f74a908387"u8;

    /// <summary>Gets the footer shown on every page.</summary>
    private static ReadOnlySpan<byte> FooterHtml =>
        "<div class=\"gw-footer\"><span>© Glenn Watson · Built with <a href=\"https://github.com/glennawatson/NuStreamDocs\">NuStreamDocs</a></span>"u8
        + "<nav aria-label=\"Elsewhere\"><a href=\"https://www.linkedin.com/in/glennawatson/\">LinkedIn</a>"u8
        + "<a href=\"https://github.com/glennawatson\">GitHub</a><a href=\"https://www.nuget.org/profiles/glennawatson\">NuGet</a>"u8
        + "<a href=\"https://github.com/sponsors/glennawatson\">Sponsor</a><a href=\"/posts/feed.xml\">RSS</a></nav></div>"u8;

    /// <summary>Gets the absolute repository root.</summary>
    private static DirectoryPath RootDirectory { get; } = ResolveRoot();

    /// <summary>Parses the verb and runs it.</summary>
    /// <param name="args">Process arguments.</param>
    /// <returns>Process exit code.</returns>
    internal static Task<int> InvokeAsync(string[] args)
    {
        var portOption = new Option<int>("--port", "-p") { Description = "Port for the preview server.", DefaultValueFactory = static _ => DefaultPort };

        var strictOption = new Option<bool>("--strict") { Description = "Fail the build on any page audit finding as well as on a broken internal link." };

        var outputOption = new Option<DirectoryInfo?>("--output", "-o") { Description = "Folder to write the site to. Defaults to site/." };

        var build = new Command("build", "Build the site into site/.") { strictOption, outputOption };
        build.SetAction((parseResult, ct) => RunBuildAsync(parseResult.GetValue(strictOption), ResolveOutput(parseResult.GetValue(outputOption)), ct));

        var serve = new Command("serve", "Rebuild on change and serve the site locally.") { portOption };
        serve.SetAction((parseResult, ct) => RunServeAsync(parseResult.GetValue(portOption), ct));

        var root = new RootCommand("glennwatson.net site builder.") { build, serve };
        return root.Parse(args).InvokeAsync();
    }

    /// <summary>Builds the site once.</summary>
    /// <param name="strict">Whether page audit findings fail the build.</param>
    /// <param name="output">Folder the site is written to.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Process exit code.</returns>
    private static async Task<int> RunBuildAsync(bool strict, DirectoryPath output, CancellationToken cancellationToken)
    {
        using var loggerFactory = CreateLoggerFactory();
        var logger = loggerFactory.CreateLogger(typeof(SiteBuilder));
        var builder = ConfigureBuilder(logger, output);
        if (strict)
        {
            builder = builder.UseAudit(AuditOptions.Default.WithStrict(), logger);
        }

        await builder.BuildAsync(cancellationToken).ConfigureAwait(false);

        // The link validator and the audit report a strict failure through Environment.ExitCode, and the value
        // returned here replaces it, so pass it on.
        return Environment.ExitCode;
    }

    /// <summary>Rebuilds on change and serves the site.</summary>
    /// <param name="port">Port the preview server listens on.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Process exit code.</returns>
    private static async Task<int> RunServeAsync(int port, CancellationToken cancellationToken)
    {
        using var loggerFactory = CreateLoggerFactory();
        var logger = loggerFactory.CreateLogger(typeof(SiteBuilder));
        await ConfigureBuilder(logger, ResolveOutput(null))
            .WatchAndServeAsync(opts => opts with { Port = port }, logger, cancellationToken)
            .ConfigureAwait(false);
        return 0;
    }

    /// <summary>Creates the console logger used by the build.</summary>
    /// <returns>The logger factory.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ILoggerFactory CreateLoggerFactory() =>
        LoggerFactory.Create(static logging => logging.AddSimpleConsole(static opts => opts.SingleLine = true).SetMinimumLevel(LogLevel.Information));

    /// <summary>Resolves the repository root from <c>build/SiteBuilder.cs</c>.</summary>
    /// <param name="sourcePath">Compiler-supplied path of this file.</param>
    /// <returns>The repository root.</returns>
    private static DirectoryPath ResolveRoot([CallerFilePath] string sourcePath = "") =>
        (DirectoryPath)Path.GetFullPath("..", Path.GetDirectoryName(sourcePath)!);

    /// <summary>Resolves the folder the site is written to.</summary>
    /// <param name="output">The folder given on the command line, or <see langword="null"/> for the default.</param>
    /// <returns>The absolute output folder.</returns>
    private static DirectoryPath ResolveOutput(DirectoryInfo? output) =>
        output is null ? RootDirectory / SiteFolder : (DirectoryPath)output.FullName;

    /// <summary>Self-hosts the files the pages load from jsDelivr, the only CDN they use.</summary>
    /// <param name="options">The default privacy options.</param>
    /// <returns>The site's privacy options.</returns>
    /// <remarks>
    /// Naming the host leaves outbound links and the analytics beacon alone. The download cache lives outside site/,
    /// and the audit manifest is off, so neither is deployed.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static PrivacyOptions ConfigurePrivacy(PrivacyOptions options) =>
        options
            .AddHostsAllowed("cdn.jsdelivr.net"u8)
            .WithCacheDirectory(RootDirectory / ".cache" / "privacy")
            .WithAuditManifestPath(""u8);

    /// <summary>Limits each page to its own files, its hashed inline scripts and the Cloudflare analytics beacon.</summary>
    /// <param name="options">The default policy options.</param>
    /// <returns>The site's policy options.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static CspOptions ConfigureCsp(CspOptions options) =>
        options
            .AllowSource("script-src"u8, "https://static.cloudflareinsights.com"u8)
            .AllowSource("connect-src"u8, "'self'"u8)
            .AllowSource("connect-src"u8, "https://cloudflareinsights.com"u8);

    /// <summary>Configures the builder shared by the build and serve verbs.</summary>
    /// <param name="logger">Logger for the build, the preview server and the link validator.</param>
    /// <param name="output">Folder the site is written to.</param>
    /// <returns>The configured builder.</returns>
    private static DocBuilder ConfigureBuilder(ILogger logger, DirectoryPath output)
    {
        var docs = RootDirectory / DocsFolder;
        return new DocBuilder()
            .WithInput(docs.Value)
            .WithOutput(output.Value)
            .WithLogger(logger)
            .WithSiteName(SiteName)
            .WithSiteUrl(SiteUrl)
            .WithSiteAuthor(SiteName)
            .UseDirectoryUrls()
            .AddExtraCss((FilePath)(docs / "stylesheets" / "brand.css").Value)
            .AddExtraJs((FilePath)(docs / "javascripts" / "brand.js").Value)
            .UseMaterial3Theme(
                static opts => opts
                    .WithSiteName(SiteName)
                    .WithLogo("images/glenn-watson-80.webp"u8)
                    .WithLogoSize(LogoSize, LogoSize)
                    .WithSiteUrl(SiteUrl)
                    .WithRepoUrl("https://github.com/glennawatson"u8)
                    .WithFavicon("/favicon.ico"u8)
                    .WithCopyrightHtml(FooterHtml),
                new MdiIconResolver())
            .UsePlugin(new ColorSchemeHeadScript())
            .UseCloudflareWebAnalytics(CloudflareAnalyticsToken)
            .UseNav(static opts => (opts with { Tabs = true, Prune = true }).AddExcludes((GlobPattern)"404.md"))
            .UseToc()
            .UseHighlight(HighlightOptions.Default with { CopyButton = true })
            .UseImages(static opts => opts.WithEagerFirstImages(1))
            .UseLightbox()
            .UseExternalLinks()
            .UseSmartSymbols()
            .UseCommonMarkdownExtensions()
            .UseComponents()
            .UseReadingTime()
            .UseTableSort()
            .UseMarkdownLinks()
            .UseSitemap()
            .UseSocial()
            .UseWyamBlog(new((PathSegment)PostsFolder, "Writing"u8.ToArray()))
            .UseFeed(new(
                [.. SiteUrl],
                [.. SiteName],
                [.. "Articles on .NET, open source, code signing and engineering."u8],
                (PathSegment)PostsFolder))
            .UsePrivacy(ConfigurePrivacy)
            .UseCsp(ConfigureCsp)
            .UseHtmlMinify()
            .UseAssetMinify()
            .UseLinkValidator(LinkValidatorOptions.Default with { StrictInternal = true }, logger);
    }
}
