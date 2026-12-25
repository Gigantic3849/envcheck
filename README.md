# envcheck

A small CLI that validates a `.env` file: catches empty values, duplicate keys, malformed lines, and accidentally committed live secrets — and, with `--template`, compares against `.env.example` to catch missing, extra, and changed keys. Line numbers and CI-friendly exit codes included.

## Why

`.env` files drift: a key gets added to `.env.example` and the team isn't told; a value is left blank; a `sk_live_...` key slips into a dev file; a malformed line is silently ignored. `envcheck` reports all of it with line numbers and an exit code you can drop into CI.

## Quickstart

    git clone https://github.com/Gigantic3849/envcheck
    cd envcheck/envcheck
    dotnet run -- examples/.env.broken_example
    dotnet run -- examples/.env.broken_example --json
    dotnet run -- examples/.env.broken_example --template examples/.env.example

Note the `--` separator: it passes everything after it to `envcheck` instead of to `dotnet run`. (Without it, `dotnet run --help` prints dotnet's own help.)

## Usage

Run from source with `dotnet run -- <args>`, or install/build the tool (see "Getting the `envcheck` command" below) and call `envcheck <args>`.

    envcheck <file> [--template <path>] [--json]

- `<file>` - the `.env` file to validate
- `--template <path>` - the `.env.example` to compare against (missing / extra / changed keys)
- `--json` - machine-readable output
- `-h`, `--help` - show help and exit
- `--version` - show version and exit

## What it checks

| Category | Severity | Rule |
|---|---|---|
| Missing | Error | key in template, absent from file (`--template`) |
| Extra | Warning | key in file, not in template |
| Changed | Info | key in both, value differs |
| Empty | Error | key has an empty value (`KEY=""`) |
| Duplicate | Warning | key defined more than once (last wins) |
| Sensitive | Error | value looks like a live secret (`sk_live_`, `sk-…`, `ghp_…`, `AKIA…`) |
| Sensitive | Warning | secret-looking key has a placeholder value (`changeme`, `xxx`, `todo`, …) |
| Malformed | Warning | line isn't `KEY=VALUE` (missing `=`, missing key, invalid key format) |

Every finding carries its physical line number (blank and comment lines are counted).

## Output

Human - grouped by category. `--json` - camelCase report:

    {
      "fileName": ".env.broken_example",
      "findings": [
        {
          "key": "DB_PASSWORD",
          "detail": "secret key has a placeholder value",
          "severity": "Warning",
          "category": "Sensitive",
          "lineNumber": 12
        }
      ],
      "errorCount": 0,
      "warningCount": 1
    }

## Exit codes

| Code | Meaning |
|---|---|
| 0 | clean (no Error findings) |
| 1 | one or more Error findings |
| 2 | usage error (missing args, file not found) |

## Getting the `envcheck` command

From source:

    dotnet run -- <args>

As a local .NET tool (no NuGet publish needed):

    dotnet pack -o ./nupkg
    dotnet tool install --global --add-source ./nupkg envcheck-cli
    envcheck --help

(requires `<PackAsTool>true</PackAsTool>` and `<ToolCommandName>envcheck</ToolCommandName>` in the `.csproj`; the package id is `envcheck-cli` because `envcheck` is taken on NuGet).

Or publish a self-contained executable:

    dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true

## Known limitations

- No `--fix` / auto-repair
- No `--strict` (warnings → errors)
- Quote stripping handles `KEY="value"` but not escapes inside quotes
- `KEY=` is treated as malformed (missing value); use `KEY=""` for an explicit empty value

## Development

    dotnet build
    dotnet test

Requires .NET 8.

## License

MIT — see [LICENSE](LICENSE).