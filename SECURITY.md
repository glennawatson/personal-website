# Security Policy

## Supported versions

Only the live site at [glennwatson.net](https://www.glennwatson.net) and the `main` branch of this repository are supported. Older deploys are replaced on every push to `main`.

## Reporting a vulnerability

Use GitHub's private vulnerability reporting form for this repository. Keep the details in the private advisory thread, not in a public issue.

**[Report a vulnerability](https://github.com/glennawatson/personal-website/security/advisories/new)**

Useful reports include:

- the page address or the file in this repository;
- the steps to reproduce the problem and what an attacker could do with it;
- the browser and operating system you tested.

Examples in scope are a script injected through a page, a redirect that sends visitors somewhere unexpected, a leaked secret in the repository or its workflows, and code in an article that is unsafe to copy.

The maintainer will acknowledge the report and post updates in the thread. After a fix is deployed, the maintainer will coordinate disclosure and credit you in the advisory unless you prefer to stay anonymous.

Problems in the libraries the site is built with, such as NuStreamDocs, belong in that project's own security policy.
