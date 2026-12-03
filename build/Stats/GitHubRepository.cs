// Copyright (c) Glenn Watson. All rights reserved.
// Glenn Watson licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.Json.Serialization;

namespace GlennWatson.Website;

/// <summary>A GitHub repository.</summary>
/// <param name="StargazersCount">Stars on the repository.</param>
internal sealed record GitHubRepository([property: JsonPropertyName("stargazers_count")] long StargazersCount);
