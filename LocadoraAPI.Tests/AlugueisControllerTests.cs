using LocadoraAPI.Controllers;
using LocadoraAPI.Data;
using LocadoraAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace LocadoraAPI.Tests;

public class AlugueisControllerTests
{
    // ---------- GET ----------

    [Fact]
    public async Task GetAlugueis_SemDados_RetornaVazio()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new AlugueisController(ctx).GetAlugueis();

        Assert.Empty(r.Value);
    }

    [Fact]
    public async Task GetAlugueis_ComDados_IncluiClienteEVeiculo()
    {
        var o = TestDb.NovoBanco();
        TestDb.SemearBase(o);
        TestDb.Semear(o, c => c.Alugueis.Add(TestDb.NovoAluguel()));
        using var ctx = new LocadoraContext(o);

        var r = await new AlugueisController(ctx).GetAlugueis();

        var a = Assert.Single(r.Value);
        Assert.NotNull(a.Cliente);
        Assert.NotNull(a.Veiculo);
    }

    [Fact]
    public async Task GetAluguel_Existente_Retorna()
    {
        var o = TestDb.NovoBanco();
        TestDb.SemearBase(o);
        TestDb.Semear(o, c => c.Alugueis.Add(TestDb.NovoAluguel()));
        using var ctx = new LocadoraContext(o);

        var r = await new AlugueisController(ctx).GetAluguel(1);

        Assert.Equal(1, r.Value.Id);
        Assert.NotNull(r.Value.Cliente);
    }

    [Fact]
    public async Task GetAluguel_Inexistente_NotFound()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new AlugueisController(ctx).GetAluguel(99);

        Assert.IsType<NotFoundResult>(r.Result);
    }

    // ---------- POST (criar aluguel) ----------

    [Fact]
    public async Task PostAluguel_VeiculoInexistente_BadRequest()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new AlugueisController(ctx).PostAluguel(
            new Aluguel { ClienteId = 1, VeiculoId = 99, ValorDiaria = 100m });

        var bad = Assert.IsType<BadRequestObjectResult>(r.Result);
        Assert.Equal("Veículo inválido.", bad.Value);
    }

    [Fact]
    public async Task PostAluguel_VeiculoIndisponivel_BadRequest()
    {
        var o = TestDb.NovoBanco();
        TestDb.SemearBase(o, veiculoDisponivel: false);
        using var ctx = new LocadoraContext(o);

        var r = await new AlugueisController(ctx).PostAluguel(
            new Aluguel { ClienteId = 1, VeiculoId = 1, ValorDiaria = 100m });

        var bad = Assert.IsType<BadRequestObjectResult>(r.Result);
        Assert.Contains("não está disponível", (string)bad.Value);
    }

    [Fact]
    public async Task PostAluguel_ClienteInexistente_BadRequest()
    {
        var o = TestDb.NovoBanco();
        TestDb.Semear(o, c =>
        {
            c.Fabricantes.Add(TestDb.NovoFabricante());
            c.Categorias.Add(TestDb.NovaCategoria());
            c.Veiculos.Add(TestDb.NovoVeiculo());
        });
        using var ctx = new LocadoraContext(o);

        var r = await new AlugueisController(ctx).PostAluguel(
            new Aluguel { ClienteId = 99, VeiculoId = 1, ValorDiaria = 100m });

        var bad = Assert.IsType<BadRequestObjectResult>(r.Result);
        Assert.Equal("Cliente inválido.", bad.Value);
    }

    [Fact]
    public async Task PostAluguel_SaldoInsuficiente_BadRequest()
    {
        var o = TestDb.NovoBanco();
        TestDb.SemearBase(o, saldo: 50m);
        using var ctx = new LocadoraContext(o);

        var r = await new AlugueisController(ctx).PostAluguel(
            new Aluguel { ClienteId = 1, VeiculoId = 1, ValorDiaria = 100m });

        var bad = Assert.IsType<BadRequestObjectResult>(r.Result);
        Assert.Contains("Saldo insuficiente", (string)bad.Value);
    }

    [Fact]
    public async Task PostAluguel_SaldoIgualADiaria_Permite()
    {
        var o = TestDb.NovoBanco();
        TestDb.SemearBase(o, saldo: 100m);
        using var ctx = new LocadoraContext(o);

        var r = await new AlugueisController(ctx).PostAluguel(
            new Aluguel { ClienteId = 1, VeiculoId = 1, ValorDiaria = 100m });

        Assert.IsType<CreatedAtActionResult>(r.Result);
    }

    [Fact]
    public async Task PostAluguel_Valido_CriaAluguelEMarcaVeiculoIndisponivel()
    {
        var o = TestDb.NovoBanco();
        TestDb.SemearBase(o);

        using (var ctx = new LocadoraContext(o))
        {
            var r = await new AlugueisController(ctx).PostAluguel(
                new Aluguel { ClienteId = 1, VeiculoId = 1, ValorDiaria = 100m });

            var created = Assert.IsType<CreatedAtActionResult>(r.Result);
            Assert.Equal("GetAluguel", created.ActionName);
            var a = Assert.IsType<Aluguel>(created.Value);
            Assert.Equal(1000, a.QuilometragemInicial);
            Assert.True((DateTime.Now - a.DataInicio).TotalMinutes < 1);
        }

        using var ctx2 = new LocadoraContext(o);
        Assert.False(ctx2.Veiculos.Find(1).Disponivel);
        Assert.Single(ctx2.Alugueis);
    }

    [Fact]
    public async Task PostAluguel_Valido_NaoDebitaSaldoDoCliente_DocumentaDefeito()
    {
        // DEFEITO ENCONTRADO: o controller valida o saldo, mas nunca o debita.
        // Este teste documenta o comportamento ATUAL. Se o defeito for corrigido,
        // o valor esperado deve passar a ser 400m.
        var o = TestDb.NovoBanco();
        TestDb.SemearBase(o, saldo: 500m);

        using (var ctx = new LocadoraContext(o))
            await new AlugueisController(ctx).PostAluguel(
                new Aluguel { ClienteId = 1, VeiculoId = 1, ValorDiaria = 100m });

        using var ctx2 = new LocadoraContext(o);
        Assert.Equal(500m, ctx2.Clientes.Find(1).Saldo);
    }

    // ---------- PUT devolucao ----------

    [Fact]
    public async Task DevolverVeiculo_AluguelInexistente_NotFound()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new AlugueisController(ctx).DevolverVeiculo(99, 1500);

        var nf = Assert.IsType<NotFoundObjectResult>(r);
        Assert.Equal("Aluguel não encontrado.", nf.Value);
    }

    [Fact]
    public async Task DevolverVeiculo_JaDevolvido_BadRequest()
    {
        var o = TestDb.NovoBanco();
        TestDb.SemearBase(o);
        TestDb.Semear(o, c => c.Alugueis.Add(
            TestDb.NovoAluguel(devolucao: DateTime.Now, total: 100m)));
        using var ctx = new LocadoraContext(o);

        var r = await new AlugueisController(ctx).DevolverVeiculo(1, 1500);

        var bad = Assert.IsType<BadRequestObjectResult>(r);
        Assert.Equal("Este veículo já foi devolvido.", bad.Value);
    }

    [Fact]
    public async Task DevolverVeiculo_QuilometragemMenorQueAtual_BadRequest()
    {
        var o = TestDb.NovoBanco();
        TestDb.SemearBase(o, veiculoDisponivel: false);
        TestDb.Semear(o, c => c.Alugueis.Add(TestDb.NovoAluguel()));
        using var ctx = new LocadoraContext(o);

        var r = await new AlugueisController(ctx).DevolverVeiculo(1, 900);

        Assert.IsType<BadRequestObjectResult>(r);
    }

    [Fact]
    public async Task DevolverVeiculo_MesmoDia_CobraMinimoDeUmaDiaria()
    {
        var o = TestDb.NovoBanco();
        TestDb.SemearBase(o, veiculoDisponivel: false);
        TestDb.Semear(o, c => c.Alugueis.Add(TestDb.NovoAluguel(inicio: DateTime.Now, diaria: 100m)));
        using var ctx = new LocadoraContext(o);

        var r = await new AlugueisController(ctx).DevolverVeiculo(1, 1200);

        var ok = Assert.IsType<OkObjectResult>(r);
        var a = Assert.IsType<Aluguel>(ok.Value);
        Assert.Equal(100m, a.ValorTotal);
        Assert.Equal(1200, a.QuilometragemFinal);
        Assert.NotNull(a.DataDevolucaoReal);
    }

    [Fact]
    public async Task DevolverVeiculo_TresDias_CobraTresDiarias()
    {
        var o = TestDb.NovoBanco();
        TestDb.SemearBase(o, veiculoDisponivel: false);
        TestDb.Semear(o, c => c.Alugueis.Add(
            TestDb.NovoAluguel(inicio: DateTime.Now.AddDays(-3).AddMinutes(-5), diaria: 100m)));
        using var ctx = new LocadoraContext(o);

        var r = await new AlugueisController(ctx).DevolverVeiculo(1, 1500);

        var ok = Assert.IsType<OkObjectResult>(r);
        var a = Assert.IsType<Aluguel>(ok.Value);
        Assert.Equal(300m, a.ValorTotal);
    }

    [Fact]
    public async Task DevolverVeiculo_Valido_LiberaVeiculoEAtualizaQuilometragem()
    {
        var o = TestDb.NovoBanco();
        TestDb.SemearBase(o, veiculoDisponivel: false);
        TestDb.Semear(o, c => c.Alugueis.Add(TestDb.NovoAluguel()));

        using (var ctx = new LocadoraContext(o))
        {
            var r = await new AlugueisController(ctx).DevolverVeiculo(1, 1500);
            Assert.IsType<OkObjectResult>(r);
        }

        using var ctx2 = new LocadoraContext(o);
        var v = ctx2.Veiculos.Find(1);
        Assert.True(v.Disponivel);
        Assert.Equal(1500, v.Quilometragem);
    }

    // ---------- DELETE ----------

    [Fact]
    public async Task DeleteAluguel_Inexistente_NotFound()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new AlugueisController(ctx).DeleteAluguel(99);

        Assert.IsType<NotFoundResult>(r);
    }

    [Fact]
    public async Task DeleteAluguel_EmAndamento_LiberaVeiculo()
    {
        var o = TestDb.NovoBanco();
        TestDb.SemearBase(o, veiculoDisponivel: false);
        TestDb.Semear(o, c => c.Alugueis.Add(TestDb.NovoAluguel()));

        using (var ctx = new LocadoraContext(o))
        {
            var r = await new AlugueisController(ctx).DeleteAluguel(1);
            Assert.IsType<NoContentResult>(r);
        }

        using var ctx2 = new LocadoraContext(o);
        Assert.Empty(ctx2.Alugueis);
        Assert.True(ctx2.Veiculos.Find(1).Disponivel);
    }

    [Fact]
    public async Task DeleteAluguel_JaConcluido_RemoveSemAlterarVeiculo()
    {
        var o = TestDb.NovoBanco();
        TestDb.SemearBase(o, veiculoDisponivel: false);
        TestDb.Semear(o, c => c.Alugueis.Add(
            TestDb.NovoAluguel(devolucao: DateTime.Now, total: 100m)));

        using (var ctx = new LocadoraContext(o))
        {
            var r = await new AlugueisController(ctx).DeleteAluguel(1);
            Assert.IsType<NoContentResult>(r);
        }

        using var ctx2 = new LocadoraContext(o);
        Assert.Empty(ctx2.Alugueis);
        Assert.False(ctx2.Veiculos.Find(1).Disponivel);
    }
}
