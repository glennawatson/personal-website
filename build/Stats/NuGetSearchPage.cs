// Copyright (c) Glenn Watson. All rights reserved.
// Glenn Watson licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;

namespace GlennWatson.Website;

/// <summary>One page of NuGet search results.</summary>
/// <param name="TotalHits">Packages that match the query, on every page.</param>
/// <param name="Data">The packages on this page.</param>
internal sealed record NuGetSearchPage(long TotalHits, List<NuGetSearchPackage> Data);
