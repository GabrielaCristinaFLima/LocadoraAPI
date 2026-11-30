# Relatório técnico de qualidade e cobertura de testes

## LocadoraAPI

**Data da medição:** 30 de novembro de 2026  
**Tecnologia:** C#, ASP.NET Core Web API (.NET 9) e Entity Framework Core 9  
**Testes:** xUnit 2.9.2, EF Core InMemory, coverlet.collector 6.0.2 e ReportGenerator 5.6.1

## 1. Objetivo e escopo

Este relatório apresenta os testes automatizados da LocadoraAPI e os resultados de cobertura coletados para o código de produção. A aplicação oferece operações de cadastro e consulta de clientes, veículos, categorias, fabricantes e aluguéis, além de relatórios. A solução também contém uma interface estática em HTML, JavaScript e CSS.

A medição considera 13 classes C# de produção: seis controllers, cinco modelos, um DTO e o contexto do Entity Framework. `Program.cs` e as migrations foram excluídos da coleta; a interface estática também não faz parte desta medição. Embora existam 14 arquivos C# de produção sem contar migrations, o inventário de classes em escopo é de 13. A ferramenta identifica 85 métodos, incluindo acessadores e membros gerados; esse número não deve ser confundido com os 33 métodos declarados sem construtores no inventário manual.

O objetivo acadêmico informado exige pelo menos 10 classes ou arquivos, 20 métodos ou funções e 70% de cobertura. Os números apurados atendem aos três limites. Cobertura mede código executado pelos testes, mas não comprova, por si só, que todos os comportamentos possíveis estão corretos.

## 2. Estratégia de testes

Foram implementados 86 testes xUnit, distribuídos em sete suítes. Cada caso usa um banco EF Core InMemory novo, configurado por `TestDb.NovoBanco`, para reduzir interferência entre execuções. A estratégia combina partições de equivalência, valores-limite, validação de modelos e verificação de regras de negócio.

| Suíte | Casos |
|---|---:|
| AlugueisControllerTests | 20 |
| ModelsEContextTests | 15 |
| VeiculosControllerTests | 12 |
| ClientesControllerTests | 10 |
| CategoriasControllerTests | 10 |
| FabricantesControllerTests | 10 |
| RelatoriosControllerTests | 9 |
| **Total** | **86** |

Os casos cobrem operações CRUD e respostas para registros existentes e inexistentes; validações de dados e referências inválidas; disponibilidade do veículo; saldo do cliente; devolução, quilometragem e cálculo de diárias; filtros e ordenação dos relatórios; valores padrão e atributos de validação dos modelos; e configuração e persistência das entidades no contexto.

Entre os limites exercitados estão saldo exatamente igual ao valor da diária e devolução no mesmo dia, que deve cobrar pelo menos uma diária. O conjunto também registra de forma explícita um comportamento incorreto observado na criação de aluguel: o saldo é validado, mas não é debitado.

## 3. Resultados da execução e da cobertura

Na execução registrada, os 86 testes passaram: **86 aprovados, nenhum falho e nenhum ignorado**. A coleta de cobertura contabilizou 416 linhas cobertas de 422 linhas coletáveis. Assim, a cobertura de linhas foi de **98,5%**. A cobertura de ramos foi de **95%** (57 de 60), e a ferramenta reportou **100% de métodos exercitados** (85 de 85). Desses métodos, 82 foram totalmente cobertos (96,4%).

| Indicador | Resultado | Critério mínimo | Situação |
|---|---:|---:|---|
| Classes em escopo exercitadas | 13/13 (100%) | 10 | Atendido |
| Métodos declarados sem construtores | 33/33 | 20 | Atendido |
| Linhas cobertas | 416/422 (98,5%) | 70% | Atendido |
| Ramos cobertos | 57/60 (95%) | — | Informativo |
| Métodos exercitados pela ferramenta | 85/85 (100%) | — | Informativo |
| Testes aprovados | 86/86 | — | Informativo |

Por classe, os controllers de aluguéis, clientes e relatórios e o contexto alcançaram 100%. Categorias e fabricantes alcançaram 96%; veículos, 97,5%. O DTO e os cinco modelos chegaram a 100%. Esses percentuais usam a classificação da ferramenta para as classes incluídas na coleta.

As seis linhas e os três ramos descobertos pertencem ao `throw` dos blocos de tratamento de `DbUpdateConcurrencyException` nos métodos `Put` de categorias, fabricantes e veículos. O fluxo de concorrência real não foi reproduzido pelo provedor InMemory. Portanto, a cobertura alta indica execução abrangente do escopo medido, mas não valida esse cenário nem substitui testes com o provedor de banco usado em produção.

## 4. Defeitos e limitações identificados

Os testes e a análise dos dados apontam itens que merecem correção ou validação adicional:

1. **Saldo do cliente:** `PostAluguel` verifica se há saldo, mas não debita o valor da locação. Um teste documenta o comportamento atual; recomenda-se corrigir a operação e atualizar o teste para exigir o débito.
2. **Identificador do veículo:** `PostVeiculo` não zera o `Id` recebido, ao contrário dos cadastros de categoria e fabricante. Convém definir e testar o comportamento esperado para identificadores enviados pelo cliente.
3. **Validações de domínio:** o CPF é validado apenas pelo comprimento de 11 caracteres, sem validar os dígitos; também não há validação para impedir `ValorDiaria` menor ou igual a zero.
4. **Índices únicos:** o banco InMemory não aplica índices únicos. Os índices definidos para CPF e placa não são comprovados por esses testes; requerem teste de integração com um provedor relacional compatível.
5. **Validação HTTP:** os controllers são chamados diretamente nos testes, sem passar pelo pipeline automático de `[ApiController]`. As regras dos modelos são verificadas via `Validator`, mas a resposta HTTP decorrente da validação automática precisa de teste de integração.
6. **Avisos do build:** foram reportados 19 avisos de nulabilidade (CS8618 e CS8602). Não houve falha funcional na execução descrita, mas vale revisar os pontos para evitar problemas futuros.
7. **Escopo não medido:** as 43 funções JavaScript mencionadas no inventário, as migrations e `Program.cs` não entram na cobertura apresentada.

## 5. Reprodução e conclusão

Com o .NET 9 SDK instalado, a partir da raiz da solução, a execução básica é:

```powershell
dotnet build
dotnet test
```

Para gerar a cobertura e o resumo, a partir de `LocadoraAPI.Tests`:

```powershell
dotnet test --settings coverlet.runsettings --collect:"XPlat Code Coverage" --results-directory TestResults
reportgenerator "-reports:TestResults/**/coverage.cobertura.xml" "-targetdir:CoverageReport" "-reporttypes:Html;TextSummary"
```

O relatório HTML é produzido em `LocadoraAPI.Tests/CoverageReport/index.html`. O resultado aqui apresentado registra a medição de 30/11/2026; uma nova execução pode apresentar números diferentes caso o código ou as ferramentas tenham mudado.

Na execução documentada, a LocadoraAPI atende aos limites mínimos da atividade e apresenta cobertura elevada para o código C# incluído. Os resultados também revelam lacunas importantes: débito do saldo, validações de domínio, restrições de unicidade e fluxos que dependem do pipeline HTTP ou de concorrência real. Corrigir esses itens e acrescentar testes de integração aumentaria a confiança para além da cobertura percentual.
