// Copyright (c) Glenn Watson. All rights reserved.
// Glenn Watson licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using NuStreamDocs.Plugins;

namespace GlennWatson.Website;

/// <summary>Adds the Cloudflare Web Analytics beacon to every page's head.</summary>
/// <remarks>
/// The zone's automatic install does not reach pages served by Cloudflare Pages from a direct upload, so the
/// site carries the beacon itself. The token identifies the glennwatson.net Web Analytics site and is public by design.
/// </remarks>
internal sealed class CloudflareWebAnalytics : IPlugin, IHeadExtraProvider
{
    /// <inheritdoc/>
    public ReadOnlySpan<byte> Name => "cloudflare-web-analytics"u8;

    /// <summary>Gets the beacon script tag.</summary>
    private static ReadOnlySpan<byte> Beacon =>
        "<script defer src=\"https://static.cloudflareinsights.com/beacon.min.js\" data-cf-beacon='{\"token\": \"fecee1ab74db4f9397c983f74a908387\"}'></script>\n"u8;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WriteHeadExtra(IBufferWriter<byte> writer) => writer.Write(Beacon);
}
