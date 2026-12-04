---
title: Home
reading_time: false
description: Glenn Watson is a Staff Software Engineer at Commonwealth Bank, a Microsoft MVP, and the lead maintainer of ReactiveUI.
hide:
  - navigation
  - toc
---

<div class="gw-landing">
<section class="gw-hero">
<div>

# Glenn Watson

I build the software other developers build on. At **Commonwealth Bank**, I'm a **Staff Software Engineer** building tools for financial crime investigations. I'm also a **Microsoft MVP**, an **ex-Microsoft and ex-AWS** engineer, and the lead maintainer of **ReactiveUI**. Packages I maintain have been downloaded more than **<span data-stat="nuget-total-words">570 million</span> times**.
{: .gw-lede }

/// pills
- [[]{ .gw-employer-mark .gw-mark-commbank aria-hidden=true } CommBank **Staff Software Engineer**](/about/#commonwealth-bank-staff-software-engineer)
- [:material-microsoft:{ .gw-c-microsoft } Microsoft MVP **since 2019**](https://mvp.microsoft.com/en-US/PublicProfile/5001321)
- [:material-lightning-bolt:{ .gw-c-rx } ReactiveUI **lead maintainer**](https://github.com/reactiveui)
- [:material-cube:{ .gw-c-nuget } NuGet **[570M+]{ data-stat="nuget-total" } downloads**](https://www.nuget.org/profiles/glennawatson)
- [:material-star:{ .gw-c-star } GitHub **[24.4k]{ data-stat="stars-total:reactiveui" } stars**](https://github.com/orgs/reactiveui/repositories?sort=stargazers)
///

/// buttons
- [:material-linkedin: Connect on LinkedIn](https://www.linkedin.com/in/glennawatson/)
- [:material-github: GitHub](https://github.com/glennawatson)
- [My career](/about/)
///

</div>
<div class="gw-portrait">

![Cartoon portrait of Glenn Watson](/images/glenn-watson.webp){ width="460" height="460" srcset="/images/glenn-watson-320.webp 320w, /images/glenn-watson.webp 460w" sizes="(min-width: 60em) 18rem, 70vw" fetchpriority="high" }

/// pills
- :material-map-marker: Melbourne, Australia { .gw-pill--quiet }
- []{ .gw-identity-icon .gw-identity-pride } { .gw-pill--quiet .gw-pill--icon role=img aria-label="Pride flag" title="Pride" }
- []{ .gw-identity-icon .gw-identity-neurodiversity } { .gw-pill--quiet .gw-pill--icon role=img aria-label="Neurodiversity infinity symbol" title="Neurodiversity" }
///

</div>
</section>

/// stats
- **570M+**{ data-stat="nuget-total" } NuGet downloads of the packages I maintain
- **2019** Microsoft MVP in Developer Technologies every year since
- **2018** Lead maintainer of ReactiveUI, Refit, Splat and Akavache since
- **20 years** Shipping software, from Halo 5 tools to banking
///

<section class="gw-section">

Right now
{: .gw-kicker }

## Engineering for financial crime investigations

//// cards
/// card | Commonwealth Bank
    icon: []{ .gw-employer-mark .gw-mark-commbank aria-hidden=true }
    attributes: .gw-card--feature
    pills:
      - Agentic AI
      - AWS
      - API design
My work spans cloud services and agentic AI for financial crime investigations. I help teams design reliable APIs, automate deployments and get services ready for production.
///
////

</section>
<section class="gw-section">

What I do
{: .gw-kicker }

## Engineering that holds up under load

I have spent two decades making software faster, safer and easier to change, including years at Microsoft and Amazon Web Services. These are the areas where I add the most value.
{: .gw-intro }

//// cards
/// card | Agentic engineering
    icon: :material-robot:
Agents that do real work inside large, regulated systems. I also publish agent skills and MCP tools that help AI agents write and test better .NET code.
///

/// card | High-performance .NET
    icon: :material-speedometer:
Native AOT, trimming, low-allocation code and minimal APIs. At Big Ant Studios I cut AWS Lambda start times from 10 to 15 seconds down to about 200 ms.
///

/// card | Roslyn analyzers and source generators
    icon: :material-code-tags:
Custom analyzers and generators that enforce architecture, replace slow code generation and move decade-old codebases onto modern patterns.
///

/// card | Open-source leadership
    icon: :material-source-branch:
I lead the ReactiveUI family of libraries, run its releases and build system, and mentor contributors across the .NET community.
///
////

</section>
<section class="gw-section">

Open source
{: .gw-kicker }

## Libraries developers rely on

Free, fast and used in production around the world. Download and star counts are from NuGet and GitHub. [See everything I maintain](/open-source/).
{: .gw-intro }

### :material-lightning-bolt: ReactiveUI {: .gw-group .gw-group--reactiveui }

//// cards | 3
/// card | Refit
    href: https://github.com/reactiveui/refit
    image: /images/projects/refit.webp
    image-size: 40
    pills:
      - :material-download: **213.5M**{ data-stat="nuget:Refit" }
      - :material-star:{ .gw-c-star } **9.6k**{ data-stat="stars:reactiveui/refit" }
Turns a REST API into a C# interface and generates the HttpClient code for you.
///

/// card | Splat
    href: https://github.com/reactiveui/splat
    image: /images/projects/splat.webp
    image-size: 40
    pills:
      - :material-download: **42.1M**{ data-stat="nuget:Splat" }
      - :material-star:{ .gw-c-star } **992**{ data-stat="stars:reactiveui/splat" }
Service location, logging and cross-platform building blocks.
///

/// card | ReactiveUI
    href: https://github.com/reactiveui/ReactiveUI
    image: /images/projects/reactiveui.webp
    image-size: 40
    pills:
      - :material-download: **21.4M**{ data-stat="nuget:ReactiveUI" }
      - :material-star:{ .gw-c-star } **8.6k**{ data-stat="stars:reactiveui/ReactiveUI" }
Composable, cross-platform MVVM inspired by functional reactive programming.
///

/// card | Akavache
    href: https://github.com/reactiveui/Akavache
    image: /images/projects/akavache.webp
    image-size: 40
    pills:
      - :material-download: **16.2M**{ data-stat="nuget:Akavache" }
      - :material-star:{ .gw-c-star } **2.5k**{ data-stat="stars:reactiveui/Akavache" }
An async, persistent key-value store on SQLite.
///

/// card | Primitives
    href: https://github.com/reactiveui/Primitives
    image: /images/projects/primitives.webp
    image-size: 40
    pills:
      - :material-download: **6.9M**{ data-stat="nuget:ReactiveUI.Primitives" }
      - Native AOT
An allocation-conscious reactive library on `IObservable<T>`, built for trimming and Native AOT.
///

/// card | ReactiveUI.SourceGenerators
    href: https://github.com/reactiveui/ReactiveUI.SourceGenerators
    image: /images/projects/reactiveui-sourcegenerators.webp
    image-size: 40
    pills:
      - :material-download: **840k**{ data-stat="nuget:ReactiveUI.SourceGenerators" }
      - Source generator
Generates reactive properties, commands and views at compile time.
///

////

### :material-account: My own projects {: .gw-group }

//// cards | 3
/// card | RoslynCommonAnalyzers
    href: https://github.com/glennawatson/RoslynCommonAnalyzers
    image: /images/projects/roslyncommonanalyzers.webp
    image-size: 40
    pills:
      - :material-download: **293k**{ data-stat="nuget:StyleSharp.Analyzers+PerformanceSharp.Analyzers+SecuritySharp.Analyzers+Blazor.Common.Analyzers" }
      - Roslyn
Fast analyzers and code fixes: StyleSharp for style, PerformanceSharp for speed and SecuritySharp for security.
///

/// card | NuStreamDocs
    href: https://github.com/glennawatson/NuStreamDocs
    image: /images/projects/nustreamdocs.webp
    image-size: 40
    pills:
      - :material-download: **17k**{ data-stat="nuget:NuStreamDocs" }
      - Builds this site
A fast, MkDocs-compatible documentation site generator written in C#. This site is built with it.
///

/// card | PublicApiSharp
    href: https://github.com/glennawatson/PublicApiRoslynGenerator
    image: /images/projects/publicapisharp.webp
    image-size: 40
    pills:
      - :material-download: **31.2k**{ data-stat="nuget:PublicApiSharp.Analyzers" }
      - Roslyn
Keeps text baselines of a library's public API and fails the build when the API changes.
///

/// card | HyperPdfLibrary
    href: https://github.com/glennawatson/HyperPDFLibrary
    image: /images/projects/hyperpdflibrary.webp
    image-size: 40
    pills:
      - Native AOT
      - No native code
A managed PDF engine for .NET that reads, searches, annotates and renders PDF files.
///

/// card | SafeSign
    href: https://github.com/glennawatson/SafeSign
    image: /images/projects/safesign.webp
    image-size: 40
    pills:
      - Native AOT
      - Cross-platform
A cross-platform code signing CLI and libraries with cloud KMS and HSM providers.
///

/// card | CSharpAgentSkills
    href: https://github.com/glennawatson/CSharpAgentSkills
    icon: :material-robot:
    pills:
      - AI agents
      - .NET
Agent skills for C# and .NET: performance, async, TUnit, Roslyn analysis and verification.
///

////

</section>
<section class="gw-section">

Writing
{: .gw-kicker }

## Articles

Notes from the work. [Browse all articles](/posts/).
{: .gw-intro }

//// cards
/// card | Lessons from streaming bytes
    href: /posts/2026-12-03-lessons-from-streaming-bytes/
    meta: December 2026
What keeping text as bytes taught me about .NET performance, and why MkDocs, Zensical, Statiq and Markdig make different trades.
///

/// card | Why ReactiveUI earns its keep
    href: https://www.reactiveui.net/articles/2026-05-07-why-reactiveui-earns-its-keep/
    meta: reactiveui.net · May 2026
Why the reactive approach still pays off for app developers, nine years after Eric Sink made the case.
///

/// card | RFC 3161 timestamps with SignedCms
    href: /posts/2019-05-31-rfc-3161-timestamps-signedcms/
    meta: May 2019
Sign data with SignedCms, add a trusted timestamp and verify both in .NET.
///

////

</section>
<section class="gw-cta">

## Keep in touch

I enjoy hearing what other developers are building and swapping notes on what we're learning.

/// buttons
- [:material-linkedin: Connect on LinkedIn](https://www.linkedin.com/in/glennawatson/)
- [:material-github: Follow on GitHub](https://github.com/glennawatson)
- [:material-heart-outline: Sponsor my work](https://github.com/sponsors/glennawatson)
///

</section>
</div>
