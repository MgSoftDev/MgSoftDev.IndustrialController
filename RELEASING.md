# Releasing

Publishing is driven by git tags. Pushing `vX.Y.Z` builds every package at version `X.Y.Z`,
publishes them to nuget.org through Trusted Publishing, and opens a GitHub Release.

No API keys are stored anywhere — GitHub mints a short-lived OIDC token, nuget.org validates it
against a policy bound to this repository, and hands back an API key that is valid for one hour and
one use.

## Versioning

**All packages share one version.** It lives in exactly one place:

```xml
<!-- Directory.Build.props -->
<Version>1.2.0</Version>
```

The release workflow overrides it with `-p:Version=` derived from the tag, so the value committed in
the file is only what local builds produce. `AssemblyVersion` and `FileVersion` are deliberately not
set — the SDK derives them from `Version`.

Because the projects reference each other with `ProjectReference`, the dependencies inside a
generated `.nupkg` carry the same version. A tag `v1.2.0` produces
`MgSoftDev.IndustrialController.Siemens.S7_PlcCore 1.2.0` depending on
`MgSoftDev.IndustrialController.Siemens.S7_Plc 1.2.0`.

Every package moves on every release, whether or not its code changed. That is the trade for a
coherent version across the set.

## Cutting a release

1. **Make sure CI is green on `master`.** The tag workflow does not re-run the tests.

2. **Bump the version** in `Directory.Build.props`, commit, push.

   ```bash
   git commit -am "Release 1.2.0"
   git push
   ```

3. **Tag and push the tag.**

   ```bash
   git tag v1.2.0
   git push origin v1.2.0
   ```

4. **Watch the run.**

   ```bash
   gh run watch
   ```

5. **Publish the Emerson package by hand** (see below), if it changed.

Packages appear on nuget.org within a few minutes of the push; indexing for search takes longer.

## The Emerson package is manual

`MgSoftDev.IndustrialController.Emerson.ASComm.SRTPCore` is **not** published by the workflow.

It references `AutomatedSolutions.ASCommStd.dll` from a local
[ASComm IoT](https://www.automatedsolutions.com/) installation. ASComm is a commercial product that
is not redistributed on NuGet, so the project cannot build on a GitHub runner at all.

From a machine with ASComm IoT installed:

```bash
dotnet pack Providers/Emerson/SRTP/SRTPCore/SRTPCore.csproj -c Release -p:Version=1.2.0 -o packages

dotnet nuget push "packages/MgSoftDev.IndustrialController.Emerson.ASComm.SRTPCore.1.2.0.nupkg" \
  --api-key <your-nuget-api-key> \
  --source https://api.nuget.org/v3/index.json
```

Use the same version as the tag so the set stays aligned. If ASComm is installed somewhere other
than the default, add `-p:ASCommDir="C:\path\to\ASComm IoT"`.

This one push does need a personal API key from nuget.org — Trusted Publishing only covers workflows
running on GitHub.

If you forget, that package simply stays at its previous version; nothing else breaks, because the
Emerson base package (`…ASComm.SRTP`) *is* published by CI and the two are independent at the NuGet
dependency level.

## What the workflow does

[`.github/workflows/publish-nuget.yml`](.github/workflows/publish-nuget.yml), on `windows-latest`
(required: two providers target `net4.8`):

1. Derives `VERSION` from the tag name, stripping the leading `v`.
2. Packs the 11 buildable library projects with `-p:Version=$VERSION`.
3. Exchanges a GitHub OIDC token for a temporary nuget.org API key (`NuGet/login@v1`).
4. Pushes every `.nupkg` with `--skip-duplicate`.
5. Creates a GitHub Release with generated notes.

The job needs `id-token: write` for the OIDC exchange and `contents: write` for the release.

## Trusted publishing setup

Already configured on nuget.org under the `migeru_garcia` account:

| Field | Value |
|---|---|
| Package Owner | `migeru_garcia` |
| CI/CD Provider | GitHub Actions |
| Repository Owner | `MgSoftDev` |
| Repository | `MgSoftDev.IndustrialController` |
| Workflow File | `publish-nuget.yml` |
| Environment | *(empty)* |
| Scopes | Push |
| Glob Patterns | `MgSoftDev.IndustrialController.*` |

> **The policy is bound to the repository name and the workflow file name.** Renaming the repo or
> renaming `publish-nuget.yml` breaks publishing with an OIDC authentication error, and the fix is to
> update the policy on nuget.org to match.

The `user:` passed to `NuGet/login@v1` is the nuget.org **profile name**, not an email address.

## Troubleshooting

| Symptom | Cause |
|---|---|
| `The provided API key is invalid` after a rename | Repository or workflow file name no longer matches the trusted publishing policy |
| Package pushed but not visible in search | Indexing lag; the direct package URL works immediately |
| `409 Conflict` | That version already exists. `--skip-duplicate` swallows it — bump the version |
| `net4.8` build fails on the runner | Job is not on `windows-latest` |
| SRTPCore fails locally | ASComm IoT not installed, or installed elsewhere — pass `-p:ASCommDir=` |
