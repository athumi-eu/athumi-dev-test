# Creates the initial EF Core migration. Run once by the team, then commit it.
$ErrorActionPreference = "Stop"
Set-Location (Join-Path $PSScriptRoot "..")

dotnet tool restore
dotnet ef migrations add InitialCreate `
  --project Be.Vlaanderen.Athumi.Recruitment.DataAccess `
  --output-dir Migrations
