# Hackney.Shared.Person

Shared NuGet package (`Hackney.Shared.Person`) containing the domain models, request/response boundary contracts, FluentValidation validators, DynamoDB persistence entity, and mapping factories for the Hackney **Person** domain.

This repository is a class library, not a hosted API or event listener, so it defines no HTTP endpoints or SQS/SNS event handlers.

## Tech Stack

- **.NET 10** (`net10.0`) class library and xUnit test suite
- **FluentValidation** & **Hackney.Core.Validation** for request validation
- **Hackney.Core.DynamoDb** for `PersonDbEntity` (`Persons` table) mapping attributes and converters
- **GitHub Actions** ([publish.yml](.github/workflows/publish.yml)) with **GitVersion** (`Mainline`) for NuGet packaging to GitHub Packages
- **Docker / Docker Compose** for containerised test execution

## Linked Repositories

| Repository | Summary |
| --- | --- |
| [person-shared](https://github.com/LBHackney-IT/person-shared) | Shared NuGet package (`Hackney.Shared.Person`) defining person domain, request/response, and DynamoDB models |
| [person-api](https://github.com/LBHackney-IT/person-api) | ASP.NET Core Web API on AWS Lambda exposing `api/v1/persons` and `api/v2/persons` endpoints |
| [person-listener](https://github.com/LBHackney-IT/person-listener) | SQS-triggered AWS Lambda keeping the `Persons` table in sync with Tenure and Accounts events |

## Data Sources & External Dependencies

As a shared library, `Hackney.Shared.Person` makes no runtime database or HTTP calls. It defines persistence and contract dependencies consumed by `person-api` and `person-listener`:

| Source / Dependency | Summary |
| --- | --- |
| `Persons` (DynamoDB table schema) | Mapped via `PersonDbEntity` using `Hackney.Core.DynamoDb` converters |
| `Hackney.Shared.Tenure` | NuGet dependency used by `TenureDetails` (`TenureHelpers.IsTenureActive`) |

## Contributing

See [CONTRIBUTION.md](CONTRIBUTION.md) for build, test, and branching/release workflow details.

## Contacts

- **Housing product team** at [mmh-project-team@hackney.gov.uk](mailto:mmh-project-team@hackney.gov.uk)
