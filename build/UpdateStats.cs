#!/usr/bin/env -S dotnet run --file
#:property TargetFramework=net11.0
#:property ImplicitUsings=disable
#:property GenerateDocumentationFile=true
#:property TreatWarningsAsErrors=true
#:property PublishAot=false
#:include Stats/*.cs
#:package Refit

// Copyright (c) Glenn Watson. All rights reserved.
// Glenn Watson licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

// Refreshes the NuGet download and GitHub star counts in the site's pages. Run from the repository root:
//   dotnet run --file build/UpdateStats.cs
// Each count is the text of an element marked data-stat="<key>". Keys:
//   nuget:<id>[+<id>...]     total downloads of one package, or of several added together
//   nuget-total              downloads of every package the owners below own, rounded down, as "570M+"
//   nuget-total-words        the same total in words, as "570 million"
//   nuget-packages:<owner>   number of packages a NuGet profile owns
//   stars:<owner>/<repo>     stars on one GitHub repository
//   stars-total:<org>        stars across every repository in a GitHub organization
// GITHUB_TOKEN, when set, raises the GitHub API rate limit.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Refit;

namespace GlennWatson.Website;

/// <summary>Refreshes the download and star counts marked with <c>data-stat</c> in the site's pages.</summary>
internal static class UpdateStats
{
    /// <summary>Folder holding the pages.</summary>
    private const string DocsFolder = "docs";

    /// <summary>Attribute that marks an element whose text is a count.</summary>
    private const string StatAttribute = "data-stat=\"";

    /// <summary>NuGet profiles whose packages make up the download total.</summary>
    private const string TotalOwners = "owner:glennawatson owner:reactiveui";

    /// <summary>NuGet's service index type for the search service.</summary>
    private const string SearchServiceType = "SearchQueryService";

    /// <summary>SemVer level that includes SemVer 2 packages in NuGet search.</summary>
    private const string SemVerLevel = "2.0.0";

    /// <summary>Largest page NuGet search returns.</summary>
    private const int NuGetPageSize = 1000;

    /// <summary>Largest page the GitHub API returns.</summary>
    private const int GitHubPageSize = 100;

    /// <summary>Downloads the headline total is rounded down to.</summary>
    private const long TotalStep = 10_000_000;

    /// <summary>One thousand.</summary>
    private const double Thousand = 1_000;

    /// <summary>One million.</summary>
    private const double Million = 1_000_000;

    /// <summary>Counts at or above this show as whole thousands.</summary>
    private const double WholeThousands = 100_000;

    /// <summary>NuGet's API host.</summary>
    private const string NuGetApi = "https://api.nuget.org";

    /// <summary>GitHub's API host.</summary>
    private const string GitHubApi = "https://api.github.com";

    /// <summary>Longest the whole refresh may take, including retry waits.</summary>
    private static readonly TimeSpan Timeout = TimeSpan.FromMinutes(10);

    /// <summary>Entry point.</summary>
    /// <returns>Process exit code.</returns>
    internal static async Task<int> Main()
    {
        using CancellationTokenSource cancellation = new(Timeout);
        var cancellationToken = cancellation.Token;
        var pages = Directory.GetFiles(DocsFolder, "*.md", SearchOption.AllDirectories);
        HashSet<string> keys = [with(StringComparer.Ordinal)];
        foreach (var page in pages)
        {
            CollectKeys(await File.ReadAllTextAsync(page, cancellationToken).ConfigureAwait(false), keys);
        }

        RefitSettings nugetSettings = new() { HttpMessageHandlerFactory = static () => CreateRetryHandler(RetryDelayProviders.RetryAfter) };
        var index = await RestService.ForGenerated<INuGetServiceIndexApi>(NuGetApi, StatsJsonContext.Default, nugetSettings).GetIndexAsync(cancellationToken).ConfigureAwait(false);

        // The search URL comes whole from the service index, so the method path is empty and resolves the RFC 3986 way.
        RefitSettings searchSettings = new() { HttpMessageHandlerFactory = static () => CreateRetryHandler(RetryDelayProviders.RetryAfter), UrlResolution = UrlResolutionMode.Rfc3986 };
        RefitSettings githubSettings = new()
        {
            HttpMessageHandlerFactory = static () => CreateRetryHandler(RetryDelayProviders.GitHub),
            AuthorizationHeaderValueGetter = static (_, _) => ValueTask.FromResult(Environment.GetEnvironmentVariable("GITHUB_TOKEN") ?? string.Empty),
        };
        StatsSources sources = new(
            RestService.ForGenerated<INuGetSearchApi>(FindSearchUrl(index), StatsJsonContext.Default, searchSettings),
            RestService.ForGenerated<IGitHubApi>(GitHubApi, StatsJsonContext.Default, githubSettings));
        Dictionary<string, string> values = [with(keys.Count, StringComparer.Ordinal)];
        foreach (var key in keys)
        {
            values[key] = await ResolveAsync(sources, key, cancellationToken).ConfigureAwait(false);
            Console.WriteLine($"{key} = {values[key]}");
        }

        foreach (var page in pages)
        {
            var text = await File.ReadAllTextAsync(page, cancellationToken).ConfigureAwait(false);
            var updated = ReplaceValues(text, values);
            if (string.Equals(text, updated, StringComparison.Ordinal))
            {
                continue;
            }

            await File.WriteAllTextAsync(page, updated, cancellationToken).ConfigureAwait(false);
            Console.WriteLine($"Updated {page}");
        }

        return 0;
    }

