// Copyright (c) Glenn Watson. All rights reserved.
// Glenn Watson licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace GlennWatson.Website;

/// <summary>One package in NuGet search results.</summary>
/// <param name="Id">Package ID.</param>
/// <param name="TotalDownloads">Downloads of every version.</param>
internal sealed record NuGetSearchPackage(string Id, long TotalDownloads);
