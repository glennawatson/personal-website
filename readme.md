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
| `build/` | The site builder, a C# file-based app, and the nightly stats updater. |
| `src/SiteBuilder/`, `tests/BuildSite.Tests/` | A project that compiles the site builder's code, and its tests. |

## Build and preview

1. Install the .NET 11 SDK and Git LFS.
2. Run `git lfs pull` so the images are real files, not LFS pointers.
3. From the repository root, start the preview server:

   ```sh
   dotnet run --file build/BuildSite.cs -- serve
   ```

The preview runs at <http://127.0.0.1:8000> and rebuilds when a file changes. Pass `--port` to use another port.

To build once, run `dotnet run --file build/BuildSite.cs -- build`. It writes the site to `site/`. The build checks every internal link and fails on a broken one. Add `--strict` to also audit every page, for example for images without a width and height or headings that skip a level, and fail on any finding. Pass `--output` to write the site somewhere else.

To run the tests, run `dotnet test --solution PersonalWebsite.slnx`. They build the real pages in strict mode.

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

## Download and star counts

Counts marked with a `data-stat` attribute refresh every night. [`update-stats.yml`](.github/workflows/update-stats.yml) runs [`build/UpdateStats.cs`](build/UpdateStats.cs) and opens a pull request that merges itself once CI passes. To refresh them by hand, run `dotnet run --file build/UpdateStats.cs`.

## Hosting

Cloudflare redirect rules send `glennwatson.net`, `glennwatson.com` and `www.glennwatson.com` to `www.glennwatson.net`. Cloudflare Web Analytics counts visits without cookies.

## Contributing

Corrections are welcome, especially to code in the articles. See [CONTRIBUTING.md](CONTRIBUTING.md). Report security problems privately through the [security policy](SECURITY.md).
