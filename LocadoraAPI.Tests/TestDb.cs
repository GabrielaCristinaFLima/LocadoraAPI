using System.Text.Json;
using LocadoraAPI.Data;
using LocadoraAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LocadoraAPI.Tests;

/// <summary>
/// Utilitarios dos testes: cria um banco EF Core InMemory isolado por teste
/// e fabrica entidades validas (todos os campos [Required] preenchidos).
/// </summary>
public static class TestDb
{
    public static DbContextOptions<LocadoraContext> NovoBanco() =>
        new DbContextOptionsBuilder<LocadoraContext>()
            .UseInMemoryDatabase("locadora_" + Guid.NewGuid())
            .Options;

    public static void Semear(DbContextOptions<LocadoraContext> o, Action<LocadoraContext> seed)
    {
        using var ctx = new LocadoraContext(o);
        seed(ctx);
        ctx.SaveChanges();
    }

    /// <summary>Fabricante 1, Categoria 1, Cliente 1 e Veiculo 1.</summary>
    public static void SemearBase(DbContextOptions<LocadoraContext> o,
        bool veiculoDisponivel = true, decimal saldo = 500m)
    {
        Semear(o, c =>
        {
            c.Fabricantes.Add(NovoFabricante());
            c.Categorias.Add(NovaCategoria());
            c.Clientes.Add(NovoCliente(saldo: saldo));
            c.Veiculos.Add(NovoVeiculo(disp: veiculoDisponivel));
        });
    }

    public static Fabricante NovoFabricante(int id = 1, string nome = "Fiat") =>
        new() { Id = id, Nome = nome };

    public static Categoria NovaCategoria(int id = 1, string nome = "SUV") =>
        new() { Id = id, Nome = nome, Descricao = "Descricao " + nome };

    public static Cliente NovoCliente(int id = 1, string cpf = "12345678901", decimal saldo = 500m) =>
        new() { Id = id, Nome = "Cliente " + id, CPF = cpf, Email = "c" + id + "@teste.com", Saldo = saldo };

    public static Veiculo NovoVeiculo(int id = 1, string placa = "ABC1D23", bool disp = true,
        int km = 1000, int fab = 1, int cat = 1) =>
        new()
        {
            Id = id, Modelo = "Modelo " + id, AnoFabricacao = 2022, Placa = placa,
            Quilometragem = km, Disponivel = disp, FabricanteId = fab, CategoriaId = cat
        };

    public static Aluguel NovoAluguel(int id = 1, int cliente = 1, int veiculo = 1,
        DateTime? inicio = null, DateTime? devolucao = null, decimal diaria = 100m, decimal? total = null) =>
        new()
        {
            Id = id, ClienteId = cliente, VeiculoId = veiculo,
            DataInicio = inicio ?? DateTime.Now, DataDevolucaoReal = devolucao,
            QuilometragemInicial = 1000, ValorDiaria = diaria, ValorTotal = total
        };

    /// <summary>Converte retornos anonimos (Ok(new {...})) em JSON para facilitar as asserções.</summary>
    public static JsonElement Json(object valor) =>
        JsonDocument.Parse(JsonSerializer.Serialize(valor)).RootElement;
}
