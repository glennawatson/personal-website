// Copyright (c) Glenn Watson. All rights reserved.
// Glenn Watson licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.Json.Serialization;

namespace GlennWatson.Website;

/// <summary>One service in NuGet's service index.</summary>
/// <param name="Id">The service URL.</param>
/// <param name="Type">The service type.</param>
internal sealed record NuGetServiceResource([property: JsonPropertyName("@id")] string Id, [property: JsonPropertyName("@type")] string Type);
