using TestEvidence.Models;
using TestEvidence.Services.Jira;
using Xunit;

namespace TestEvidence.Tests;

public class ModeloDefeitoTests
{
  private static SessaoEvidencia Sessao() => new()
  {
    Tarefa = "CESBHPLATSEGE-2571",
    Titulo = "Validar baixa de títulos",
    Cenario = "CESBHPLATSEGE-T45 - Baixa com juros\nPré-condição: título vencido",
    CasoTesteChave = "CESBHPLATSEGE-T45",
    JiraChave = "CESBHPLATSEGE-2571",
    Ambiente = "Homologação",
    Testador = "Maria",
    Inicio = new DateTime(2026, 11, 30, 9, 15, 0),
    Observacoes = "O juros não foi calculado.\nTela travou.",
    Etapas = new() { "Passo 1", "Passo 2", "Resultado" },
    Passos = new()
    {
      new() { Ordem = 1, Descricao = "Abrir a baixa", ResultadoEsperado = "Tela aberta" },
      new() { Ordem = 2, Descricao = "Confirmar a baixa", ResultadoEsperado = "Juros calculados sobre 10 dias" }
    },
    Evidencias = new()
    {
      new() { Id = "a", Ordem = 1, Etapa = "Passo 1", Legenda = "Tela aberta" },
      new() { Id = "b", Ordem = 2, Etapa = "Passo 2", Legenda = "Confirmando" },
      new() { Id = "c", Ordem = 3, Etapa = "Resultado", Legenda = "Erro na baixa" }
    }
  };

  [Fact]
  public void Resumo_UsaTituloECasoNumaLinha()
  {
    Assert.Equal("Defeito - Validar baixa de títulos - CESBHPLATSEGE-T45 - Baixa com juros", ModeloDefeito.Resumo(Sessao()));
  }

  [Fact]
  public void Resumo_SemCenarioOuTitulo()
  {
    var s = Sessao();
    s.Cenario = "";
    Assert.Equal("Defeito - Validar baixa de títulos", ModeloDefeito.Resumo(s));
    s.Titulo = "";
    Assert.Equal("Defeito - CESBHPLATSEGE-2571", ModeloDefeito.Resumo(s));
  }

  [Fact]
  public void Resumo_TemNoMaximo255Caracteres()
  {
    var s = Sessao();
    s.Titulo = new string('x', 400);

    var resumo = ModeloDefeito.Resumo(s);

    Assert.Equal(255, resumo.Length);
    Assert.EndsWith("...", resumo);
    Assert.StartsWith("Defeito - xxx", resumo);
  }

  [Fact]
  public void Resumo_NaoCortaUmParSubstituto()
  {
    var s = Sessao();
    s.Titulo = new string('x', 240) + string.Concat(Enumerable.Repeat("😀", 20));

    var resumo = ModeloDefeito.Resumo(s);

    Assert.True(resumo.Length <= 255);
    Assert.DoesNotContain(resumo, c => char.IsLowSurrogate(c) && resumo.IndexOf(c) == 0);
    for (var i = 0; i < resumo.Length; i++)
      if (char.IsHighSurrogate(resumo[i])) Assert.True(i + 1 < resumo.Length && char.IsLowSurrogate(resumo[i + 1]));
  }

  [Fact]
  public void NomesNoJira_UsamAOrdemComTresDigitos()
  {
    var s = Sessao();
    Assert.Equal("evidencia-001.png", ModeloDefeito.NomeNoJira(s.Evidencias[0]));
    s.Evidencias[2].Ordem = 12;
    Assert.Equal("evidencia-012.png", ModeloDefeito.NomeNoJira(s.Evidencias[2]));
    Assert.Equal("Evidencia_CESBHPLATSEGE-2571.docx", ModeloDefeito.NomeDocumento(s));
  }

