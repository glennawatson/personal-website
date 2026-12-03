# Contributing to glennwatson.net

This is my personal website, so most changes come from me. Corrections are very welcome, especially to the code in the articles.

## Report a problem

Use the [issue forms](https://github.com/glennawatson/personal-website/issues/new/choose). For an article, name the article, quote the part that is wrong and say what it should be. If code in an article does not work, include the .NET version and operating system you ran it on.

Report security problems privately. [Security policy](SECURITY.md).

## Build and preview the site

Use the .NET 11 SDK. From the root of your checkout, run the preview server:

```sh
dotnet run --file build/BuildSite.cs -- serve
```

The preview runs at <http://127.0.0.1:8000> and rebuilds when a file changes. To build once into `site/`, run `dotnet run --file build/BuildSite.cs -- build`. The build checks every internal link and fails on a broken one.

## Submit a pull request

1. Fork the repository and create a branch from `main`.
2. Keep the change focused on one problem and follow the repository's [editor settings](.editorconfig).
3. Write in plain English, with short sentences, and explain a technical term the first time it appears.
4. Run the build and check the page in the preview.
5. Open a pull request against `main`. Say what changes for a reader and link any related issue.
