---
title: .NET Foundation problems and solutions
description: What the ReactiveUI maintainers ran into with the .NET Foundation in 2021, from release signing to GitHub Enterprise and NuGet, and how we worked around it.
tags: .NET Foundation, Open Source
---

# .NET Foundation problems and solutions

!!! info "Looking back"
    I wrote this in October 2021. I later served on the .NET Foundation board from 2023 to February 2026, working on the kind of problems this post describes.

## What has been happening behind the scenes

As many of you know, there has been a lot of controversy lately about the .NET Foundation (DNF).

A lot has been happening behind the scenes. I recommend reading [Rodney Littles II's post](https://rodneylittlesii.com/posts/topic/foundation-echo-chamber) about his experiences on the board as well.

### Optimism

Although there is a lot of bad press at the moment, the .NET community is made up of fabulous creators who put their hard-earned time and effort into projects.

We welcome everyone who makes meaningful contributions. Most maintainers really respect people who put effort into communication to make their job easier.

We do get donations through GitHub Sponsors, which are very welcome, but they are nowhere near enough to make a living. For us, open source is about the passion of helping a community, learning skills we may not use in our day jobs, and meeting like-minded people.

Please do not feel you can't contribute to your favourite project right now. We are going through some politics, but making it public is about making our lives easier.

### Releases

The foundation had a lot of teething problems in its early days. On ReactiveUI we were forced to use Azure DevOps with the DNF's Active Directory. None of the core maintainers could sign in reliably, so we could not do our own releases.

We kept raising this with the DNF staff, and for months we were effectively told nothing was wrong. That theme continues to this day.

A lot of the pressure went away when we moved our main release cycle to GitHub Actions. It also let us assign releasers, so the project could keep shipping without depending on one or two key people.

Recently we were unable to release for three months. The problem was only resolved after Geoffrey Huntley, the previous lead maintainer, posted about it on Twitter.

![Geoffrey Huntley's tweet: ReactiveUI's certificate signing has been expired for a month and they cannot release software](/images/geoff-huntley-tweet.png "Geoffrey Huntley's tweet about the expired signing certificate"){ width="558" height="673" }

A current pain point is SignClient. It fails, and it struggles with large numbers of requests. Again, we had a lot of trouble getting it recognised that the problem was real.

I estimate that in the four years Rodney and I have been lead maintainers, we have only been able to release for about three of them.

### GitHub Enterprise

About six months ago the ReactiveUI maintainers decided to move to [GitHub Sponsors](https://github.com/sponsors/reactivemarbles). When we set it up, the legal entity was already filled in as "Dot Net Foundation Inc", although a week earlier it had been blank.

I then saw that our main repository had been moved into the .NET Foundation's GitHub Enterprise account rather than the public one.

We had to make an urgent decision. We chose to route our GitHub sponsorships through ReactiveMarbles, an organisation where we had been developing new code separately from the DNF.

![GitHub Enterprise settings showing the .NET Foundation enterprise account](/images/enterprise-github.png "The .NET Foundation enterprise account on GitHub"){ width="793" height="140" }

We were not sure what the change meant for sponsorships.

We also contacted several other DNF member projects, and their GitHub organisations had been moved in the same way.

To this day none of this has been properly communicated to foundation projects. That is a big problem for projects that want to become more sustainable.

### NuGet packages

Three months ago we had repeated problems with SignClient. SignClient is a DNF project that signs packages on a central server, so projects do not handle the certificate themselves.

We could not get our NuGet packages signed. It was about the sixth problem of this kind since I took over the project four years ago.

We already had a non-profit organisation for running training, so we got a code signing certificate for it.

When we went to change our signing certificate on NuGet, we found our signing organisation was locked to "Dot Net Foundation".

![NuGet settings showing the signing organisation locked to the .NET Foundation](/images/lock-out-nuget.png "The NuGet signing organisation, locked to the .NET Foundation"){ width="1208" height="439" }

This meant we could not use our certificate, registered to "ReactiveUI Association Inc".

Think about what that means. The DNF controls the signing through SignClient and controls the signing certificate on NuGet, so if it does not like something you did, it can block any release you make.

So I have to ask: is this change the best thing for member projects? Policies are being enforced much more aggressively without being communicated well. Open source thrives when teams can set policies that match where they are. The recent YOLO pull request and commit show that the DNF needs more transparency.

Forced settings work well for internal Microsoft projects like the .NET runtime, but maybe not for smaller volunteer projects like ReactiveUI.

At the time of writing, the NuGet team is looking into what happened.

### Going forward

Open-source maintainers want to feel respected, and right now we do not feel that respect from the DNF. Several large changes have been made that feel corporate-driven and expect us to meet SLAs set by Microsoft.

At the request of the DNF board, I have emailed them all our communications and the issues we have had. Some of the newly elected board members are well-respected and well-liked open-source contributors.

As a project, we have decided to stop giving the DNF the benefit of the doubt, and to make information public where it needs open discussion.

We do not want to come across as attacking the DNF. We have had some very big issues, and we are working with the board to resolve them, but people need to know about them.

Several board members have acknowledged the information I gave them and said it will be a high priority at their next board meeting.

Let's work together as a community to find the best solution, with the DNF or without it. As a community we should help each other out.

*[DNF]: .NET Foundation
