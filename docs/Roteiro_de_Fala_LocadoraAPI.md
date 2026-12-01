# Roteiro para ensaio — LocadoraAPI

Este roteiro acompanha a apresentação de 13 slides e ajuda a ensaiar. Os textos essenciais também estão projetados nos próprios slides.

## Slide 1 — Qualidade em LocadoraAPI

“Vamos apresentar os testes automatizados feitos na LocadoraAPI, explicar os percentuais de cobertura e mostrar um problema de regra de negócio que os testes registraram.”

## Slide 2 — Contexto do sistema

“A aplicação gerencia clientes, veículos, categorias, fabricantes, aluguéis e relatórios. API é a parte que recebe pedidos da interface e devolve respostas. Os controllers recebem essas ações e encaminham para a lógica correspondente. O Entity Framework Core conecta os objetos C# ao SQL Server para consultar ou gravar os dados.”

## Slide 3 — Demonstração do sistema

“Agora vamos mostrar a aplicação em funcionamento.” Iniciem o vídeo e acompanhem a interface e os recursos apresentados. O arquivo `Locadora.mp4` deve ficar ao lado do HTML.

## Slide 4 — Por que testar?

“Um teste automatizado executa uma situação planejada e confere se o resultado corresponde ao esperado. Por exemplo, um caso tenta criar um aluguel para um veículo indisponível e verifica se a API rejeita a operação.”

“xUnit é a ferramenta que organiza e executa os casos. Os testes usam EF Core InMemory, um banco temporário em memória, para que cada cenário comece separado e com os próprios dados.”

## Slide 5 — Organização dos testes

“São 86 casos, agrupados em sete suítes. Aluguéis tem 20 porque reúne consulta, criação, validações, devolução e exclusão. As demais suítes cobrem modelos e contexto, veículos, clientes, categorias, fabricantes e relatórios.”

## Slide 6 — Como um teste funciona

“Cada teste segue três passos chamados Arrange, Act e Assert: preparar, executar e conferir. Primeiro, cria-se um banco de teste e os dados necessários. Depois, chama-se uma ação da API. Por fim, confere-se a resposta e se os dados mudaram como esperado.”

“No exemplo de criação, um teste verifica se o aluguel foi registrado e se o veículo passou a ficar indisponível. Os controllers são chamados diretamente, sem uma requisição HTTP completa.”

## Slide 7 — O que significa cobertura

“Cobertura é uma medida de quanto do código foi alcançado durante os testes. Linhas contam trechos executados; ramos contam caminhos de decisão, como verdadeiro ou falso; métodos são funções que podem ser chamadas.”

“Coverlet coleta esses dados e ReportGenerator organiza o resumo. Cobertura ajuda a localizar áreas pouco testadas, mas não prova, sozinha, que o comportamento está correto.”

## Slide 8 — Resultados da execução

“Na execução registrada, os 86 testes passaram. Foram percorridas 416 de 422 linhas, ou 98,5%, e 57 de 60 ramos, ou 95%. Todos os 85 métodos identificados foram chamados ao menos uma vez.”

“Isso não significa que todos os métodos foram percorridos completamente: 82 de 85 foram totalmente cobertos, ou 96,4%. A diferença aparece porque chamar um método não garante passar por todos os seus caminhos.”

## Slide 9 — Regras de negócio

“Os testes verificam que um veículo indisponível não pode ser alugado. Ao criar uma locação, o veículo fica indisponível; na devolução ou exclusão de um aluguel em andamento, ele é liberado.”

“Também verificam saldo menor que a diária, saldo exatamente igual à diária e devolução no mesmo dia, que cobra pelo menos uma diária. Na devolução, conferem ainda quilometragem e disponibilidade.”

## Slide 10 — Consultas e relatórios

“Os nove testes de relatórios verificam filtros por fabricante e categoria, disponibilidade dos veículos, histórico por cliente e faturamento por cliente. Um filtro limita a consulta a resultados que atendam a uma condição.”

“No histórico, os testes conferem que só apareçam os aluguéis daquele cliente, em ordem do mais recente para o mais antigo. No faturamento, somam aluguéis concluídos por cliente, ordenam do maior para o menor e deixam de fora aluguéis em andamento.”

## Slide 11 — Defeito no saldo

“O teste do saldo usa um cliente com R$ 500 e uma diária de R$ 100. A API valida o saldo, mas, depois da operação de criação, ele continua em R$ 500. O teste registra o comportamento; não corrige o código.”

“Esse teste pode passar mesmo com o defeito, porque foi escrito para confirmar o comportamento atual. Por isso, 86 testes aprovados não significa que não exista nenhum problema.”

## Slide 12 — Limites e melhorias

“O banco InMemory é simulado e não aplica algumas regras do SQL Server, como impedir CPF e placa duplicados por índice único. Os controllers são chamados diretamente; por isso, não testamos a aplicação recebendo uma requisição HTTP completa.”

“Seis linhas e três caminhos de tratamento de concorrência não foram exercitados. Concorrência é quando duas atualizações tentam alterar dados ao mesmo tempo. Um teste de integração, que conecta a API a um banco relacional e ao pipeline HTTP, pode verificar esses casos.”

## Slide 13 — Conclusão

“Os critérios mínimos da atividade foram atendidos, e os testes cobrem comportamentos importantes da locadora. Além das métricas, eles registraram uma falha concreta no débito do saldo.”

“Como próximos passos, propomos corrigir essa regra, acrescentar testes de integração com banco relacional e requisições HTTP, revisar as validações de domínio e tratar os avisos de nulabilidade.”

## Respostas rápidas

- **100% dos métodos significa que tudo foi coberto?** Não. Todos os 85 métodos foram chamados, mas somente 82 tiveram todas as linhas cobertas.
- **98,5% de linhas garante que não existem defeitos?** Não. A cobertura mede execução, não comprova que todas as regras estão corretas.
- **O teste do saldo corrigiu o problema?** Não. Ele registra o comportamento atual e serve de evidência para a correção.
- **A aplicação foi testada por requisições HTTP completas?** Não. Os testes chamam os controllers diretamente.
