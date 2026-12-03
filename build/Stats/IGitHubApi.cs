// Copyright (c) Glenn Watson. All rights reserved.
// Glenn Watson licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Refit;

namespace GlennWatson.Website;

/// <summary>The parts of GitHub's REST API the stats need.</summary>
[Headers("Accept: application/vnd.github+json", "X-GitHub-Api-Version: 2022-11-28", "User-Agent: glennwatson-net-stats", "Authorization: Bearer")]
internal interface IGitHubApi
{
    /// <summary>Gets one repository.</summary>
    /// <param name="owner">Repository owner.</param>
    /// <param name="repository">Repository name.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The repository.</returns>
    [Get("/repos/{owner}/{repository}")]
    Task<GitHubRepository> GetRepositoryAsync(string owner, string repository, CancellationToken cancellationToken);

    /// <summary>Lists one page of an organization's repositories.</summary>
    /// <param name="organization">Organization name.</param>
    /// <param name="perPage">Repositories per page.</param>
    /// <param name="page">Page number, from 1.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The repositories on the page.</returns>
    [Get("/orgs/{organization}/repos")]
    Task<List<GitHubRepository>> GetOrganizationRepositoriesAsync(string organization, [AliasAs("per_page")] int perPage, int page, CancellationToken cancellationToken);
}
