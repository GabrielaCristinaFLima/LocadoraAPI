using LocadoraAPI.Controllers;
using LocadoraAPI.Data;
using LocadoraAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace LocadoraAPI.Tests;

public class CategoriasControllerTests
{
    [Fact]
    public async Task GetCategorias_SemDados_RetornaVazio()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new CategoriasController(ctx).GetCategorias();

        Assert.Empty(r.Value);
    }

    [Fact]
    public async Task GetCategorias_ComDados_RetornaTodas()
    {
        var o = TestDb.NovoBanco();
        TestDb.Semear(o, c =>
        {
            c.Categorias.Add(TestDb.NovaCategoria(1, "SUV"));
            c.Categorias.Add(TestDb.NovaCategoria(2, "Sedan"));
        });
        using var ctx = new LocadoraContext(o);

        var r = await new CategoriasController(ctx).GetCategorias();

        Assert.Equal(2, r.Value.Count());
    }

    [Fact]
    public async Task GetCategoria_Existente_Retorna()
    {
        var o = TestDb.NovoBanco();
        TestDb.Semear(o, c => c.Categorias.Add(TestDb.NovaCategoria()));
        using var ctx = new LocadoraContext(o);

        var r = await new CategoriasController(ctx).GetCategoria(1);

        Assert.Equal("SUV", r.Value.Nome);
    }

    [Fact]
    public async Task GetCategoria_Inexistente_NotFound()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new CategoriasController(ctx).GetCategoria(9);

        Assert.IsType<NotFoundResult>(r.Result);
    }

    [Fact]
    public async Task PostCategoria_IgnoraIdInformadoEGeraNovo()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new CategoriasController(ctx).PostCategoria(TestDb.NovaCategoria(77, "Esportivo"));

        var created = Assert.IsType<CreatedAtActionResult>(r.Result);
        var c = Assert.IsType<Categoria>(created.Value);
        Assert.NotEqual(77, c.Id);
        Assert.Equal("Esportivo", c.Nome);
    }

    [Fact]
    public async Task PutCategoria_IdDiferente_BadRequest()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new CategoriasController(ctx).PutCategoria(1, TestDb.NovaCategoria(2));

        Assert.IsType<BadRequestResult>(r);
    }

    [Fact]
    public async Task PutCategoria_Inexistente_NotFound()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new CategoriasController(ctx).PutCategoria(5, TestDb.NovaCategoria(5));

        Assert.IsType<NotFoundResult>(r);
    }

    [Fact]
    public async Task PutCategoria_Valida_Atualiza()
    {
        var o = TestDb.NovoBanco();
        TestDb.Semear(o, c => c.Categorias.Add(TestDb.NovaCategoria()));

        using (var ctx = new LocadoraContext(o))
        {
            var r = await new CategoriasController(ctx).PutCategoria(1, TestDb.NovaCategoria(1, "Utilitario"));
            Assert.IsType<NoContentResult>(r);
        }

        using var ctx2 = new LocadoraContext(o);
        Assert.Equal("Utilitario", ctx2.Categorias.Find(1).Nome);
    }

    [Fact]
    public async Task DeleteCategoria_Inexistente_NotFound()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new CategoriasController(ctx).DeleteCategoria(1);

        Assert.IsType<NotFoundResult>(r);
    }

    [Fact]
    public async Task DeleteCategoria_Existente_Remove()
    {
        var o = TestDb.NovoBanco();
        TestDb.Semear(o, c => c.Categorias.Add(TestDb.NovaCategoria()));

        using (var ctx = new LocadoraContext(o))
        {
            var r = await new CategoriasController(ctx).DeleteCategoria(1);
            Assert.IsType<NoContentResult>(r);
        }

        using var ctx2 = new LocadoraContext(o);
        Assert.Empty(ctx2.Categorias);
    }
}