  [Fact]
  public void Nomes_DesambiguamOrdensRepetidas()
  {
    var evs = new List<Evidencia> { new() { Id = "a", Ordem = 1 }, new() { Id = "b", Ordem = 1 } };
    var nomes = ModeloDefeito.Nomes(evs);
    Assert.Equal("evidencia-001.png", nomes["a"]);
    Assert.Equal("evidencia-001-2.png", nomes["b"]);
  }

  [Fact]
  public void Descricao_SemAmbiente_NaoMostraAColunaAmbiente()
  {
    var s = Sessao();
    s.Ambiente = "";
    var marcadas = s.Evidencias.Skip(1).ToList();
    var d = ModeloDefeito.Descricao(s, marcadas, ModeloDefeito.Nomes(marcadas));
    Assert.Contains("||Testador||Data||\n|Maria|30/11/2026 09:15|\n", d);
    Assert.DoesNotContain("||Ambiente||", d);
  }

  [Fact]
  public void Descricao_TemAsSecoesNaOrdem()
  {
    var s = Sessao();
    var marcadas = s.Evidencias.Skip(1).ToList();

    var d = ModeloDefeito.Descricao(s, marcadas, ModeloDefeito.Nomes(marcadas));

    var ordem = new[]
    {
      "h3. Caso de teste", "h3. Passos executados", "h3. Resultado esperado", "h3. Resultado obtido", "h3. Ambiente", "h3. Evidências"
    }.Select(t => d.IndexOf(t, StringComparison.Ordinal)).ToList();
    Assert.All(ordem, i => Assert.True(i >= 0));
    Assert.Equal(ordem.OrderBy(i => i).ToList(), ordem);

    // o cenário importado já começa com a chave do caso: não repete
    Assert.Contains("h3. Caso de teste\nCESBHPLATSEGE-T45 - Baixa com juros\n", d);

    s.Cenario = "Baixa com juros";
    Assert.Contains("h3. Caso de teste\nCESBHPLATSEGE-T45 - Baixa com juros\n", ModeloDefeito.Descricao(s, marcadas, ModeloDefeito.Nomes(marcadas)));
    s.CasoTesteChave = "";
    s.Cenario = "";
    Assert.Contains("h3. Caso de teste\nCESBHPLATSEGE-2571\n", ModeloDefeito.Descricao(s, marcadas, ModeloDefeito.Nomes(marcadas)));
    Assert.Contains("# Abrir a baixa\n# Confirmar a baixa\n", d);
    // o último passo entre as evidências marcadas é o Passo 2
    Assert.Contains("h3. Resultado esperado\nJuros calculados sobre 10 dias\n", d);
    Assert.Contains("h3. Resultado obtido\nO juros não foi calculado.\nTela travou.\n", d);
    Assert.Contains("||Ambiente||Testador||Data||\n|Homologação|Maria|30/11/2026 09:15|\n", d);
  }

  [Fact]
  public void Descricao_SemPassos_UsaAsLegendasEmOrdem()
  {
    var s = Sessao();
    s.Passos.Clear();

    var d = ModeloDefeito.Descricao(s, new List<Evidencia>(), new Dictionary<string, string>());

    Assert.Contains("h3. Passos executados\n# Tela aberta\n# Confirmando\n# Erro na baixa\n", d);
    Assert.Contains("h3. Resultado esperado\n\n", d);
  }

  [Fact]
  public void Descricao_ListaDosPassosRespeitaAOrdemDoCaso()
  {
    var s = Sessao();
    s.Passos = new()
    {
      new() { Ordem = 2, Descricao = "segundo" },
      new() { Ordem = 1, Descricao = "primeiro" },
      new() { Ordem = 3, Descricao = "terceiro" }
    };

    var d = ModeloDefeito.Descricao(s, new List<Evidencia>(), new Dictionary<string, string>());

    Assert.Contains("# primeiro\n# segundo\n# terceiro\n", d);
  }

