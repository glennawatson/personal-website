// Copyright (c) Glenn Watson. All rights reserved.
// Glenn Watson licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Threading;
using System.Threading.Tasks;
using Refit;

namespace GlennWatson.Website;

/// <summary>NuGet's V3 service index.</summary>
internal interface INuGetServiceIndexApi
{
    /// <summary>Gets the service index.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The service index.</returns>
    [Get("/v3/index.json")]
    Task<NuGetServiceIndex> GetIndexAsync(CancellationToken cancellationToken);
}