    /// <summary>Creates Refit's retry handler, reading the service's retry hints with the given reader.</summary>
    /// <param name="delayProvider">One of Refit's <see cref="RetryDelayProviders"/>.</param>
    /// <returns>The handler.</returns>
    private static HttpRetryHandler CreateRetryHandler(Func<HttpResponseMessage, DateTimeOffset, CancellationToken, TimeSpan?> delayProvider) =>
        new(new() { DelayProvider = delayProvider }) { InnerHandler = new HttpClientHandler() };

    /// <summary>Finds the search service in NuGet's service index.</summary>
    /// <param name="index">The service index.</param>
    /// <returns>The search URL.</returns>
    /// <exception cref="InvalidOperationException">When the service index lists no search service.</exception>
    private static string FindSearchUrl(NuGetServiceIndex index)
    {
        foreach (var resource in index.Resources)
        {
            if (string.Equals(resource.Type, SearchServiceType, StringComparison.Ordinal))
            {
                return resource.Id;
            }
        }

        throw new InvalidOperationException("NuGet's service index lists no search service.");
    }

    /// <summary>Adds every <c>data-stat</c> key in a page to the set.</summary>
    /// <param name="text">Page text.</param>
    /// <param name="keys">Keys found so far.</param>
    private static void CollectKeys(string text, HashSet<string> keys)
    {
        var index = text.IndexOf(StatAttribute, StringComparison.Ordinal);
        while (index >= 0)
        {
            var start = index + StatAttribute.Length;
            var end = text.IndexOf('"', start);
            _ = keys.Add(text[start..end]);
            index = text.IndexOf(StatAttribute, end, StringComparison.Ordinal);
        }
    }

    /// <summary>Replaces the text of every marked element with its new value.</summary>
    /// <param name="text">Page text.</param>
    /// <param name="values">New value for each key.</param>
    /// <returns>The page text with the values replaced.</returns>
    private static string ReplaceValues(string text, Dictionary<string, string> values)
    {
        var result = new StringBuilder(text.Length);
        var position = 0;
        var index = text.IndexOf(StatAttribute, StringComparison.Ordinal);
        while (index >= 0)
        {
            var keyStart = index + StatAttribute.Length;
            var keyEnd = text.IndexOf('"', keyStart);
            var valueStart = text.IndexOf('>', keyEnd) + 1;
            var valueEnd = text.IndexOf('<', valueStart);
            _ = result.Append(text, position, valueStart - position).Append(values[text[keyStart..keyEnd]]);
            position = valueEnd;
            index = text.IndexOf(StatAttribute, valueEnd, StringComparison.Ordinal);
        }

        return result.Append(text, position, text.Length - position).ToString();
    }

    /// <summary>Works out the value for one key.</summary>
    /// <param name="sources">The NuGet and GitHub clients.</param>
    /// <param name="key">The key.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The text to show.</returns>
    /// <exception cref="InvalidOperationException">When the key is not one this program knows.</exception>
    private static async Task<string> ResolveAsync(StatsSources sources, string key, CancellationToken cancellationToken)
    {
        var colon = key.IndexOf(':', StringComparison.Ordinal);
        var kind = colon < 0 ? key : key[..colon];
        var argument = colon < 0 ? string.Empty : key[(colon + 1)..];
        return kind switch
        {
            "nuget" => FormatCount(await SumPackageDownloadsAsync(sources.NuGet, argument.Split('+'), cancellationToken).ConfigureAwait(false)),
            "nuget-total" => FormatTotal(await SearchNuGetAsync(sources.NuGet, TotalOwners, cancellationToken).ConfigureAwait(false)).Compact,
            "nuget-total-words" => FormatTotal(await SearchNuGetAsync(sources.NuGet, TotalOwners, cancellationToken).ConfigureAwait(false)).Words,
            "nuget-packages" => (await SearchNuGetAsync(sources.NuGet, $"owner:{argument}", cancellationToken).ConfigureAwait(false)).Packages.ToString(CultureInfo.InvariantCulture),
            "stars" => FormatCount(await GetRepositoryStarsAsync(sources.GitHub, argument, cancellationToken).ConfigureAwait(false)),
            "stars-total" => FormatCount(await GetOrganizationStarsAsync(sources.GitHub, argument, cancellationToken).ConfigureAwait(false)),
            _ => throw new InvalidOperationException($"Unknown data-stat key '{key}'."),
        };
    }

