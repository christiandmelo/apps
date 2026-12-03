using System.Drawing;
using System.IO.Compression;
using AppsCm.Compartilhado;
using TestEvidence.Models;
using TestEvidence.Services;
using Xunit;

namespace TestEvidence.Tests;

/// <summary>Documento consolidado (vários cenários da mesma tarefa) e as regras de CenariosDaTarefa. O catálogo aponta para uma pasta temporária.</summary>
[Collection("CatalogoCompartilhado")]
public sealed class DocumentoConsolidadoTests : IDisposable
{
  private readonly string _pasta = Path.Combine(Path.GetTempPath(), "te-tests-" + Guid.NewGuid().ToString("N"));
  private readonly string? _anterior = Environment.GetEnvironmentVariable(PastaCompartilhada.VariavelPasta);

  public DocumentoConsolidadoTests()
  {
    Environment.SetEnvironmentVariable(PastaCompartilhada.VariavelPasta, Path.Combine(_pasta, "compartilhado"));
    Directory.CreateDirectory(_pasta);
  }

  public void Dispose()
  {
    Environment.SetEnvironmentVariable(PastaCompartilhada.VariavelPasta, _anterior);
    try { Directory.Delete(_pasta, recursive: true); } catch (IOException) { }
  }

  /// <summary>Sessão com uma pasta própria e prints de nomes distintos (p-{nome}-N.png).</summary>
  private CenarioDocumento Cenario(string nome, string cenario, ResultadoTeste resultado, int prints, string observacoes = "")
  {
    var pasta = Path.Combine(_pasta, nome);
    Directory.CreateDirectory(Path.Combine(pasta, "img"));
    var s = new SessaoEvidencia
    {
      Id = nome, Tarefa = "DEMO-12", Titulo = "Titulo", Cenario = cenario, Resultado = resultado, Observacoes = observacoes,
      Ambiente = "HML", Testador = "QA", Inicio = new DateTime(2026, 1, 2, 10, 0, 0), Fim = new DateTime(2026, 1, 2, 11, 0, 0),
      JiraUrlIssue = "https://jira.exemplo.test/browse/DEMO-12", Etapas = new() { "Antes", "Resultado" }
    };
    for (var i = 1; i <= prints; i++)
    {
      var arquivo = Path.Combine("img", $"p-{nome}-{i}.png");
      using (var bmp = new Bitmap(40, 30)) bmp.Save(Path.Combine(pasta, arquivo), System.Drawing.Imaging.ImageFormat.Png);
      s.Evidencias.Add(new Evidencia { Etapa = i == 1 ? "Antes" : "Resultado", Ordem = i, ArquivoImagem = arquivo, CapturadoEm = s.Inicio.AddMinutes(i) });
    }
    return new CenarioDocumento(s, pasta);
  }

  private string Gerar(params CenarioDocumento[] cenarios)
  {
    var docx = Path.Combine(_pasta, "consolidado.docx");
    new DocumentoWordService().GerarConsolidado(cenarios, docx);
    using var zip = ZipFile.OpenRead(docx);
    using var r = new StreamReader(zip.GetEntry("word/document.xml")!.Open());
    return r.ReadToEnd();
  }

