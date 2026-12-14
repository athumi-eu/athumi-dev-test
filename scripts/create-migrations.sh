#!/usr/bin/env bash
# Creates the initial EF Core migration. Run once by the team, then commit it.
set -euo pipefail
cd "$(dirname "$0")/.."

dotnet tool restore
dotnet ef migrations add InitialCreate \
  --project Be.Vlaanderen.Athumi.Recruitment.DataAccess \
  --output-dir Migrations
