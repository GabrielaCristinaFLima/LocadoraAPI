# Execute dentro da pasta LocadoraAPI.Tests:  .\rodar-cobertura.ps1
dotnet tool install --global dotnet-reportgenerator-globaltool 2>$null

Remove-Item -Recurse -Force TestResults, CoverageReport -ErrorAction SilentlyContinue

dotnet test --settings coverlet.runsettings --collect:"XPlat Code Coverage" --results-directory TestResults

$xml = Get-ChildItem -Recurse TestResults -Filter coverage.cobertura.xml | Select-Object -First 1
reportgenerator "-reports:$($xml.FullName)" "-targetdir:CoverageReport" "-reporttypes:Html;TextSummary"

Get-Content CoverageReport\Summary.txt
Write-Host "Relatorio HTML: CoverageReport\index.html"
