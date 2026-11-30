using AppsCm.Compartilhado;
using Xunit;

namespace TestEvidence.Tests;

/// <summary>Usa a variável APPSCM_PASTA_COMPARTILHADA para gravar numa pasta temporária, nunca no catálogo real.</summary>
[Collection("CatalogoCompartilhado")]
public sealed class CatalogoPorChaveJiraTests : IDisposable
{
  private readonly string _pasta = Path.Combine(Path.GetTempPath(), "te-tests-" + Guid.NewGuid().ToString("N"));
  private readonly string? _anterior = Environment.GetEnvironmentVariable(PastaCompartilhada.VariavelPasta);

  public CatalogoPorChaveJiraTests()
  {
    Environment.SetEnvironmentVariable(PastaCompartilhada.VariavelPasta, _pasta);
  }

  public void Dispose()
  {
    Environment.SetEnvironmentVariable(PastaCompartilhada.VariavelPasta, _anterior);
    try { Directory.Delete(_pasta, recursive: true); } catch (IOException) { }
  }

  [Fact]
  public void UsaAPastaTemporaria()
  {
    Assert.Equal(_pasta, PastaCompartilhada.Caminho);
  }

  [Fact]
  public void CatalogoVazio_NaoAchaNada()
  {
    Assert.Null(CatalogoClientes.Carregar().PorChaveJira("DEMO"));
  }

  [Fact]
  public void AchaClienteEProjetoPelaChave_SemDiferenciarMaiusculas()
  {
    var cliente = CatalogoClientes.ObterOuCriarCliente("Cliente X", "teste");
    var projeto = CatalogoClientes.ObterOuCriarProjeto(cliente.Id, "RM Folha", "teste", "DEMO");

    var achado = CatalogoClientes.Carregar().PorChaveJira("demo");
    Assert.NotNull(achado);
    Assert.Equal(cliente.Id, achado.Value.Item1.Id);
    Assert.Equal(projeto.Id, achado.Value.Item2.Id);
    Assert.Null(CatalogoClientes.Carregar().PorChaveJira("OUTRO"));
  }

  [Fact]
  public void IgnoraProjetoEClienteInativos()
  {
    var cliente = CatalogoClientes.ObterOuCriarCliente("Cliente Y", "teste");
    var projeto = CatalogoClientes.ObterOuCriarProjeto(cliente.Id, "Proj", "teste", "INAT");

    CatalogoClientes.Desativar(cliente.Id, projeto.Id);
    Assert.Null(CatalogoClientes.Carregar().PorChaveJira("INAT"));

    CatalogoClientes.Reativar(cliente.Id, projeto.Id);
    Assert.NotNull(CatalogoClientes.Carregar().PorChaveJira("INAT"));

    CatalogoClientes.Desativar(cliente.Id);
    Assert.Null(CatalogoClientes.Carregar().PorChaveJira("INAT"));
  }
}
