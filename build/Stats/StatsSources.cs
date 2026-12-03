// Copyright (c) Glenn Watson. All rights reserved.
// Glenn Watson licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace GlennWatson.Website;

/// <summary>The generated Refit clients the stats come from.</summary>
/// <param name="NuGet">NuGet search client.</param>
/// <param name="GitHub">GitHub client.</param>
internal sealed record StatsSources(INuGetSearchApi NuGet, IGitHubApi GitHub);
