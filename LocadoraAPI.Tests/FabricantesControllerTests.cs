using LocadoraAPI.Controllers;
using LocadoraAPI.Data;
using LocadoraAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace LocadoraAPI.Tests;

public class FabricantesControllerTests
{
    [Fact]
    public async Task GetFabricantes_SemDados_RetornaVazio()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new FabricantesController(ctx).GetFabricantes();

        Assert.Empty(r.Value);
    }

    [Fact]
    public async Task GetFabricantes_ComDados_RetornaTodos()
    {
        var o = TestDb.NovoBanco();
        TestDb.Semear(o, c =>
        {
            c.Fabricantes.Add(TestDb.NovoFabricante(1, "Fiat"));
            c.Fabricantes.Add(TestDb.NovoFabricante(2, "Ford"));
        });
        using var ctx = new LocadoraContext(o);

        var r = await new FabricantesController(ctx).GetFabricantes();

        Assert.Equal(2, r.Value.Count());
    }

    [Fact]
    public async Task GetFabricante_Existente_Retorna()
    {
        var o = TestDb.NovoBanco();
        TestDb.Semear(o, c => c.Fabricantes.Add(TestDb.NovoFabricante()));
        using var ctx = new LocadoraContext(o);

        var r = await new FabricantesController(ctx).GetFabricante(1);

        Assert.Equal("Fiat", r.Value.Nome);
    }

    [Fact]
    public async Task GetFabricante_Inexistente_NotFound()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new FabricantesController(ctx).GetFabricante(9);

        Assert.IsType<NotFoundResult>(r.Result);
    }

    [Fact]
    public async Task PostFabricante_IgnoraIdInformadoEGeraNovo()
    {
        var o = TestDb.NovoBanco();
        using var ctx = new LocadoraContext(o);

        var r = await new FabricantesController(ctx).PostFabricante(new Fabricante { Id = 99, Nome = "Honda" });

        var created = Assert.IsType<CreatedAtActionResult>(r.Result);
        var f = Assert.IsType<Fabricante>(created.Value);
        Assert.NotEqual(99, f.Id);
        Assert.Equal("Honda", f.Nome);
    }

    [Fact]
    public async Task PutFabricante_IdDiferente_BadRequest()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new FabricantesController(ctx).PutFabricante(1, TestDb.NovoFabricante(2));

        Assert.IsType<BadRequestResult>(r);
    }

    [Fact]
    public async Task PutFabricante_Inexistente_NotFound()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new FabricantesController(ctx).PutFabricante(5, TestDb.NovoFabricante(5));

        Assert.IsType<NotFoundResult>(r);
    }

    [Fact]
    public async Task PutFabricante_Valido_Atualiza()
    {
        var o = TestDb.NovoBanco();
        TestDb.Semear(o, c => c.Fabricantes.Add(TestDb.NovoFabricante()));

        using (var ctx = new LocadoraContext(o))
        {
            var r = await new FabricantesController(ctx).PutFabricante(1, TestDb.NovoFabricante(1, "Fiat Brasil"));
            Assert.IsType<NoContentResult>(r);
        }

        using var ctx2 = new LocadoraContext(o);
        Assert.Equal("Fiat Brasil", ctx2.Fabricantes.Find(1).Nome);
    }

    [Fact]
    public async Task DeleteFabricante_Inexistente_NotFound()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new FabricantesController(ctx).DeleteFabricante(1);

        Assert.IsType<NotFoundResult>(r);
    }

    [Fact]
    public async Task DeleteFabricante_Existente_Remove()
    {
        var o = TestDb.NovoBanco();
        TestDb.Semear(o, c => c.Fabricantes.Add(TestDb.NovoFabricante()));

        using (var ctx = new LocadoraContext(o))
        {
            var r = await new FabricantesController(ctx).DeleteFabricante(1);
            Assert.IsType<NoContentResult>(r);
        }

        using var ctx2 = new LocadoraContext(o);
        Assert.Empty(ctx2.Fabricantes);
    }
}