    /// <summary>Adds up the total downloads of the named packages.</summary>
    /// <param name="nuget">NuGet search client.</param>
    /// <param name="ids">Package IDs.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The total downloads.</returns>
    /// <exception cref="InvalidOperationException">When NuGet has no package with one of the IDs.</exception>
    private static async Task<long> SumPackageDownloadsAsync(INuGetSearchApi nuget, string[] ids, CancellationToken cancellationToken)
    {
        long total = 0;
        foreach (var id in ids)
        {
            var result = await SearchNuGetAsync(nuget, $"packageid:{id}", cancellationToken).ConfigureAwait(false);
            if (result.Packages is 0)
            {
                throw new InvalidOperationException($"NuGet has no package '{id}'.");
            }

            total += result.Downloads;
        }

        return total;
    }

    /// <summary>Runs a NuGet search and adds up every page of results.</summary>
    /// <param name="nuget">NuGet search client.</param>
    /// <param name="query">Search query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The number of packages found and their total downloads.</returns>
    private static async Task<(long Packages, long Downloads)> SearchNuGetAsync(INuGetSearchApi nuget, string query, CancellationToken cancellationToken)
    {
        long packages = 0;
        long downloads = 0;
        var skip = 0;
        do
        {
            var page = await nuget.SearchAsync(query, skip, NuGetPageSize, prerelease: true, SemVerLevel, cancellationToken).ConfigureAwait(false);
            packages = page.TotalHits;
            foreach (var package in page.Data)
            {
                downloads += package.TotalDownloads;
            }

            if (page.Data.Count is 0)
            {
                break;
            }

            skip += page.Data.Count;
        }
        while (skip < packages);

        return (packages, downloads);
    }

    /// <summary>Gets the star count of one repository.</summary>
    /// <param name="github">GitHub client.</param>
    /// <param name="repository">Repository as <c>owner/name</c>.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The star count.</returns>
    private static async Task<long> GetRepositoryStarsAsync(IGitHubApi github, string repository, CancellationToken cancellationToken)
    {
        var slash = repository.IndexOf('/', StringComparison.Ordinal);
        var result = await github.GetRepositoryAsync(repository[..slash], repository[(slash + 1)..], cancellationToken).ConfigureAwait(false);
        return result.StargazersCount;
    }

    /// <summary>Adds up the stars of every repository in an organization.</summary>
    /// <param name="github">GitHub client.</param>
    /// <param name="organization">Organization name.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The total stars.</returns>
    private static async Task<long> GetOrganizationStarsAsync(IGitHubApi github, string organization, CancellationToken cancellationToken)
    {
        long stars = 0;
        var page = 1;
        List<GitHubRepository> repositories;
        do
        {
            repositories = await github.GetOrganizationRepositoriesAsync(organization, GitHubPageSize, page, cancellationToken).ConfigureAwait(false);
            foreach (var repository in repositories)
            {
                stars += repository.StargazersCount;
            }

            page++;
        }
        while (repositories.Count == GitHubPageSize);

        return stars;
    }

    /// <summary>Formats a count the way the cards show it: 992, 7.3k, 17k, 863k, 6.9M.</summary>
    /// <param name="count">The count.</param>
    /// <returns>The short form.</returns>
    private static string FormatCount(long count) => count switch
    {
        < (long)Thousand => count.ToString(CultureInfo.InvariantCulture),
        < (long)WholeThousands => Shorten(count / Thousand, "k"),
        < (long)Million when Math.Round(count / Thousand) < Thousand => $"{Math.Round(count / Thousand).ToString(CultureInfo.InvariantCulture)}k",
        _ => Shorten(count / Million, "M"),
    };

    /// <summary>Rounds to one decimal place and drops a trailing <c>.0</c>.</summary>
    /// <param name="value">Value in thousands or millions.</param>
    /// <param name="suffix">The unit letter.</param>
    /// <returns>The short form.</returns>
    private static string Shorten(double value, string suffix) =>
        Math.Round(value, 1, MidpointRounding.AwayFromZero).ToString("0.#", CultureInfo.InvariantCulture) + suffix;

    /// <summary>Rounds a download total down to the nearest ten million.</summary>
    /// <param name="search">The total search result.</param>
    /// <returns>The total as <c>570M+</c> and as <c>570 million</c>.</returns>
    private static (string Compact, string Words) FormatTotal((long Packages, long Downloads) search)
    {
        var millions = (search.Downloads / TotalStep * TotalStep / (long)Million).ToString(CultureInfo.InvariantCulture);
        return ($"{millions}M+", $"{millions} million");
    }
}