  [Fact]
  public void SecaoEvidencias_ListaEtapaLegendaEImagemPeloNomeNoJira()
  {
    var s = Sessao();
    s.Evidencias[2].Legenda = "";
    var marcadas = new List<Evidencia> { s.Evidencias[1], s.Evidencias[2] };

    var secao = ModeloDefeito.SecaoEvidencias(marcadas, ModeloDefeito.Nomes(marcadas));

    Assert.Equal(
      "h3. Evidências\n*Passo 2* - Confirmando\n!evidencia-002.png|thumbnail!\n*Resultado*\n!evidencia-003.png|thumbnail!\n",
      secao);
  }

  [Fact]
  public void Escapar_ProtegeCaracteresDoWiki()
  {
    Assert.Equal(@"\{code\} \[link\] a\|b ola\!", ModeloDefeito.Escapar("{code} [link] a|b ola!"));
    Assert.Equal(@"\* item", ModeloDefeito.Escapar("* item"));
    Assert.Equal(@"\# item", ModeloDefeito.Escapar("# item"));
    Assert.Equal(@"\- item", ModeloDefeito.Escapar("- item"));
    Assert.Equal("a * b", ModeloDefeito.Escapar("a * b"));
    Assert.Equal("linha\n\\* outra", ModeloDefeito.Escapar("linha\n* outra"));
    Assert.Equal("", ModeloDefeito.Escapar(null));
  }

  [Fact]
  public void Descricao_EscapaLegendasEAmbiente()
  {
    var s = Sessao();
    s.Ambiente = "HML | 2";
    s.Evidencias[2].Legenda = "Erro {500} em [tela] !";
    s.Evidencias[2].Etapa = "Etapa *especial*";
    var marcadas = new List<Evidencia> { s.Evidencias[2] };

    var d = ModeloDefeito.Descricao(s, marcadas, ModeloDefeito.Nomes(marcadas));

    Assert.Contains(@"|HML \| 2|Maria|", d);
    Assert.Contains(@"*Etapa \*especial\** - Erro \{500\} em \[tela\] \!", d);
  }

  [Fact]
  public void SubstituirSecaoEvidencias_PreservaOQueAQAEditouNoResto()
  {
    var s = Sessao();
    var tudo = s.Evidencias.ToList();
    var d = ModeloDefeito.Descricao(s, tudo, ModeloDefeito.Nomes(tudo)).Replace("Tela travou.", "Tela travou por 30 s (editado).");

    var uma = new List<Evidencia> { s.Evidencias[2] };
    var novo = ModeloDefeito.SubstituirSecaoEvidencias(d, ModeloDefeito.SecaoEvidencias(uma, ModeloDefeito.Nomes(uma)));

    Assert.Contains("Tela travou por 30 s (editado).", novo);
    Assert.Contains("h3. Ambiente", novo);
    Assert.EndsWith("h3. Evidências\n*Resultado* - Erro na baixa\n!evidencia-003.png|thumbnail!\n", novo);
    Assert.DoesNotContain("evidencia-001", novo);
    Assert.Equal(1, novo.Split("h3. Evidências").Length - 1);
  }

  [Fact]
  public void SubstituirSecaoEvidencias_SemASecao_Acrescenta()
  {
    var novo = ModeloDefeito.SubstituirSecaoEvidencias("texto livre", "h3. Evidências\n!x.png!\n");
    Assert.Equal("texto livre\n\nh3. Evidências\n!x.png!\n", novo);
  }

  [Fact]
  public void PreMarcadas_SaoAsDoResultadoEAsDoUltimoPasso()
  {
    var s = Sessao();
    s.Evidencias.Add(new() { Id = "d", Ordem = 4, Etapa = "Passo 2", Legenda = "outra do passo 2" });
    s.Evidencias.Add(new() { Id = "e", Ordem = 5, Etapa = "Antes", Legenda = "contexto" });

    var ids = ModeloDefeito.PreMarcadas(s).Select(e => e.Id).ToArray();

    Assert.Equal(new[] { "b", "c", "d" }, ids);
  }
}
