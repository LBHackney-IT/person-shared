# Contributing to Hackney.Shared.Person

## How to Build and Run

Requires the .NET 10 SDK (and `LBHPACKAGESTOKEN` configured for the Hackney GitHub NuGet feed when restoring private packages).

```sh
dotnet restore Hackney.Shared.Person.sln
dotnet build Hackney.Shared.Person.sln
```

## Testing

Run the unit tests locally with the .NET CLI:

```sh
dotnet test Hackney.Shared.Person.sln
```

Or run the containerised test suite via Docker Compose / `Makefile`:

```sh
make test
```

## Development / Workflow

### Automated Versioning

The GitHub Actions workflow ([`.github/workflows/publish.yml`](.github/workflows/publish.yml)) uses **GitVersion** (`Mainline` mode) to calculate the NuGet package version on every push to `main` or `feature/**`:

- **Major**: Breaking changes
- **Minor**: New backwards-compatible features
- **Patch**: Backwards-compatible bug fixes
- **Suffix**: Pre-release suffix `-feat-<branch-name>-<number>` on feature branches

### Branching Strategy

- Branch from `main` using `feature/<feature-name>` to trigger preview package publishing on commit (branch names in package versions are truncated at 12 characters).
- Published packages are available in the [LBHackney-IT GitHub Packages](https://github.com/orgs/LBHackney-IT/packages?repo_name=person-shared) feed.
- Run `make lint` (`dotnet format`) before opening a pull request; CI enforces formatting checks.
