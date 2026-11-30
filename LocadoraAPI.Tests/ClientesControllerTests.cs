using LocadoraAPI.Controllers;
using LocadoraAPI.Data;
using LocadoraAPI.DTOs;
using LocadoraAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace LocadoraAPI.Tests;

public class ClientesControllerTests
{
    [Fact]
    public async Task GetClientes_SemDados_RetornaListaVazia()
    {
        var o = TestDb.NovoBanco();
        using var ctx = new LocadoraContext(o);

        var r = await new ClientesController(ctx).GetClientes();

        Assert.Empty(r.Value);
    }

    [Fact]
    public async Task GetClientes_ComDois_RetornaDois()
    {
        var o = TestDb.NovoBanco();
        TestDb.Semear(o, c =>
        {
            c.Clientes.Add(TestDb.NovoCliente(1, "11111111111"));
            c.Clientes.Add(TestDb.NovoCliente(2, "22222222222"));
        });
        using var ctx = new LocadoraContext(o);

        var r = await new ClientesController(ctx).GetClientes();

        Assert.Equal(2, r.Value.Count());
    }

    [Fact]
    public async Task GetCliente_Existente_RetornaCliente()
    {
        var o = TestDb.NovoBanco();
        TestDb.Semear(o, c => c.Clientes.Add(TestDb.NovoCliente()));
        using var ctx = new LocadoraContext(o);

        var r = await new ClientesController(ctx).GetCliente(1);

        Assert.Equal("Cliente 1", r.Value.Nome);
    }

    [Fact]
    public async Task GetCliente_Inexistente_RetornaNotFound()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new ClientesController(ctx).GetCliente(99);

        Assert.IsType<NotFoundResult>(r.Result);
    }

    [Fact]
    public async Task PostCliente_DadosValidos_CriaEPersiste()
    {
        var o = TestDb.NovoBanco();
        var dto = new ClienteCreateDTO { Nome = "Ana", CPF = "11122233344", Email = "ana@teste.com", Saldo = 250m };

        using (var ctx = new LocadoraContext(o))
        {
            var r = await new ClientesController(ctx).PostCliente(dto);

            var created = Assert.IsType<CreatedAtActionResult>(r.Result);
            Assert.Equal("GetCliente", created.ActionName);
            var c = Assert.IsType<Cliente>(created.Value);
            Assert.True(c.Id > 0);
        }

        using var ctx2 = new LocadoraContext(o);
        var salvo = Assert.Single(ctx2.Clientes);
        Assert.Equal("Ana", salvo.Nome);
        Assert.Equal(250m, salvo.Saldo);
    }

    [Fact]
    public async Task PutCliente_IdDiferenteDoCorpo_RetornaBadRequest()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new ClientesController(ctx).PutCliente(2, TestDb.NovoCliente(1));

        Assert.IsType<BadRequestObjectResult>(r);
    }

    [Fact]
    public async Task PutCliente_Inexistente_RetornaNotFound()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new ClientesController(ctx).PutCliente(5, TestDb.NovoCliente(5));

        Assert.IsType<NotFoundResult>(r);
    }

    [Fact]
    public async Task PutCliente_Valido_AtualizaCampos()
    {
        var o = TestDb.NovoBanco();
        TestDb.Semear(o, c => c.Clientes.Add(TestDb.NovoCliente()));
        var novo = new Cliente { Id = 1, Nome = "Novo Nome", CPF = "99999999999", Email = "novo@teste.com", Saldo = 10m };

        using (var ctx = new LocadoraContext(o))
        {
            var r = await new ClientesController(ctx).PutCliente(1, novo);
            Assert.IsType<NoContentResult>(r);
        }

        using var ctx2 = new LocadoraContext(o);
        var salvo = ctx2.Clientes.Find(1);
        Assert.Equal("Novo Nome", salvo.Nome);
        Assert.Equal("99999999999", salvo.CPF);
        Assert.Equal("novo@teste.com", salvo.Email);
        Assert.Equal(10m, salvo.Saldo);
    }

    [Fact]
    public async Task DeleteCliente_Inexistente_RetornaNotFound()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var r = await new ClientesController(ctx).DeleteCliente(99);

        Assert.IsType<NotFoundResult>(r);
    }

    [Fact]
    public async Task DeleteCliente_Existente_RemoveDoBanco()
    {
        var o = TestDb.NovoBanco();
        TestDb.Semear(o, c => c.Clientes.Add(TestDb.NovoCliente()));

        using (var ctx = new LocadoraContext(o))
        {
            var r = await new ClientesController(ctx).DeleteCliente(1);
            Assert.IsType<NoContentResult>(r);
        }

        using var ctx2 = new LocadoraContext(o);
        Assert.Empty(ctx2.Clientes);
    }
}
