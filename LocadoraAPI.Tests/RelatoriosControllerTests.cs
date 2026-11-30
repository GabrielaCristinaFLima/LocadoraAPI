using LocadoraAPI.Controllers;
using LocadoraAPI.Data;
using LocadoraAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace LocadoraAPI.Tests;

public class RelatoriosControllerTests
{
    private static void SemearDoisFabricantes(Microsoft.EntityFrameworkCore.DbContextOptions<LocadoraContext> o)
    {
        TestDb.Semear(o, c =>
        {
            c.Fabricantes.Add(TestDb.NovoFabricante(1, "Fiat"));
            c.Fabricantes.Add(TestDb.NovoFabricante(2, "Ford"));
            c.Categorias.Add(TestDb.NovaCategoria(1, "SUV"));
            c.Categorias.Add(TestDb.NovaCategoria(2, "Sedan"));
        });
    }

    // ---------- Filtro 1 ----------

    [Fact]
    public async Task VeiculosPorFabricante_FiltraPeloNome()
    {
        var o = TestDb.NovoBanco();
        SemearDoisFabricantes(o);
        TestDb.Semear(o, c =>
        {
            c.Veiculos.Add(TestDb.NovoVeiculo(1, "AAA1A11", fab: 1));
            c.Veiculos.Add(TestDb.NovoVeiculo(2, "BBB2B22", fab: 2));
        });
        using var ctx = new LocadoraContext(o);

        var r = await new RelatoriosController(ctx).GetVeiculosPorFabricante("Fia");

        var ok = Assert.IsType<OkObjectResult>(r.Result);
        var lista = Assert.IsAssignableFrom<IEnumerable<Veiculo>>(ok.Value);
        var v = Assert.Single(lista);
        Assert.Equal("AAA1A11", v.Placa);
    }

    [Fact]
    public async Task VeiculosPorFabricante_SemCorrespondencia_RetornaVazio()
    {
        var o = TestDb.NovoBanco();
        SemearDoisFabricantes(o);
        TestDb.Semear(o, c => c.Veiculos.Add(TestDb.NovoVeiculo(1, fab: 1)));
        using var ctx = new LocadoraContext(o);

        var r = await new RelatoriosController(ctx).GetVeiculosPorFabricante("Toyota");

        var ok = Assert.IsType<OkObjectResult>(r.Result);
        Assert.Empty(Assert.IsAssignableFrom<IEnumerable<Veiculo>>(ok.Value));
    }

    // ---------- Filtro 2 ----------

    [Fact]
    public async Task AlugueisAtivos_RetornaSomenteNaoDevolvidos()
    {
        var o = TestDb.NovoBanco();
        TestDb.SemearBase(o);
        TestDb.Semear(o, c =>
        {
            c.Alugueis.Add(TestDb.NovoAluguel(1));
            c.Alugueis.Add(TestDb.NovoAluguel(2, devolucao: DateTime.Now, total: 100m));
        });
        using var ctx = new LocadoraContext(o);

        var r = await new RelatoriosController(ctx).GetAlugueisAtivos();

        var ok = Assert.IsType<OkObjectResult>(r.Result);
        var ativo = Assert.Single(Assert.IsAssignableFrom<IEnumerable<Aluguel>>(ok.Value));
        Assert.Equal(1, ativo.Id);
        Assert.NotNull(ativo.Cliente);
    }

    // ---------- Filtro 3 ----------

    [Fact]
    public async Task HistoricoCliente_CpfSemAlugueis_NotFound()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new RelatoriosController(ctx).GetHistoricoCliente("00000000000");

