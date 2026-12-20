# Morse Code Trainer contributor guide

Read [AGENTS.md](AGENTS.md) for the detailed repository instructions.

Keep portable logic in Core, UI in the Razor library and platform integration in the hosts. Preserve
pinned SDKs, workloads and coverage requirements.

## Verification

Run `dotnet test tests/Portable.Tests.slnx -c Release --warnaserror` and the validation scripts in
AGENTS.md. Verify native Windows and Android builds in CI. GitVersion and release.yml manage stable
releases.

## Pull requests

Use a branch named `work/<description>` and target `main`. Dependabot may use its own branches. Keep
documentation and tests with the change. Run
`npx --yes markdownlint-cli2@0.25.0 "**/*.md" ".github/**/*.md"` before submitting. Wait for all
required checks and resolve review conversations. Leave merges, tags and production releases to the
maintainer and configured automation.
