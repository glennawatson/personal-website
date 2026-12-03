# glennwatson.net

[![CI](https://github.com/glennawatson/personal-website/actions/workflows/ci.yml/badge.svg)](https://github.com/glennawatson/personal-website/actions/workflows/ci.yml)
[![Deploy](https://github.com/glennawatson/personal-website/actions/workflows/deploy.yml/badge.svg)](https://github.com/glennawatson/personal-website/actions/workflows/deploy.yml)
[![Website](https://img.shields.io/website?url=https%3A%2F%2Fwww.glennwatson.net&label=www.glennwatson.net)](https://www.glennwatson.net)
[![Hosted on Cloudflare Pages](https://img.shields.io/badge/hosted%20on-Cloudflare%20Pages-F38020?logo=cloudflarepages&logoColor=white)](https://pages.cloudflare.com/)
[![Built with NuStreamDocs](https://img.shields.io/badge/built%20with-NuStreamDocs-512BD4?logo=dotnet)](https://github.com/glennawatson/NuStreamDocs)

The source for my personal website, [www.glennwatson.net](https://www.glennwatson.net). It holds my articles, my open source projects and a page about me.

The site is static HTML. A small C# program builds it from Markdown with [NuStreamDocs](https://github.com/glennawatson/NuStreamDocs), and Cloudflare Pages serves it.

## Layout

| Path | What it holds |
| --- | --- |
| `docs/` | The pages: home, about, open source and the 404 page. |
| `docs/posts/` | Published articles, one Markdown file each. |
| `docs/images/` | Images, stored in Git LFS. |
| `docs/stylesheets/`, `docs/javascripts/` | The brand stylesheet and script. |
| `docs/_headers`, `docs/_redirects` | Cloudflare Pages security headers and redirects for old addresses. |
| `drafts/` | Articles that are not published yet. |
| `build/` | The site builder, a C# file-based app. |

## Build and preview

1. Install the .NET 11 SDK and Git LFS.
2. Run `git lfs pull` so the images are real files, not LFS pointers.
3. From the repository root, start the preview server:

   ```sh
   dotnet run --file build/BuildSite.cs -- serve
   ```

The preview runs at <http://127.0.0.1:8000> and rebuilds when a file changes. Pass `--port` to use another port.

To build once, run `dotnet run --file build/BuildSite.cs -- build`. It writes the site to `site/`. The build checks every internal link and fails on a broken one.

## Write an article

Add `docs/posts/YYYY-MM-DD-slug.md`. The file name sets the date and the address. Start the file with this front matter, then the article's `# Heading`:

```yaml
---
title: The article title
description: One sentence for search results and link previews.
tags: First tag, Second tag
---
```

Keep unfinished articles in `drafts/`. Move them to `docs/posts/` to publish them.

## Continuous integration

[`ci.yml`](.github/workflows/ci.yml) runs on every pull request and every push to `main`. Each job calls a shared workflow from [actions-common](https://github.com/glennawatson/actions-common):

| Job | What it does |
| --- | --- |
| Build | Compiles the site builder with the standard C# build and runs SonarCloud on it. It never deploys. |
| CodeQL | Scans the site builder's C#, the site's JavaScript and the workflows. It also runs weekly. |
| ci-result | Fails when any other job failed, so it is the one check to require. |

Renovate keeps the NuGet packages and the pinned workflow commits up to date.

## Download and star counts

Each NuGet download and GitHub star count in the pages is marked with a `data-stat` attribute. [`update-stats.yml`](.github/workflows/update-stats.yml) runs [`build/UpdateStats.cs`](build/UpdateStats.cs) every night. It reads the counts through Refit clients, with Refit's retry handler, and opens a pull request that merges itself once CI passes. The pull request is opened with a GitHub App token, from `STATS_APP_CLIENT_ID` and `STATS_APP_PRIVATE_KEY` in the `stats_update` environment, so that CI runs on it.

To refresh the counts by hand, run `dotnet run --file build/UpdateStats.cs`.

## Deploy

A separate workflow, [`deploy.yml`](.github/workflows/deploy.yml), deploys the site to the `glennwatson` Cloudflare Pages project. It runs on a push to `main`, which the branch ruleset only allows once CI passes, or when started by hand.

One job generates the site, and a second uploads it with Cloudflare's `wrangler-action`. Only the upload job can read `CLOUDFLARE_API_TOKEN` and `CLOUDFLARE_ACCOUNT_ID`. They live in the `production` environment, which only `main` can use, and no workflow passes or inherits them.

Cloudflare redirect rules send `glennwatson.net`, `glennwatson.com` and `www.glennwatson.com` to `www.glennwatson.net`. Cloudflare Web Analytics counts visits without cookies.

## Contributing

Corrections are welcome, especially to code in the articles. See [CONTRIBUTING.md](CONTRIBUTING.md). Report security problems privately through the [security policy](SECURITY.md).
