# Como usar (LocadoraAPI.Tests)

## 1. Onde colocar
Descompacte esta pasta **ao lado** da pasta do projeto:

    LocadoraAPI-main/
      LocadoraAPI-4.0/        <- projeto original
      LocadoraAPI.Tests/      <- esta pasta

## 2. Requisitos
- .NET SDK 9 (`dotnet --version`)
- Acesso a internet na 1a vez (baixar pacotes NuGet)

## 3. Rodar os testes
    cd LocadoraAPI.Tests
    dotnet test

## 4. Rodar com cobertura + relatorio HTML (Windows / PowerShell)
    cd LocadoraAPI.Tests
    .\rodar-cobertura.ps1

Abra `CoverageReport\index.html`. O resumo em texto fica em `CoverageReport\Summary.txt`.

### Em Linux/Mac
    dotnet tool install --global dotnet-reportgenerator-globaltool
    dotnet test --settings coverlet.runsettings --collect:"XPlat Code Coverage" --results-directory TestResults
    reportgenerator -reports:"TestResults/**/coverage.cobertura.xml" -targetdir:CoverageReport -reporttypes:"Html;TextSummary"
    cat CoverageReport/Summary.txt

## 5. O que copiar para o documento
- Numero de testes: linha "Passed: N" da saida do `dotnet test`
- Cobertura: "Line coverage" e "Branch coverage" do Summary.txt
- Tabela por classe: aba "Summary" do index.html
- Tire 2 prints: saida do dotnet test e o index.html

## 6. Se algum teste falhar
Copie a mensagem de erro e me envie. Os candidatos a ajuste sao os testes de PUT
com registro inexistente (dependem de o EF InMemory lancar DbUpdateConcurrencyException).
