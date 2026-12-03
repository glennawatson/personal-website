// Copyright (c) Glenn Watson. All rights reserved.
// Glenn Watson licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;

namespace GlennWatson.Website;

/// <summary>NuGet's V3 service index.</summary>
/// <param name="Resources">The services NuGet offers.</param>
internal sealed record NuGetServiceIndex(List<NuGetServiceResource> Resources);
