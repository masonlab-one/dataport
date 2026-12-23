# Releasing

The five packages (`MasonLab.DataPort`, `.Csv`, `.Excel`, `.Excel.Templates`, `.Pdf`) share one version and ship
together from one tag. No API key is stored anywhere; publishing uses nuget.org trusted publishing.

## Flow

```mermaid
sequenceDiagram
    autonumber
    actor Dev as Contributor
    actor M as Maintainer
    participant GH as GitHub
    participant CI as ci workflow
    participant RW as release workflow
    participant NG as nuget.org

    Dev->>GH: Pull request to main
    GH->>CI: test, format check, pack
    CI-->>GH: required check "dotnet"
    M->>GH: Squash-merge
    M->>GH: Create release with tag vX.Y.Z on main
    GH->>RW: push tag v*
    RW->>RW: Fail unless the tag is on main and CHANGELOG.md has the version
    RW->>RW: dotnet test, then dotnet pack -p:Version=X.Y.Z
    RW-->>M: Waits for "nuget" environment approval
    M->>RW: Approve
    RW->>NG: NuGet/login trades the GitHub OIDC token for a 1-hour key
    RW->>NG: dotnet nuget push, all five packages (skip duplicates)
```

## Before tagging

1. Move each project's `PublicAPI.Unshipped.txt` entries into `PublicAPI.Shipped.txt`.
2. Set `VersionPrefix` in `Directory.Build.props` to the version.
3. Rename `[Unreleased]` in `CHANGELOG.md` to the version and date, and add a fresh `[Unreleased]`.
4. Merge that change to `main`, then create the GitHub release with tag `vX.Y.Z` on `main`.

## Guards

- `main` is protected: no force-push, no deletion, pull request and the `dotnet` check required.
- The `nuget` environment allows only `v*` tags and needs a maintainer's approval.
- The nuget.org trusted publishing policy names this repository, `release.yml` and the `nuget` environment.
- After a release is published, the `issues` workflow comments the version on every issue fixed in it and closes them.
