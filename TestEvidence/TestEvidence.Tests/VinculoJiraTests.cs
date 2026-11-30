using AppsCm.Compartilhado;
using TestEvidence.Models;
using Xunit;

namespace TestEvidence.Tests;

[Collection("CatalogoCompartilhado")]
public sealed class VinculoJiraTests : IDisposable
{
  private readonly string _pasta = Path.Combine(Path.GetTempPath(), "te-tests-" + Guid.NewGuid().ToString("N"));
  private readonly string? _anterior = Environment.GetEnvironmentVariable(PastaCompartilhada.VariavelPasta);

  public VinculoJiraTests() => Environment.SetEnvironmentVariable(PastaCompartilhada.VariavelPasta, _pasta);

  public void Dispose()
  {
    Environment.SetEnvironmentVariable(PastaCompartilhada.VariavelPasta, _anterior);
    try { Directory.Delete(_pasta, recursive: true); } catch (IOException) { }
  }

  [Fact]
  public void ProjetoNovoNasceComAChave_ExistenteSemChaveRecebe_ComOutraChaveNaoMuda()
  {
    var s = new SessaoEvidencia();
    Assert.True(VinculoCatalogo.Vincular(s, "Cliente X", "RM Folha", "DEMO"));
    Assert.Equal("DEMO", CatalogoClientes.Carregar().PorChaveJira("DEMO")!.Value.Item2.Nome == "RM Folha" ? "DEMO" : "");

    var cliente = CatalogoClientes.ObterOuCriarCliente("Cliente X", "t");
    CatalogoClientes.ObterOuCriarProjeto(cliente.Id, "Sem chave", "t");
    Assert.True(VinculoCatalogo.Vincular(new SessaoEvidencia(), "Cliente X", "Sem chave", "OUTRO"));
    Assert.Equal("Sem chave", CatalogoClientes.Carregar().PorChaveJira("OUTRO")!.Value.Item2.Nome);

    Assert.True(VinculoCatalogo.Vincular(new SessaoEvidencia(), "Cliente X", "RM Folha", "TROCADA"));
    Assert.Null(CatalogoClientes.Carregar().PorChaveJira("TROCADA"));
    Assert.NotNull(CatalogoClientes.Carregar().PorChaveJira("DEMO"));
  }
}
