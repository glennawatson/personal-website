// Copyright (c) Glenn Watson. All rights reserved.
// Glenn Watson licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using NuStreamDocs.Plugins;

namespace GlennWatson.Website;

/// <summary>Adds an inline script to every page's head that applies the visitor's colour scheme before the first paint.</summary>
/// <remarks>
/// The theme template always renders <c>data-md-color-scheme="default"</c> on the body and only switches after its
/// deferred scripts run, so without this the page paints light and then fades to the dark brand scheme.
/// The script sets <c>data-gw-scheme</c> on the root element, which the brand stylesheet keys its colours on.
/// </remarks>
internal sealed class ColorSchemeHeadScript : IPlugin, IHeadExtraProvider
{
    /// <inheritdoc/>
    public ReadOnlySpan<byte> Name => "color-scheme-head-script"u8;

    /// <summary>Gets the inline script: the stored scheme, or dark when the visitor has not chosen one.</summary>
    private static ReadOnlySpan<byte> Script =>
        "<script data-cfasync=\"false\">(function(){var s=\"slate\";try{s=localStorage.getItem(\"md-color-scheme\")||s;}catch(e){}"u8
        + "document.documentElement.setAttribute(\"data-gw-scheme\",s);})();</script>\n"u8;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WriteHeadExtra(IBufferWriter<byte> writer) => writer.Write(Script);
}
