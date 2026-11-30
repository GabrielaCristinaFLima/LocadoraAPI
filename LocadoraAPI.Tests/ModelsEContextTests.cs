using System.ComponentModel.DataAnnotations;
using LocadoraAPI.Data;
using LocadoraAPI.DTOs;
using LocadoraAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LocadoraAPI.Tests;

public class ModelsEContextTests
{
    private static List<ValidationResult> Validar(object obj)
    {
        var resultados = new List<ValidationResult>();
        Validator.TryValidateObject(obj, new ValidationContext(obj), resultados, true);
        return resultados;
    }

    // ---------- Valores padrao ----------

    [Fact]
    public void Veiculo_NovoVeiculo_EstaDisponivelPorPadrao() =>
        Assert.True(new Veiculo().Disponivel);

    [Fact]
    public void Fabricante_Construtor_InicializaColecaoDeVeiculos()
    {
        var f = new Fabricante();
        Assert.NotNull(f.Veiculos);
        Assert.Empty(f.Veiculos);
    }

    [Fact]
    public void Categoria_NovaCategoria_ColecaoDeVeiculosVazia()
    {
        var c = new Categoria();
        Assert.NotNull(c.Veiculos);
        Assert.Empty(c.Veiculos);
    }

    [Fact]
    public void Cliente_NovoCliente_ColecaoDeAlugueisVazia()
    {
        var c = new Cliente();
        Assert.NotNull(c.Alugueis);
        Assert.Empty(c.Alugueis);
    }

    [Fact]
    public void ClienteCreateDTO_GuardaOsValoresAtribuidos()
    {
        var dto = new ClienteCreateDTO { Nome = "Ana", CPF = "11122233344", Email = "a@a.com", Saldo = 5m };
        Assert.Equal("Ana", dto.Nome);
        Assert.Equal("11122233344", dto.CPF);
        Assert.Equal("a@a.com", dto.Email);
        Assert.Equal(5m, dto.Saldo);
    }

    // ---------- Validacoes (DataAnnotations) ----------

    [Fact]
    public void Cliente_Valido_NaoTemErros() =>
        Assert.Empty(Validar(TestDb.NovoCliente()));

    [Fact]
    public void Cliente_EmailInvalido_GeraErro()
    {
        var c = TestDb.NovoCliente();
        c.Email = "isso-nao-e-email";
        Assert.Contains(Validar(c), e => e.MemberNames.Contains("Email"));
    }

    [Fact]
    public void Cliente_CpfComMaisDe11Caracteres_GeraErro()
    {
        var c = TestDb.NovoCliente(cpf: "123456789012");
        Assert.Contains(Validar(c), e => e.MemberNames.Contains("CPF"));
    }

    [Fact]
    public void Cliente_SemNome_GeraErro()
    {
        var c = TestDb.NovoCliente();
        c.Nome = null;
        Assert.Contains(Validar(c), e => e.MemberNames.Contains("Nome"));
    }

    [Fact]
    public void Veiculo_PlacaComMaisDe8Caracteres_GeraErro()
    {
        var v = TestDb.NovoVeiculo(placa: "ABCDEFGHI");
        Assert.Contains(Validar(v), e => e.MemberNames.Contains("Placa"));
    }

    [Fact]
    public void Veiculo_Valido_NaoTemErros() =>
        Assert.Empty(Validar(TestDb.NovoVeiculo()));

    [Fact]
    public void Categoria_NomeComMaisDe50Caracteres_GeraErro()
    {
        var c = TestDb.NovaCategoria(nome: new string('x', 51));
        Assert.Contains(Validar(c), e => e.MemberNames.Contains("Nome"));
    }

    [Fact]
    public void Fabricante_SemNome_GeraErro()
    {
        var f = new Fabricante { Nome = null };
        Assert.Contains(Validar(f), e => e.MemberNames.Contains("Nome"));
    }

    // ---------- LocadoraContext ----------

    [Fact]
    public void Context_ModeloPossuiIndiceUnicoParaCpfEPlaca()
    {
        using var ctx = new LocadoraContext(TestDb.NovoBanco());

        var idxCpf = ctx.Model.FindEntityType(typeof(Cliente)).GetIndexes();
        var idxPlaca = ctx.Model.FindEntityType(typeof(Veiculo)).GetIndexes();

        Assert.Contains(idxCpf, i => i.IsUnique && i.Properties.Any(p => p.Name == "CPF"));
        Assert.Contains(idxPlaca, i => i.IsUnique && i.Properties.Any(p => p.Name == "Placa"));
    }

    [Fact]
    public void Context_PersisteECarregaCadaEntidade()
    {
        var o = TestDb.NovoBanco();
        TestDb.SemearBase(o);
        TestDb.Semear(o, c => c.Alugueis.Add(TestDb.NovoAluguel()));

        using var ctx = new LocadoraContext(o);
        Assert.Single(ctx.Fabricantes);
        Assert.Single(ctx.Categorias);
        Assert.Single(ctx.Clientes);
        Assert.Single(ctx.Veiculos);
        Assert.Single(ctx.Alugueis);
    }
}
