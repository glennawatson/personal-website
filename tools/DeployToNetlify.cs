#!/usr/bin/env -S dotnet run --file
#:property TargetFramework=net11.0

// Copyright (c) Glenn Watson. All rights reserved.
// Glenn Watson licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

// Uploads the built site to Netlify as a zip deploy and waits until it is live.
// Usage: dotnet run --file tools/DeployToNetlify.cs -- <site folder>
// Reads NETLIFY_SITE_ID and NETLIFY_DEPLOY_KEY from the environment.
using System;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

const int TimeoutMinutes = 10;
const int PollSeconds = 5;

if (args is not [var siteFolder])
{
    Console.Error.WriteLine("Usage: DeployToNetlify.cs <site folder>");
    return 2;
}

var siteId = Environment.GetEnvironmentVariable("NETLIFY_SITE_ID");
var token = Environment.GetEnvironmentVariable("NETLIFY_DEPLOY_KEY");
if (string.IsNullOrWhiteSpace(siteId) || string.IsNullOrWhiteSpace(token))
{
    Console.Error.WriteLine("NETLIFY_SITE_ID and NETLIFY_DEPLOY_KEY must be set.");
    return 2;
}

if (!File.Exists(Path.Combine(siteFolder, "index.html")))
{
    Console.Error.WriteLine($"'{siteFolder}' has no index.html. Build the site first.");
    return 2;
}

using var cancellation = new CancellationTokenSource(TimeSpan.FromMinutes(TimeoutMinutes));
var cancellationToken = cancellation.Token;

var zipPath = Path.Combine(Path.GetTempPath(), $"netlify-site-{Environment.ProcessId}.zip");
try
{
    // The build writes its incremental-render manifest into the output; it is not part of the site.
    await using (var zipStream = File.Create(zipPath))
    await using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create))
    {
        foreach (var file in Directory.EnumerateFiles(siteFolder, "*", SearchOption.AllDirectories))
        {
            var entryName = Path.GetRelativePath(siteFolder, file).Replace('\\', '/');
            if (entryName.StartsWith(".nustreamdocs", StringComparison.Ordinal))
            {
                continue;
            }

            await archive.CreateEntryFromFileAsync(file, entryName, CompressionLevel.Optimal, cancellationToken);
        }
    }

    using var http = new HttpClient { BaseAddress = new Uri("https://api.netlify.com/api/v1/") };
    http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    http.DefaultRequestHeaders.UserAgent.ParseAdd("personal-website-deploy");

    await using var upload = File.OpenRead(zipPath);
    using var body = new StreamContent(upload);
    body.Headers.ContentType = new MediaTypeHeaderValue("application/zip");

    using var created = await http.PostAsync($"sites/{siteId}/deploys", body, cancellationToken);
    var createdJson = await created.Content.ReadAsStringAsync(cancellationToken);
    if (!created.IsSuccessStatusCode)
    {
        Console.Error.WriteLine($"Netlify rejected the deploy: {(int)created.StatusCode} {createdJson}");
        return 1;
    }

    var deployId = JsonDocument.Parse(createdJson).RootElement.GetProperty("id").GetString();
    Console.WriteLine($"Uploaded deploy {deployId}; waiting for Netlify to publish it.");

    using var timer = new PeriodicTimer(TimeSpan.FromSeconds(PollSeconds));
    while (await timer.WaitForNextTickAsync(cancellationToken))
    {
        using var status = await http.GetAsync($"deploys/{deployId}", cancellationToken);
        using var json = JsonDocument.Parse(await status.Content.ReadAsStringAsync(cancellationToken));
        var state = json.RootElement.GetProperty("state").GetString();
        switch (state)
        {
            case "ready":
                Console.WriteLine($"Deploy {deployId} is live at {json.RootElement.GetProperty("ssl_url").GetString()}.");
                return 0;
            case "error":
                var message = json.RootElement.TryGetProperty("error_message", out var error) ? error.GetString() : "no message";
                Console.Error.WriteLine($"Deploy {deployId} failed: {message}");
                return 1;
        }
    }

    return 1;
}
catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
{
    Console.Error.WriteLine($"The deploy did not finish within {TimeoutMinutes} minutes.");
    return 1;
}
finally
{
    File.Delete(zipPath);
}
