using LocadoraAPI.Controllers;
using LocadoraAPI.Data;
using LocadoraAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace LocadoraAPI.Tests;

public class VeiculosControllerTests
{
    [Fact]
    public async Task GetVeiculos_SemDados_RetornaListaVazia()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new VeiculosController(ctx).GetVeiculos();

        var ok = Assert.IsType<OkObjectResult>(r);
        Assert.Equal(0, TestDb.Json(ok.Value).GetArrayLength());
    }

    [Fact]
    public async Task GetVeiculos_ComDados_RetornaComFabricanteECategoria()
    {
        var o = TestDb.NovoBanco();
        TestDb.SemearBase(o);
        using var ctx = new LocadoraContext(o);

        var r = await new VeiculosController(ctx).GetVeiculos();

        var ok = Assert.IsType<OkObjectResult>(r);
        var json = TestDb.Json(ok.Value);
        Assert.Equal(1, json.GetArrayLength());
        Assert.Equal("Modelo 1", json[0].GetProperty("Modelo").GetString());
        Assert.Equal("Fiat", json[0].GetProperty("Fabricante").GetProperty("Nome").GetString());
        Assert.Equal("SUV", json[0].GetProperty("Categoria").GetProperty("Nome").GetString());
    }

    [Fact]
    public async Task GetVeiculo_Existente_RetornaComRelacionamentos()
    {
        var o = TestDb.NovoBanco();
        TestDb.SemearBase(o);
        using var ctx = new LocadoraContext(o);

        var r = await new VeiculosController(ctx).GetVeiculo(1);

        Assert.Equal("ABC1D23", r.Value.Placa);
        Assert.NotNull(r.Value.Fabricante);
        Assert.NotNull(r.Value.Categoria);
    }

    [Fact]
    public async Task GetVeiculo_Inexistente_NotFoundComMensagem()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new VeiculosController(ctx).GetVeiculo(99);

        var nf = Assert.IsType<NotFoundObjectResult>(r.Result);
        Assert.Equal("Veículo não encontrado.", nf.Value);
    }

    [Fact]
    public async Task PostVeiculo_Valido_CriaEPersiste()
    {
        var o = TestDb.NovoBanco();
        TestDb.Semear(o, c =>
        {
            c.Fabricantes.Add(TestDb.NovoFabricante());
            c.Categorias.Add(TestDb.NovaCategoria());
        });

        using (var ctx = new LocadoraContext(o))
        {
            var r = await new VeiculosController(ctx).PostVeiculo(TestDb.NovoVeiculo(id: 0));

            var created = Assert.IsType<CreatedAtActionResult>(r.Result);
            Assert.Equal("GetVeiculo", created.ActionName);
            Assert.IsType<Veiculo>(created.Value);
        }

        using var ctx2 = new LocadoraContext(o);
        Assert.Single(ctx2.Veiculos);
    }

    [Fact]
    public async Task PostVeiculo_FabricanteInvalido_BadRequest()
    {
        var o = TestDb.NovoBanco();
        TestDb.Semear(o, c => c.Categorias.Add(TestDb.NovaCategoria()));
        using var ctx = new LocadoraContext(o);

        var r = await new VeiculosController(ctx).PostVeiculo(TestDb.NovoVeiculo(id: 0, fab: 99));

        var bad = Assert.IsType<BadRequestObjectResult>(r.Result);
        Assert.Equal("Fabricante inválido.", bad.Value);
    }

    [Fact]
    public async Task PostVeiculo_CategoriaInvalida_BadRequest()
    {
        var o = TestDb.NovoBanco();
        TestDb.Semear(o, c => c.Fabricantes.Add(TestDb.NovoFabricante()));
        using var ctx = new LocadoraContext(o);

        var r = await new VeiculosController(ctx).PostVeiculo(TestDb.NovoVeiculo(id: 0, cat: 99));

        var bad = Assert.IsType<BadRequestObjectResult>(r.Result);
        Assert.Equal("Categoria inválida.", bad.Value);
    }

    [Fact]
    public async Task PutVeiculo_IdDiferente_BadRequest()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new VeiculosController(ctx).PutVeiculo(2, TestDb.NovoVeiculo(1));

        Assert.IsType<BadRequestObjectResult>(r);
    }

    [Fact]
    public async Task PutVeiculo_Inexistente_NotFound()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new VeiculosController(ctx).PutVeiculo(77, TestDb.NovoVeiculo(77, "ZZZ9Z99"));

        Assert.IsType<NotFoundResult>(r);
    }

    [Fact]
    public async Task PutVeiculo_Valido_AtualizaQuilometragem()
    {
        var o = TestDb.NovoBanco();
        TestDb.SemearBase(o);

        using (var ctx = new LocadoraContext(o))
        {
            var r = await new VeiculosController(ctx).PutVeiculo(1, TestDb.NovoVeiculo(1, km: 5000));
            Assert.IsType<NoContentResult>(r);
        }

        using var ctx2 = new LocadoraContext(o);
        Assert.Equal(5000, ctx2.Veiculos.Find(1).Quilometragem);
    }

    [Fact]
    public async Task DeleteVeiculo_Inexistente_NotFound()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new VeiculosController(ctx).DeleteVeiculo(1);

        Assert.IsType<NotFoundResult>(r);
    }

    [Fact]
    public async Task DeleteVeiculo_Existente_Remove()
    {
        var o = TestDb.NovoBanco();
        TestDb.SemearBase(o);

        using (var ctx = new LocadoraContext(o))
        {
            var r = await new VeiculosController(ctx).DeleteVeiculo(1);
            Assert.IsType<NoContentResult>(r);
        }

        using var ctx2 = new LocadoraContext(o);
        Assert.Empty(ctx2.Veiculos);
    }
}
