// Copyright (c) Glenn Watson. All rights reserved.
// Glenn Watson licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Buffers;
using System.Text;
using System.Threading.Tasks;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace GlennWatson.Website.Tests;

/// <summary>Tests the head script that applies the colour scheme before the first paint.</summary>
public class ColorSchemeHeadScriptTests
{
    /// <summary>The script sets the stored scheme on the root element and falls back to the dark scheme.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Test]
    public async Task WriteHeadExtra_WritesSchemeScript()
    {
        ArrayBufferWriter<byte> writer = new();

        new ColorSchemeHeadScript().WriteHeadExtra(writer);

        var script = Encoding.UTF8.GetString(writer.WrittenSpan);
        await Assert.That(script).StartsWith("<script");
        await Assert.That(script).Contains("data-gw-scheme");
        await Assert.That(script).Contains("var s=\"slate\"");
    }

    /// <summary>The plugin reports its name.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Test]
    public async Task Name_IsColorSchemeHeadScript()
    {
        var name = Encoding.UTF8.GetString(new ColorSchemeHeadScript().Name);

        await Assert.That(name).IsEqualTo("color-scheme-head-script");
    }
}
