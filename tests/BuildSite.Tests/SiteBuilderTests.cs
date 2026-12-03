// Copyright (c) Glenn Watson. All rights reserved.
// Glenn Watson licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace GlennWatson.Website.Tests;

/// <summary>Runs the site builder's verbs against the real pages.</summary>
public class SiteBuilderTests
{
    /// <summary>A strict build of the real pages succeeds and writes the home page with its header logo and analytics beacon.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [Test]
    [NotInParallel(nameof(Environment.ExitCode))]
    public async Task InvokeAsync_BuildStrict_WritesHomePage(CancellationToken cancellationToken)
    {
        var output = Directory.CreateTempSubdirectory("glennwatson-site-");
        try
        {
            var exitCode = await SiteBuilder.InvokeAsync(["build", "--strict", "--output", output.FullName]);

            await Assert.That(exitCode).IsEqualTo(0);
            var home = await File.ReadAllTextAsync(Path.Combine(output.FullName, "index.html"), cancellationToken);
            await Assert.That(home).Contains("width=\"460\" height=\"460\"");
            await Assert.That(home).Contains("static.cloudflareinsights.com/beacon.min.js");
        }
        finally
        {
            // A failed strict check sets the process exit code, which would otherwise fail the whole test run.
            Environment.ExitCode = 0;
            output.Delete(recursive: true);
        }
    }

    /// <summary>An unknown verb is rejected with a non-zero exit code.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Test]
    public async Task InvokeAsync_UnknownVerb_ReturnsError()
    {
        var exitCode = await SiteBuilder.InvokeAsync(["publish"]);

        await Assert.That(exitCode).IsNotEqualTo(0);
    }
}