  [Fact]
  public void Consolidado_TemResumoResultadoGeralTituloPorCenarioNaOrdemPedidaEPrintsSobCadaUm()
  {
    var login = Cenario("a", "Login válido\nsegunda linha do texto", ResultadoTeste.Aprovado, 1);
    var baixa = Cenario("b", "Baixa com juros", ResultadoTeste.Reprovado, 2, "falhou o cálculo");
    var estorno = Cenario("c", "Estorno", ResultadoTeste.ComRessalvas, 1);

    // ordem pedida: baixa, login, estorno
    var xml = Gerar(baixa, login, estorno);

    Assert.Contains("Resumo dos cenários", xml);
    Assert.Contains("Resultado geral", xml);
    Assert.Contains("REPROVADO", xml);
    Assert.Contains("Cenário 1 — Baixa com juros", xml);
    Assert.Contains("Cenário 2 — Login válido", xml);
    Assert.Contains("Cenário 3 — Estorno", xml);
    Assert.Contains("segunda linha do texto", xml);
    Assert.Contains("falhou o cálculo", xml);
    Assert.Contains("<w:hyperlink w:history=\"true\" r:id", xml);

    // o corpo começa no primeiro Heading1; o índice e o resumo ficam antes
    int Titulo(string t) => xml.LastIndexOf(t, StringComparison.Ordinal);
    var t1 = Titulo("Cenário 1 — Baixa com juros");
    var t2 = Titulo("Cenário 2 — Login válido");
    var t3 = Titulo("Cenário 3 — Estorno");
    Assert.True(xml.IndexOf("Resumo dos cenários", StringComparison.Ordinal) < t1);
    Assert.True(t1 < t2 && t2 < t3);

    string Secao(int de, int ate) => xml[de..ate];
    var s1 = Secao(t1, t2);
    var s2 = Secao(t2, t3);
    var s3 = xml[t3..];
    Assert.Contains("p-b-1.png", s1);
    Assert.Contains("p-b-2.png", s1);
    Assert.Equal(2, Contagem(s1, "<w:drawing"));
    Assert.Contains("p-a-1.png", s2);
    Assert.Equal(1, Contagem(s2, "<w:drawing"));
    Assert.Contains("p-c-1.png", s3);
    Assert.Equal(1, Contagem(s3, "<w:drawing"));
    // nenhum print de um cenário aparece na seção de outro
    Assert.DoesNotContain("p-a-1.png", s1 + s3);
    Assert.DoesNotContain("p-b-1.png", s2 + s3);
  }

  [Fact]
  public void Consolidado_TemUmaEntradaDoIndicePorCenarioESoCabecalhoUmaVez()
  {
    var xml = Gerar(Cenario("a", "Um", ResultadoTeste.Aprovado, 1), Cenario("b", "Dois", ResultadoTeste.Aprovado, 1));

    Assert.Contains("TOC \\o \"1-1\"", xml);
    Assert.Contains("w:anchor=\"_Toc100000\"", xml);
    Assert.Contains("w:anchor=\"_Toc100001\"", xml);
    Assert.DoesNotContain("w:anchor=\"_Toc100002\"", xml);
    Assert.DoesNotContain("PAGEREF", xml);   // índice sem número de página: o Word não pede para atualizar campos
    Assert.Equal(1, Contagem(xml, "EVIDÊNCIA DE TESTE"));
    Assert.Equal(1, Contagem(xml, ">Tarefa<"));
    Assert.Contains("APROVADO", xml);
  }

  [Fact]
  public void Consolidado_ComUmaSessaoSoFunciona_ECenarioVazioViraNumero()
  {
    var xml = Gerar(Cenario("a", "", ResultadoTeste.Pendente, 1));

    Assert.Contains(">Cenário 1<", xml);
    Assert.Contains("PENDENTE", xml);
    Assert.Equal(1, Contagem(xml, "<w:drawing"));
  }

  [Fact]
  public void GerarDeSessaoUnica_ContinuaSemResumoNemTituloDeCenario()
  {
    var c = Cenario("a", "Login", ResultadoTeste.Aprovado, 1);
    var docx = Path.Combine(_pasta, "unico.docx");
    new DocumentoWordService().Gerar(c.Sessao, c.PastaSessao, docx);
    using var zip = ZipFile.OpenRead(docx);
    using var r = new StreamReader(zip.GetEntry("word/document.xml")!.Open());
    var xml = r.ReadToEnd();

    Assert.DoesNotContain("Resumo dos cenários", xml);
    Assert.DoesNotContain("Cenário 1 —", xml);
    Assert.Contains("1. Antes", xml);
    Assert.Contains(">Resultado<", xml);
  }

  [Fact]
  public void Ambiente_SoApareceNoDocumentoQuandoPreenchido()
  {
    var comAmbiente = Cenario("a", "Login", ResultadoTeste.Aprovado, 1);
    Assert.Contains(">Ambiente<", Gerar(comAmbiente));
    Assert.Contains(">Ambiente<", GerarUnico(comAmbiente));

    var semAmbiente = Cenario("b", "Login", ResultadoTeste.Aprovado, 1);
    semAmbiente.Sessao.Ambiente = "";
    Assert.DoesNotContain(">Ambiente<", Gerar(semAmbiente));
    Assert.DoesNotContain(">Ambiente<", GerarUnico(semAmbiente));
  }

