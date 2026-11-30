{
  "titulo": "Relatório Técnico de Qualidade e Cobertura de Testes — LocadoraAPI",
  "dataMedicao": "2026-11-30",
  "repositorio": "https://github.com/GabrielaCristinaFLima/LocadoraAPI",
  "pacoteEntrega": "LocadoraAPI-entrega.zip",
  "descricaoSoftware": {
    "objetivo": "Aplicação Web API para gerenciamento de locação de veículos com front-end estático.",
    "stack": [
      "C#",
      "ASP.NET Core Web API (.NET 9)",
      "Entity Framework Core 9 (SQL Server e EF Core InMemory)",
      "Swagger",
      "xUnit 2.9.2",
      "coverlet.collector 6.0.2",
      "ReportGenerator 5.6.1"
    ],
    "estrutura": {
      "LocadoraAPI-4.0": [
        "Controllers (6 controladores REST)",
        "Models (5 modelos)",
        "DTOs (ClienteCreateDTO)",
        "Data (LocadoraContext)",
        "Migrations",
        "LocadoraFront (HTML/JS/CSS)"
      ],
      "LocadoraAPI.Tests": [
        "7 suítes de teste xUnit",
        "TestDb.cs (banco InMemory isolado por teste)",
        "coverlet.runsettings",
        "rodar-cobertura.ps1",
        "CoverageReport"
      ],
      "docs": [
        "01-metricas.txt",
        "02-cobertura.txt",
        "02b-summary-ferramenta.txt",
        "03-casos-de-teste.txt",
        "04-defeitos-e-limitacoes.txt",
        "05-como-executar.txt"
      ]
    },
    "regrasDeNegocio": [
      "Bloqueio de locação para veículo indisponível e liberação na devolução ou exclusão do aluguel.",
      "Validação de saldo do cliente e cálculo de diárias na devolução (mínimo de 1 diária, inclusive no mesmo dia).",
      "Operações CRUD e filtros/relatórios via RelatoriosController."
    ]
  },
  "elegibilidadeEInventario": {
    "requisitosMinimos": {
      "classesOuArquivosMinimo": 10,
      "metodosOuFuncoesMinimo": 20,
      "coberturaMinimaPercentual": 70.0
    },
    "contagens": {
      "classesEmEscopo": {
        "existentes": 13,
        "testadas": 13,
        "percentual": 100.0
      },
      "arquivosProducaoSemMigrations": {
        "existentes": 14,
        "classesEmEscopo": 13,
        "observacao": "Inclui Program.cs (bootstrap); LocadoraFront fora do escopo"
      },
      "metodosDeclaradosSemConstrutores": {
        "existentes": 33,
        "testados": 33,
        "percentual": 100.0,
        "detalhe": "30 actions + 2 métodos auxiliares + OnModelCreating"
      },
      "metodosDeclaradosComConstrutores": {
        "existentes": 41,
        "testados": 41,
        "percentual": 100.0
      },
      "metodosFerramentaCobertura": {
        "existentes": 85,
        "exercitados": 85,
        "totalmenteCobertos": 82,
        "percentualExercitados": 100.0,
        "percentualTotalmenteCobertos": 96.4
      }
    }
  },
  "casosDeTeste": {
    "total": 86,
    "aprovados": 86,
    "falhos": 0,
    "ignorados": 0,
    "tipoAtributo": "[Fact]",
    "tecnicas": [
      "Partição de equivalência (existente/inexistente, válido/inválido)",
      "Análise de valor-limite (saldo igual à diária, devolução no mesmo dia com mínimo de 1 diária)",
      "Regras de negócio e validação de modelos (DataAnnotations via Validator, disponibilidade, saldo, cálculo de diárias)"
    ],
    "isolamento": "TestDb.NovoBanco (EF Core InMemory novo por teste)",
    "distribuicaoPorSuite": [
      { "suite": "AlugueisControllerTests", "casos": 20 },
      { "suite": "ModelsEContextTests", "casos": 15 },
      { "suite": "VeiculosControllerTests", "casos": 12 },
      { "suite": "ClientesControllerTests", "casos": 10 },
      { "suite": "CategoriasControllerTests", "casos": 10 },
      { "suite": "FabricantesControllerTests", "casos": 10 },
      { "suite": "RelatoriosControllerTests", "casos": 9 }
    ]
  },
  "cobertura": {
    "ferramentas": [
      "dotnet test (xUnit 2.9.2)",
      "coverlet.collector 6.0.2",
      "ReportGenerator 5.6.1"
    ],
    "formulaLinhas": "(Linhas cobertas / Linhas coletáveis) * 100",
    "exclusoes": [
      "Migrations/**",
      "Program.cs",
      "LocadoraFront (front-end estático)"
    ],
    "resultados": {
      "linhasPercentual": 98.5,
      "linhasCobertas": 416,
      "linhasColetaveis": 422,
      "ramosPercentual": 95.0,
      "ramosCobertos": 57,
      "ramosTotais": 60,
      "metodosPercentual": 100.0
    }
  },
  "defeitosELimitacoes": [
    "PostAluguel valida o saldo do cliente mas não debita o valor (documentado por teste).",
    "EF Core InMemory não aplica índices únicos (CPF e placa duplicados).",
    "PostVeiculo não zera o Id recebido, ao contrário de PostCategoria e PostFabricante.",
    "Ausência de validação estrita de formato de CPF (apenas StringLength(11)) e de ValorDiaria > 0.",
    "Chamadas diretas a controllers não passam pela validação automática de [ApiController] (coberta via Validator nos testes de modelo).",
    "Build apresenta 19 avisos de nulabilidade (CS8618 e CS8602) sem impacto funcional.",
    "Fora do escopo: front-end estático (43 funções JS), Migrations/** e Program.cs."
  ]
}