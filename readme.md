[![Netlify Status](https://api.netlify.com/api/v1/badges/1c23b1d5-a9af-440d-b36d-41a3d2dad286/deploy-status)](https://app.netlify.com/sites/glennawatson/deploys)

# glennwatson.net

The source for [glennwatson.net](https://www.glennwatson.net), built with [NuStreamDocs](https://github.com/glennawatson/NuStreamDocs).

## Layout

- `docs/` holds the pages, articles (`docs/posts/`), images, and the brand stylesheet and script.
- `build/` is the site builder.
- `tools/DeployToNetlify.cs` uploads the built site to Netlify.
- `drafts/` holds articles that are not published.

## Build and preview

Install the .NET 11 SDK, then run from the repository root:

```sh
dotnet run --project build/PersonalWebsite.csproj -f net11.0 -- serve
```

The preview runs at <http://127.0.0.1:8000> and rebuilds when a file changes. Use `build` instead of `serve` to write the site to `site/`.

## Write an article

Add `docs/posts/YYYY-MM-DD-slug.md` with this front matter:

```yaml
---
NoTitle: true
Title: The article title
Description: One sentence for search results and link previews.
Author: Glenn Watson
Published: YYYY-MM-DD
Tags: First tag, Second tag
---
```

Pushing to `main` builds the site and deploys it to Netlify.
