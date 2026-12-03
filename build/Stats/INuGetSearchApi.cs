// Copyright (c) Glenn Watson. All rights reserved.
// Glenn Watson licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Threading;
using System.Threading.Tasks;
using Refit;

namespace GlennWatson.Website;

/// <summary>NuGet's search service. The client's base address is the search URL from the service index.</summary>
internal interface INuGetSearchApi
{
    /// <summary>Runs a search.</summary>
    /// <param name="q">Search query.</param>
    /// <param name="skip">Results to skip.</param>
    /// <param name="take">Results to return.</param>
    /// <param name="prerelease">Whether to include prerelease packages.</param>
    /// <param name="semVerLevel">SemVer level, 2.0.0 to include SemVer 2 packages.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>One page of results.</returns>
    [Get("")]
    Task<NuGetSearchPage> SearchAsync(string q, int skip, int take, bool prerelease, string semVerLevel, CancellationToken cancellationToken);
}
