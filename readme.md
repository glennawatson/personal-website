[![Build website](https://github.com/glennawatson/personal-website/actions/workflows/main.yml/badge.svg)](https://github.com/glennawatson/personal-website/actions/workflows/main.yml)

# glennwatson.net

The source for [glennwatson.net](https://www.glennwatson.net), built with [NuStreamDocs](https://github.com/glennawatson/NuStreamDocs).

## Layout

- `docs/` holds the pages, articles (`docs/posts/`), images, and the brand stylesheet and script.
- `build/` is the site builder.
- `drafts/` holds articles that are not published.

## Build and preview

Install the .NET 11 SDK, then run from the repository root:

```sh
dotnet run --file build/BuildSite.cs -- serve
```

The preview runs at <http://127.0.0.1:8000> and rebuilds when a file changes. Use `build` instead of `serve` to write the site to `site/`.

## Write an article

Add `docs/posts/YYYY-MM-DD-slug.md`. The file name sets the date and the address. Start the file with this front matter, then the article's `# Heading`:

```yaml
---
title: The article title
description: One sentence for search results and link previews.
tags: First tag, Second tag
---
```

## Deploy

Every push to `main` builds the site and deploys it to the `glennwatson` Cloudflare Pages project, through the shared `workflow-common-static-site.yml` workflow in [actions-common](https://github.com/glennawatson/actions-common).
The deploy reads `CLOUDFLARE_API_TOKEN` and `CLOUDFLARE_ACCOUNT_ID` from the `production` environment, which only `main` can use.
`glennwatson.net`, `glennwatson.com` and `www.glennwatson.com` redirect to `www.glennwatson.net` through Cloudflare redirect rules.
