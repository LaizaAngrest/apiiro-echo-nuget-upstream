# Apiiro × Echo NuGet validation: upstream

One of four repos that check how Apiiro treats Echo NuGet builds (ECH-11890). All four are the same small .NET 8 app using AutoMapper 13.0.1 and SixLabors.ImageSharp 2.1.10. Only the package source changes.

**Package source:** `nuget.config` clears the package sources and lists only nuget.org.

**Why this repo:** Apiiro's docs say a `nuget.config` that clears the sources without listing Echo is restored exactly as written, with no Echo packages.

## Expected in Apiiro

Resolved versions:

- AutoMapper `13.0.1`
- SixLabors.ImageSharp `2.1.10`

| CVE | Package | Expected |
|---|---|---|
| CVE-2026-32933 | AutoMapper | Active |
| CVE-2026-128081 | AutoMapper | Active |
| CVE-2026-128082 | AutoMapper | Active |
| CVE-2025-54575 | SixLabors.ImageSharp | Active |
| CVE-2026-106110 | SixLabors.ImageSharp | Active |
| CVE-2026-106113 | SixLabors.ImageSharp | Active |
| CVE-2026-106114 | SixLabors.ImageSharp | Active |
| CVE-2026-106115 | SixLabors.ImageSharp | Active |
| CVE-2026-106116 | SixLabors.ImageSharp | Active |

Echo has not fixed CVE-2026-128081 and CVE-2026-128082 in AutoMapper 13.0.1, so they stay active in every repo.

Sources: Echo OpenVEX feed (https://advisory.echohq.com/openvex.json) from 2026-12-20 00:03 UTC, and OSV. If Echo ships a newer AutoMapper 13.0.1 build that fixes those two CVEs, the expected results change.

The other repos: `apiiro-echo-nuget-upstream`, `apiiro-echo-nuget-echo-feed`, `apiiro-echo-nuget-echo-twin`, `apiiro-echo-nuget-no-config`.