        var nf = Assert.IsType<NotFoundObjectResult>(r.Result);
        Assert.Contains("00000000000", (string)nf.Value);
    }

    [Fact]
    public async Task HistoricoCliente_RetornaOrdenadoDoMaisRecenteParaOMaisAntigo()
    {
        var o = TestDb.NovoBanco();
        TestDb.SemearBase(o);
        var antigo = DateTime.Now.AddDays(-10);
        var recente = DateTime.Now.AddDays(-1);
        TestDb.Semear(o, c =>
        {
            c.Alugueis.Add(TestDb.NovoAluguel(1, inicio: antigo, devolucao: antigo.AddDays(2), total: 200m));
            c.Alugueis.Add(TestDb.NovoAluguel(2, inicio: recente));
        });
        using var ctx = new LocadoraContext(o);

        var r = await new RelatoriosController(ctx).GetHistoricoCliente("12345678901");

        var ok = Assert.IsType<OkObjectResult>(r.Result);
        var lista = Assert.IsAssignableFrom<IEnumerable<Aluguel>>(ok.Value).ToList();
        Assert.Equal(2, lista.Count);
        Assert.Equal(2, lista[0].Id);
        Assert.Equal(1, lista[1].Id);
    }

    [Fact]
    public async Task HistoricoCliente_NaoMisturaAlugueisDeOutroCliente()
    {
        var o = TestDb.NovoBanco();
        TestDb.SemearBase(o);
        TestDb.Semear(o, c =>
        {
            c.Clientes.Add(TestDb.NovoCliente(2, "22222222222"));
            c.Alugueis.Add(TestDb.NovoAluguel(1, cliente: 1));
            c.Alugueis.Add(TestDb.NovoAluguel(2, cliente: 2));
        });
        using var ctx = new LocadoraContext(o);

        var r = await new RelatoriosController(ctx).GetHistoricoCliente("22222222222");

        var ok = Assert.IsType<OkObjectResult>(r.Result);
        var unico = Assert.Single(Assert.IsAssignableFrom<IEnumerable<Aluguel>>(ok.Value));
        Assert.Equal(2, unico.ClienteId);
    }

    // ---------- Filtro 4 ----------

    [Fact]
    public async Task VeiculosDisponiveisPorCategoria_FiltraCategoriaEDisponibilidade_SemDiferenciarCaixa()
    {
        var o = TestDb.NovoBanco();
        SemearDoisFabricantes(o);
        TestDb.Semear(o, c =>
        {
            c.Veiculos.Add(TestDb.NovoVeiculo(1, "AAA1A11", disp: true, cat: 1));   // SUV disponivel
            c.Veiculos.Add(TestDb.NovoVeiculo(2, "BBB2B22", disp: false, cat: 1));  // SUV alugado
            c.Veiculos.Add(TestDb.NovoVeiculo(3, "CCC3C33", disp: true, cat: 2));   // Sedan disponivel
        });
        using var ctx = new LocadoraContext(o);

        var r = await new RelatoriosController(ctx).GetVeiculosDisponiveisPorCategoria("suv");

        var ok = Assert.IsType<OkObjectResult>(r.Result);
        var v = Assert.Single(Assert.IsAssignableFrom<IEnumerable<Veiculo>>(ok.Value));
        Assert.Equal("AAA1A11", v.Placa);
    }

    // ---------- Filtro 5 ----------

    [Fact]
    public async Task FaturamentoPorCliente_SemAlugueis_RetornaVazio()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new RelatoriosController(ctx).GetFaturamentoPorCliente();

        var ok = Assert.IsType<OkObjectResult>(r);
        Assert.Equal(0, TestDb.Json(ok.Value).GetArrayLength());
    }

    [Fact]
    public async Task FaturamentoPorCliente_SomaPorClienteEOrdenaDecrescente()
    {
        var o = TestDb.NovoBanco();
        TestDb.SemearBase(o);
        TestDb.Semear(o, c =>
        {
            c.Clientes.Add(TestDb.NovoCliente(2, "22222222222"));
            c.Alugueis.Add(TestDb.NovoAluguel(1, cliente: 1, total: 100m, devolucao: DateTime.Now));
            c.Alugueis.Add(TestDb.NovoAluguel(2, cliente: 1, total: 200m, devolucao: DateTime.Now));
            c.Alugueis.Add(TestDb.NovoAluguel(3, cliente: 2, total: 500m, devolucao: DateTime.Now));
            c.Alugueis.Add(TestDb.NovoAluguel(4, cliente: 2));   // em andamento: nao entra na soma
        });
        using var ctx = new LocadoraContext(o);

        var r = await new RelatoriosController(ctx).GetFaturamentoPorCliente();

        var ok = Assert.IsType<OkObjectResult>(r);
        var json = TestDb.Json(ok.Value);
        Assert.Equal(2, json.GetArrayLength());
        Assert.Equal("Cliente 2", json[0].GetProperty("ClienteNome").GetString());
        Assert.Equal(500m, json[0].GetProperty("FaturamentoTotal").GetDecimal());
        Assert.Equal("Cliente 1", json[1].GetProperty("ClienteNome").GetString());
        Assert.Equal(300m, json[1].GetProperty("FaturamentoTotal").GetDecimal());
    }
}