  private string GerarUnico(CenarioDocumento c)
  {
    var docx = Path.Combine(_pasta, "unico-" + Guid.NewGuid().ToString("N") + ".docx");
    new DocumentoWordService().Gerar(c.Sessao, c.PastaSessao, docx);
    using var zip = ZipFile.OpenRead(docx);
    using var r = new StreamReader(zip.GetEntry("word/document.xml")!.Open());
    return r.ReadToEnd();
  }

  [Theory]
  [InlineData(new[] { ResultadoTeste.Aprovado, ResultadoTeste.Reprovado, ResultadoTeste.ComRessalvas }, ResultadoTeste.Reprovado)]
  [InlineData(new[] { ResultadoTeste.Aprovado, ResultadoTeste.ComRessalvas }, ResultadoTeste.ComRessalvas)]
  [InlineData(new[] { ResultadoTeste.Aprovado, ResultadoTeste.Aprovado }, ResultadoTeste.Aprovado)]
  [InlineData(new[] { ResultadoTeste.Aprovado, ResultadoTeste.Pendente }, ResultadoTeste.Pendente)]
  [InlineData(new ResultadoTeste[0], ResultadoTeste.Pendente)]
  public void ResultadoGeral_SegueARegra(ResultadoTeste[] entradas, ResultadoTeste esperado) =>
    Assert.Equal(esperado, CenariosDaTarefa.ResultadoGeral(entradas));

  [Fact]
  public void MesmaTarefa_IgnoraCaixaEEspacos()
  {
    var a = new SessaoEvidencia { Tarefa = " demo-12 " };
    Assert.True(CenariosDaTarefa.MesmaTarefa(a, new SessaoEvidencia { Tarefa = "DEMO-12" }));
    Assert.False(CenariosDaTarefa.MesmaTarefa(a, new SessaoEvidencia { Tarefa = "DEMO-13" }));
  }

  [Fact]
  public void NovoCenarioDe_CopiaSoOsCamposDaTarefa()
  {
    var origem = new SessaoEvidencia
    {
      Id = "x", Tarefa = "DEMO-12", ClienteId = "c1", Cliente = "AeC", ProjetoId = "p1", Projeto = "Proj", Titulo = "T", Requisito = "R",
      Ambiente = "HML", Testador = "QA", Etapas = new() { "Passo 1", "Resultado" }, JiraChave = "DEMO-12", JiraUrlIssue = "https://j/browse/DEMO-12",
      Cenario = "antigo", CasoTesteChave = "DEMO-T1", Passos = new() { new() { Descricao = "d" } },
      Resultado = ResultadoTeste.Reprovado, Observacoes = "obs", Status = StatusSessao.Finalizada, Inicio = DateTime.Now, Fim = DateTime.Now,
      Evidencias = new() { new Evidencia() }
    };

    var nova = CenariosDaTarefa.NovoCenarioDe(origem);

    Assert.Equal(("DEMO-12", "c1", "AeC", "p1", "Proj"), (nova.Tarefa, nova.ClienteId, nova.Cliente, nova.ProjetoId, nova.Projeto));
    Assert.Equal(("T", "R", "HML", "QA"), (nova.Titulo, nova.Requisito, nova.Ambiente, nova.Testador));
    Assert.Equal(("DEMO-12", "https://j/browse/DEMO-12"), (nova.JiraChave, nova.JiraUrlIssue));
    Assert.Equal(new[] { "Passo 1", "Resultado" }, nova.Etapas);
    Assert.NotSame(origem.Etapas, nova.Etapas);
    Assert.Equal("", nova.Id);
    Assert.Equal("", nova.Cenario);
    Assert.Equal("", nova.CasoTesteChave);
    Assert.Empty(nova.Passos);
    Assert.Empty(nova.Evidencias);
    Assert.Equal(ResultadoTeste.Pendente, nova.Resultado);
    Assert.Equal("", nova.Observacoes);
    Assert.Null(nova.Fim);
    Assert.Equal(default, nova.Inicio);
  }

  private static int Contagem(string texto, string trecho)
  {
    var n = 0;
    for (var i = texto.IndexOf(trecho, StringComparison.Ordinal); i >= 0; i = texto.IndexOf(trecho, i + trecho.Length, StringComparison.Ordinal)) n++;
    return n;
  }
}
