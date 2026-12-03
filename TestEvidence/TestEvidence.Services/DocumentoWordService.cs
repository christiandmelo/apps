using System.Text.RegularExpressions;
using DocumentFormat.OpenXml;
using AppsCm.Compartilhado;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using A = DocumentFormat.OpenXml.Drawing;
using DW = DocumentFormat.OpenXml.Drawing.Wordprocessing;
using PIC = DocumentFormat.OpenXml.Drawing.Pictures;
using TestEvidence.Models;
using Color = DocumentFormat.OpenXml.Wordprocessing.Color;

namespace TestEvidence.Services;

/// <summary>Uma sessão e a pasta onde estão os prints dela, para o documento consolidado.</summary>
public sealed record CenarioDocumento(SessaoEvidencia Sessao, string PastaSessao);

public sealed class DocumentoWordService
{
  private const long EmuPorCm = 360000;
  private const long EmuPorPixel = 9525;
  private const long LarguraMaximaEmu = 17 * EmuPorCm;
  private const long AlturaMaximaEmu = 22 * EmuPorCm;

  private uint _proximoIdImagem = 1;

  public void Gerar(SessaoEvidencia sessao, string pastaSessao, string caminhoDocx) =>
    CriarDocumento(caminhoDocx, comHeading2: false, (main, body) => LayoutPadraoDocumento(main, body, sessao, pastaSessao));

  /// <summary>Um único documento com vários cenários (sessões da mesma tarefa), na ordem recebida.</summary>
  public void GerarConsolidado(IReadOnlyList<CenarioDocumento> cenarios, string caminhoDocx)
  {
    if (cenarios.Count == 0) throw new ArgumentException("Informe ao menos um cenário.", nameof(cenarios));
    CriarDocumento(caminhoDocx, comHeading2: true, (main, body) => LayoutConsolidado(main, body, cenarios));
  }

  private void CriarDocumento(string caminhoDocx, bool comHeading2, Action<MainDocumentPart, Body> layout)
  {
    _proximoIdImagem = 1;
    try
    {
      using var doc = WordprocessingDocument.Create(caminhoDocx, WordprocessingDocumentType.Document);
      var main = doc.AddMainDocumentPart();
      main.Document = new Document();
      var body = main.Document.AppendChild(new Body());

      CriarEstilos(main, comHeading2);
      var settings = main.AddNewPart<DocumentSettingsPart>();
      // sem updateFields: com ele o Word pergunta "Deseja atualizar os campos deste documento?" ao abrir
      settings.Settings = new Settings();
      settings.Settings.Save();
      layout(main, body);
      body.AppendChild(CriarSecao(main));
      main.Document.Save();
    }
    catch (IOException ex)
    {
      throw new IOException("Não foi possível gravar o documento. Feche o documento no Word e tente de novo.", ex);
    }
  }

  // ---------- layout padrão (a fase de template customizado troca só esta parte) ----------

  private void LayoutPadraoDocumento(MainDocumentPart main, Body body, SessaoEvidencia sessao, string pastaSessao)
  {
    body.AppendChild(Paragrafo("EVIDÊNCIA DE TESTE", "Title"));
    body.AppendChild(CriarTabelaCabecalho(main, sessao));

    var etapasComEvidencia = EtapasEmOrdem(sessao)
      .Where(et => sessao.Evidencias.Any(e => e.Etapa == et))
      .ToList();
    var temObservacoes = !string.IsNullOrWhiteSpace(sessao.Observacoes);
    var temDefeitos = sessao.Defeitos.Any(d => d.Chave.Length > 0);
    var titulos = etapasComEvidencia.Select((et, i) => $"{i + 1}. {et}").ToList();
    if (temObservacoes) titulos.Add("Observações");
    if (temDefeitos) titulos.Add("Defeitos registrados");
    if (titulos.Count > 0) AdicionarIndice(body, titulos);
    if (sessao.Passos.Count > 0) AdicionarTabelaPassos(body, sessao.Passos);

    AdicionarEvidenciasPorEtapa(main, body, sessao, pastaSessao,
      (indice, etapa) => ParagrafoComMarcador($"{indice}. {etapa}", "Heading1", NomeMarcador(indice - 1)));

    if (!string.IsNullOrWhiteSpace(sessao.Observacoes))
    {
      body.AppendChild(ParagrafoComMarcador("Observações", "Heading1", NomeMarcador(etapasComEvidencia.Count)));
      AdicionarLinhas(body, sessao.Observacoes);
    }

    if (temDefeitos)
    {
      body.AppendChild(ParagrafoComMarcador("Defeitos registrados", "Heading1", NomeMarcador(etapasComEvidencia.Count + (temObservacoes ? 1 : 0))));
      AdicionarDefeitos(main, body, sessao.Defeitos);
    }
  }

  /// <summary>Uma linha por defeito, com a chave como hyperlink para o Jira.</summary>
  private static void AdicionarDefeitos(MainDocumentPart main, Body body, IEnumerable<DefeitoRegistrado> defeitos)
  {
    foreach (var d in defeitos.Where(d => d.Chave.Length > 0))
    {
      if (Uri.TryCreate(d.Url, UriKind.Absolute, out var destino) && (destino.Scheme == Uri.UriSchemeHttp || destino.Scheme == Uri.UriSchemeHttps))
        body.AppendChild(ParagrafoComLink(main, d.Chave, destino));
      else
        body.AppendChild(Paragrafo(d.Chave, null));
    }
  }

  /// <summary>Evidências agrupadas por etapa: título da etapa (montado por quem chama), resumo do passo e os prints.</summary>
  private void AdicionarEvidenciasPorEtapa(MainDocumentPart main, Body body, SessaoEvidencia sessao, string pastaSessao,
    Func<int, string, Paragraph> tituloEtapa)
  {
    var numero = 0;
    var indiceEtapa = 0;
    foreach (var etapa in EtapasEmOrdem(sessao))
    {
      var itens = sessao.Evidencias.Where(e => e.Etapa == etapa).OrderBy(e => e.Ordem).ToList();
      if (itens.Count == 0) continue;
      indiceEtapa++;
      body.AppendChild(tituloEtapa(indiceEtapa, etapa));
      if (PassoDaEtapa(sessao, etapa) is { } passo) AdicionarResumoDoPasso(body, passo);

      foreach (var ev in itens)
      {
        numero++;
        body.AppendChild(Paragrafo($"Evidência {numero} — {ev.CapturadoEm:HH:mm:ss}", null, negrito: true, tamanhoMeiosPonto: 20, keepNext: true));
        if (!string.IsNullOrWhiteSpace(ev.Legenda))
        {
          foreach (var linha in ev.Legenda.Replace("\r", "").Split('\n'))
            body.AppendChild(Paragrafo(linha, null, keepNext: true));
        }

        var arquivo = Path.Combine(pastaSessao, ev.ArquivoImagem);
        if (File.Exists(arquivo))
          body.AppendChild(CriarParagrafoImagem(main, arquivo));
        else
          body.AppendChild(Paragrafo("[imagem não encontrada]", null, cor: "C00000"));
      }
    }
  }

  private static void AdicionarLinhas(Body body, string texto)
  {
    foreach (var linha in texto.Replace("\r", "").Split('\n'))
      body.AppendChild(Paragrafo(linha, null));
  }

  private static IEnumerable<string> EtapasEmOrdem(SessaoEvidencia sessao)
  {
    foreach (var e in sessao.Etapas) yield return e;
    // etapas removidas da lista mas ainda com evidências
    foreach (var e in sessao.Evidencias.Select(x => x.Etapa).Distinct().Except(sessao.Etapas))
      yield return e;
  }

  /// <summary>Passo do caso de teste que corresponde à etapa "Passo N" (Passos[N-1]); null para as demais etapas.</summary>
  private static PassoCasoTeste? PassoDaEtapa(SessaoEvidencia sessao, string etapa)
  {
    var m = Regex.Match(etapa ?? "", @"^Passo (\d+)$");
    if (!m.Success || !int.TryParse(m.Groups[1].Value, out var n)) return null;
    return n >= 1 && n <= sessao.Passos.Count ? sessao.Passos[n - 1] : null;
  }

  // descrição e resultado esperado do passo, logo abaixo do título da etapa e antes dos prints
  private static void AdicionarResumoDoPasso(Body body, PassoCasoTeste passo)
  {
    foreach (var linha in QuebrarLinhas(passo.Descricao))
      body.AppendChild(Paragrafo(linha, null, keepNext: true, espacoApos: 40));
    if (!string.IsNullOrWhiteSpace(passo.ResultadoEsperado))
    {
      var linhas = QuebrarLinhas(passo.ResultadoEsperado).ToList();
      body.AppendChild(Paragrafo("Resultado esperado: " + linhas[0], null, cor: "595959", keepNext: true, espacoApos: 40));
      foreach (var linha in linhas.Skip(1))
        body.AppendChild(Paragrafo(linha, null, cor: "595959", keepNext: true, espacoApos: 40));
    }
  }

  private static IEnumerable<string> QuebrarLinhas(string? texto) =>
    string.IsNullOrWhiteSpace(texto) ? new[] { "-" } : texto.Replace("\r", "").Split('\n');

  private static void AdicionarTabelaPassos(Body body, IReadOnlyList<PassoCasoTeste> passos)
  {
    body.AppendChild(Paragrafo("Passos do caso de teste", null, negrito: true, tamanhoMeiosPonto: 28, keepNext: true, cor: "1F3864"));

    int[] larguras = { 600, 3400, 2400, 3200 };
    var tabela = CriarTabelaBase(larguras);
    tabela.AppendChild(LinhaTabela(new[] { "Nº", "Descrição", "Dados", "Resultado esperado" }, larguras, cabecalho: true));
    for (var i = 0; i < passos.Count; i++)
    {
      var p = passos[i];
      tabela.AppendChild(LinhaTabela(new[] { (i + 1).ToString(), p.Descricao, p.DadosTeste, p.ResultadoEsperado }, larguras, cabecalho: false));
    }
    body.AppendChild(tabela);
    body.AppendChild(Paragrafo("", null, espacoApos: 120));
  }

  /// <summary>Tabela de largura total com bordas cinza finas; as larguras (em twips) definem o grid.</summary>
  private static Table CriarTabelaBase(int[] larguras)
  {
    var borda = new EnumValue<BorderValues>(BorderValues.Single);
    return new Table(
      new TableProperties(
        new TableWidth { Width = "5000", Type = TableWidthUnitValues.Pct },
        new TableBorders(
          new TopBorder { Val = borda, Size = 4, Color = "BFBFBF" },
          new LeftBorder { Val = borda, Size = 4, Color = "BFBFBF" },
          new BottomBorder { Val = borda, Size = 4, Color = "BFBFBF" },
          new RightBorder { Val = borda, Size = 4, Color = "BFBFBF" },
          new InsideHorizontalBorder { Val = borda, Size = 4, Color = "BFBFBF" },
          new InsideVerticalBorder { Val = borda, Size = 4, Color = "BFBFBF" }),
        new TableCellMarginDefault(
          new TopMargin { Width = "40", Type = TableWidthUnitValues.Dxa },
          new BottomMargin { Width = "40", Type = TableWidthUnitValues.Dxa })),
      new TableGrid(larguras.Select(l => new GridColumn { Width = l.ToString() })));
  }

  /// <summary>Linha de tabela com uma célula por texto; o cabeçalho é cinza, em negrito e repete a cada página.
  /// colunaResultado/corResultado destacam uma coluna (negrito colorido).</summary>
  private static TableRow LinhaTabela(string[] textos, int[] larguras, bool cabecalho, int colunaResultado = -1, string? corResultado = null)
  {
    var linha = new TableRow();
    if (cabecalho) linha.AppendChild(new TableRowProperties(new TableHeader()));
    for (var i = 0; i < textos.Length; i++)
    {
      var props = new TableCellProperties(new TableCellWidth { Width = larguras[i].ToString(), Type = TableWidthUnitValues.Dxa });
      if (cabecalho) props.AppendChild(new Shading { Val = ShadingPatternValues.Clear, Fill = "F2F2F2", Color = "auto" });
      var celula = new TableCell(props);
      var destaque = i == colunaResultado && !cabecalho;
      foreach (var l in QuebrarLinhas(textos[i]))
        celula.AppendChild(Paragrafo(l, null, negrito: cabecalho || destaque, cor: destaque ? corResultado : null, espacoApos: 0));
      linha.AppendChild(celula);
    }
    return linha;
  }

  private static (string texto, string cor) TextoECorDoResultado(ResultadoTeste resultado) => resultado switch
  {
    ResultadoTeste.Aprovado => ("APROVADO", "2E7D32"),
    ResultadoTeste.Reprovado => ("REPROVADO", "C62828"),
    ResultadoTeste.ComRessalvas => ("COM RESSALVAS", "EF6C00"),
    _ => ("PENDENTE", "757575")
  };

  private static string FormatarPeriodo(DateTime inicio, DateTime fim) => inicio.Date == fim.Date
    ? $"{inicio:dd/MM/yyyy HH:mm} – {fim:HH:mm}"
    : $"{inicio:dd/MM/yyyy HH:mm} – {fim:dd/MM/yyyy HH:mm}";

  /// <summary>Linha do quadro de cabeçalho. Url: só http(s) válido vira hyperlink; CorResultado: valor em negrito nessa cor.</summary>
  private sealed record LinhaCabecalho(string Rotulo, string Valor, string? Url = null, string? CorResultado = null);

  private static Table CriarTabelaCabecalho(MainDocumentPart main, SessaoEvidencia sessao)
  {
    var fim = sessao.Fim ?? DateTime.Now;
    var (textoResultado, corResultado) = TextoECorDoResultado(sessao.Resultado);

    var linhas = new List<LinhaCabecalho>
    {
      new("Tarefa", sessao.Tarefa, string.IsNullOrWhiteSpace(sessao.JiraUrlIssue) ? null : sessao.JiraUrlIssue.Trim())
    };
    if (!string.IsNullOrWhiteSpace(sessao.CasoTesteChave)) linhas.Add(new("Caso de teste", sessao.CasoTesteChave));
    var (cliente, projeto) = VinculoCatalogo.Nomes(sessao, CatalogoClientes.Carregar());
    if (cliente.Length > 0) linhas.Add(new("Cliente", cliente));
    if (projeto.Length > 0) linhas.Add(new("Projeto", projeto));
    linhas.Add(new("Título", sessao.Titulo));
    linhas.Add(new("Requisito", sessao.Requisito));
    linhas.Add(new("Cenário", sessao.Cenario));
    if (!string.IsNullOrWhiteSpace(sessao.Ambiente)) linhas.Add(new("Ambiente", sessao.Ambiente));   // sessões novas não têm ambiente
    linhas.Add(new("Testador", sessao.Testador));
    linhas.Add(new("Data/Hora", FormatarPeriodo(sessao.Inicio, fim)));
    linhas.Add(new("Resultado", textoResultado, CorResultado: corResultado));
    return CriarTabelaRotuloValor(main, linhas);
  }

  private static Table CriarTabelaRotuloValor(MainDocumentPart main, IEnumerable<LinhaCabecalho> linhas)
  {
    var tabela = CriarTabelaBase(new[] { 1900, 7700 });
    foreach (var l in linhas)
    {
      var resultado = l.CorResultado != null;
      var celulaValor = new TableCell(new TableCellProperties(new TableCellWidth { Width = "7700", Type = TableWidthUnitValues.Dxa }));
      var partes = (string.IsNullOrEmpty(l.Valor) ? "-" : l.Valor).Replace("\r", "").Split('\n');
      foreach (var parte in partes)
      {
        // só links http(s) válidos viram hyperlink; o resto fica como texto
        if (l.Url != null && Uri.TryCreate(l.Url, UriKind.Absolute, out var destino) && destino.Scheme is "http" or "https")
          celulaValor.AppendChild(ParagrafoComLink(main, parte, destino));
        else
          celulaValor.AppendChild(Paragrafo(parte, null, negrito: resultado, cor: l.CorResultado, espacoApos: 0));
      }

      var celulaRotulo = new TableCell(
        new TableCellProperties(
          new TableCellWidth { Width = "1900", Type = TableWidthUnitValues.Dxa },
          new Shading { Val = ShadingPatternValues.Clear, Fill = "F2F2F2", Color = "auto" }),
        Paragrafo(l.Rotulo, null, negrito: true, espacoApos: 0));

      tabela.AppendChild(new TableRow(celulaRotulo, celulaValor));
    }
    return tabela;
  }

  // ---------- documento consolidado (vários cenários da mesma tarefa) ----------

  private const int LimiteTituloCenario = 100;

  private static string TituloCenario(int numero, SessaoEvidencia s)
  {
    var linha = CenariosDaTarefa.PrimeiraLinha(s.Cenario);
    if (linha.Length > LimiteTituloCenario) linha = linha[..(LimiteTituloCenario - 1)].TrimEnd() + "…";
    return linha.Length == 0 ? $"Cenário {numero}" : $"Cenário {numero} — {linha}";
  }

  private void LayoutConsolidado(MainDocumentPart main, Body body, IReadOnlyList<CenarioDocumento> cenarios)
  {
    var sessoes = cenarios.Select(c => c.Sessao).ToList();
    body.AppendChild(Paragrafo("EVIDÊNCIA DE TESTE", "Title"));
    body.AppendChild(CriarTabelaCabecalhoConsolidado(main, sessoes));
    body.AppendChild(Paragrafo("", null, espacoApos: 120));

    body.AppendChild(Paragrafo("Resumo dos cenários", null, negrito: true, tamanhoMeiosPonto: 28, keepNext: true, cor: "1F3864"));
    body.AppendChild(CriarTabelaResumo(sessoes));
    body.AppendChild(Paragrafo("", null, espacoApos: 120));

    AdicionarIndice(body, sessoes.Select((s, i) => TituloCenario(i + 1, s)).ToList());

    for (var i = 0; i < cenarios.Count; i++)
    {
      var (sessao, pasta) = (cenarios[i].Sessao, cenarios[i].PastaSessao);
      var titulo = ParagrafoComMarcador(TituloCenario(i + 1, sessao), "Heading1", NomeMarcador(i));
      titulo.GetFirstChild<ParagraphProperties>()!.AppendChild(new PageBreakBefore());
      body.AppendChild(titulo);

      if (!string.IsNullOrWhiteSpace(sessao.CasoTesteChave))
        body.AppendChild(Paragrafo($"Caso de teste: {sessao.CasoTesteChave}", null, cor: "595959"));
      if (!string.IsNullOrWhiteSpace(sessao.Cenario)) AdicionarLinhas(body, sessao.Cenario);
      if (sessao.Passos.Count > 0) AdicionarTabelaPassos(body, sessao.Passos);

      AdicionarEvidenciasPorEtapa(main, body, sessao, pasta,
        (indice, etapa) => Paragrafo($"{indice}. {etapa}", "Heading2"));

      var (textoResultado, corResultado) = TextoECorDoResultado(sessao.Resultado);
      body.AppendChild(Paragrafo("Resultado do cenário", "Heading2"));
      body.AppendChild(Paragrafo(textoResultado, null, negrito: true, cor: corResultado));
      if (!string.IsNullOrWhiteSpace(sessao.Observacoes))
      {
        body.AppendChild(Paragrafo("Observações", "Heading2"));
        AdicionarLinhas(body, sessao.Observacoes);
      }
    }

    var defeitos = sessoes.SelectMany(s => s.Defeitos).Where(d => d.Chave.Length > 0).GroupBy(d => d.Chave).Select(g => g.First()).ToList();
    if (defeitos.Count > 0)
    {
      body.AppendChild(Paragrafo("Defeitos registrados", "Heading1"));
      AdicionarDefeitos(main, body, defeitos);
    }
  }

  private static Table CriarTabelaCabecalhoConsolidado(MainDocumentPart main, IReadOnlyList<SessaoEvidencia> sessoes)
  {
    string Primeiro(Func<SessaoEvidencia, string> campo) => sessoes.Select(campo).FirstOrDefault(v => !string.IsNullOrWhiteSpace(v)) ?? "";
    // ambiente e testador podem variar entre cenários: lista os valores distintos
    string Distintos(Func<SessaoEvidencia, string> campo) =>
      string.Join(", ", sessoes.Select(s => campo(s).Trim()).Where(v => v.Length > 0).Distinct(StringComparer.CurrentCultureIgnoreCase));

    var inicio = sessoes.Min(s => s.Inicio);
    var fim = sessoes.Max(s => s.Fim ?? DateTime.Now);
    var geral = CenariosDaTarefa.ResultadoGeral(sessoes.Select(s => s.Resultado));
    var (textoResultado, corResultado) = TextoECorDoResultado(geral);

    var catalogo = CatalogoClientes.Carregar();
    var nomes = sessoes.Select(s => VinculoCatalogo.Nomes(s, catalogo)).ToList();
    var cliente = nomes.Select(n => n.cliente).FirstOrDefault(v => v.Length > 0) ?? "";
    var projeto = nomes.Select(n => n.projeto).FirstOrDefault(v => v.Length > 0) ?? "";
    var url = Primeiro(s => s.JiraUrlIssue).Trim();

    var linhas = new List<LinhaCabecalho> { new("Tarefa", Primeiro(s => s.Tarefa), url.Length == 0 ? null : url) };
    if (cliente.Length > 0) linhas.Add(new("Cliente", cliente));
    if (projeto.Length > 0) linhas.Add(new("Projeto", projeto));
    linhas.Add(new("Título", Primeiro(s => s.Titulo)));
    linhas.Add(new("Requisito", Primeiro(s => s.Requisito)));
    if (Distintos(s => s.Ambiente) is { Length: > 0 } ambientes) linhas.Add(new("Ambiente", ambientes));
    linhas.Add(new("Testador", Distintos(s => s.Testador)));
    linhas.Add(new("Data/Hora", FormatarPeriodo(inicio, fim)));
    linhas.Add(new("Resultado geral", textoResultado, CorResultado: corResultado));
    return CriarTabelaRotuloValor(main, linhas);
  }

  private static Table CriarTabelaResumo(IReadOnlyList<SessaoEvidencia> sessoes)
  {
    int[] larguras = { 600, 4200, 1800, 1700, 1300 };
    var tabela = CriarTabelaBase(larguras);
    tabela.AppendChild(LinhaTabela(new[] { "Nº", "Cenário", "Caso de teste", "Resultado", "Prints" }, larguras, cabecalho: true));
    for (var i = 0; i < sessoes.Count; i++)
    {
      var s = sessoes[i];
      var (textoResultado, corResultado) = TextoECorDoResultado(s.Resultado);
      var cenario = CenariosDaTarefa.PrimeiraLinha(s.Cenario);
      tabela.AppendChild(LinhaTabela(
        new[] { (i + 1).ToString(), cenario.Length == 0 ? $"Cenário {i + 1}" : cenario, s.CasoTesteChave, textoResultado, s.Evidencias.Count.ToString() },
        larguras, cabecalho: false, colunaResultado: 3, corResultado: corResultado));
    }
    return tabela;
  }

  private static Paragraph ParagrafoComLink(MainDocumentPart main, string texto, Uri destino)
  {
    var relacao = main.AddHyperlinkRelationship(destino, true);
    var run = new Run(
      new RunProperties(new Color { Val = "0563C1" }, new Underline { Val = UnderlineValues.Single }),
      new Text(texto) { Space = SpaceProcessingModeValues.Preserve });
    return new Paragraph(
      new ParagraphProperties(new SpacingBetweenLines { After = "0" }),
      new Hyperlink(run) { Id = relacao.Id, History = true });
  }

  private Paragraph CriarParagrafoImagem(MainDocumentPart main, string arquivo)
  {
    int larguraPx, alturaPx;
    using (var img = System.Drawing.Image.FromFile(arquivo))
    {
      larguraPx = img.Width;
      alturaPx = img.Height;
    }

    double largura = larguraPx * EmuPorPixel;
    double altura = alturaPx * EmuPorPixel;
    if (largura > LarguraMaximaEmu)
    {
      altura *= LarguraMaximaEmu / largura;
      largura = LarguraMaximaEmu;
    }
    if (altura > AlturaMaximaEmu)
    {
      largura *= AlturaMaximaEmu / altura;
      altura = AlturaMaximaEmu;
    }
    long cx = Math.Max(1, (long)largura), cy = Math.Max(1, (long)altura);

    var imagePart = main.AddImagePart(ImagePartType.Png);
    using (var fs = File.OpenRead(arquivo))
      imagePart.FeedData(fs);
    var relId = main.GetIdOfPart(imagePart);
    var id = _proximoIdImagem++;
    var nome = Path.GetFileName(arquivo);

    var drawing = new Drawing(
      new DW.Inline(
        new DW.Extent { Cx = cx, Cy = cy },
        new DW.EffectExtent { LeftEdge = 0, TopEdge = 0, RightEdge = 0, BottomEdge = 0 },
        new DW.DocProperties { Id = id, Name = $"Evidencia {id}", Description = nome },
        new DW.NonVisualGraphicFrameDrawingProperties(new A.GraphicFrameLocks { NoChangeAspect = true }),
        new A.Graphic(
          new A.GraphicData(
            new PIC.Picture(
              new PIC.NonVisualPictureProperties(
                new PIC.NonVisualDrawingProperties { Id = 0U, Name = nome },
                new PIC.NonVisualPictureDrawingProperties()),
              new PIC.BlipFill(
                new A.Blip { Embed = relId },
                new A.Stretch(new A.FillRectangle())),
              new PIC.ShapeProperties(
                new A.Transform2D(new A.Offset { X = 0L, Y = 0L }, new A.Extents { Cx = cx, Cy = cy }),
                new A.PresetGeometry(new A.AdjustValueList()) { Preset = A.ShapeTypeValues.Rectangle },
                new A.Outline(new A.SolidFill(new A.RgbColorModelHex { Val = "BFBFBF" })) { Width = 9525 })))
          { Uri = "http://schemas.openxmlformats.org/drawingml/2006/picture" }))
      { DistanceFromTop = 0U, DistanceFromBottom = 0U, DistanceFromLeft = 0U, DistanceFromRight = 0U });

    return new Paragraph(
      new ParagraphProperties(new SpacingBetweenLines { After = "240" }),
      new Run(drawing));
  }

  // ---------- partes comuns ----------

  private static string NomeMarcador(int indice) => $"_Toc{100000 + indice}";

  private static Paragraph ParagrafoComMarcador(string texto, string estilo, string marcador)
  {
    var p = Paragrafo(texto, estilo);
    var id = marcador.GetHashCode() & 0x7FFFFFFF;
    p.InsertAfter(new BookmarkStart { Id = id.ToString(), Name = marcador }, p.GetFirstChild<ParagraphProperties>());
    p.AppendChild(new BookmarkEnd { Id = id.ToString() });
    return p;
  }

  // Campo TOC real do Word, sem números de página (\n): as entradas já vêm preenchidas e clicáveis,
  // então o documento não precisa pedir ao Word para atualizar campos ao abrir.
  private static void AdicionarIndice(Body body, List<string> titulos)
  {
    const string corIndice = "1F3864";
    body.AppendChild(Paragrafo("Índice", null, negrito: true, tamanhoMeiosPonto: 28, keepNext: true, cor: corIndice));

    Run Fld(FieldCharValues tipo) => new(new FieldChar { FieldCharType = tipo });

    for (var i = 0; i < titulos.Count; i++)
    {
      var marcador = NomeMarcador(i);
      var pPr = new ParagraphProperties(new SpacingBetweenLines { After = "60" });
      var p = new Paragraph(pPr);

      if (i == 0)
      {
        p.AppendChild(Fld(FieldCharValues.Begin));
        p.AppendChild(new Run(new FieldCode(" TOC \\o \"1-1\" \\h \\z \\u \\n ") { Space = SpaceProcessingModeValues.Preserve }));
        p.AppendChild(Fld(FieldCharValues.Separate));
      }

      p.AppendChild(new Hyperlink(
        new Run(new Text(titulos[i]) { Space = SpaceProcessingModeValues.Preserve }))
      { Anchor = marcador, History = true });

      if (i == titulos.Count - 1) p.AppendChild(Fld(FieldCharValues.End));
      body.AppendChild(p);
    }
  }

  private static Paragraph Paragrafo(string texto, string? estilo, bool negrito = false, int? tamanhoMeiosPonto = null,
    bool keepNext = false, string? cor = null, int espacoApos = 120)
  {
    var pPr = new ParagraphProperties();
    if (estilo != null) pPr.AppendChild(new ParagraphStyleId { Val = estilo });
    if (keepNext) pPr.AppendChild(new KeepNext());
    if (estilo == null) pPr.AppendChild(new SpacingBetweenLines { After = espacoApos.ToString() });

    var rPr = new RunProperties();
    if (negrito) rPr.AppendChild(new Bold());
    if (cor != null) rPr.AppendChild(new Color { Val = cor });
    if (tamanhoMeiosPonto != null) rPr.AppendChild(new FontSize { Val = tamanhoMeiosPonto.Value.ToString() });

    var run = new Run();
    if (rPr.HasChildren) run.AppendChild(rPr);
    run.AppendChild(new Text(texto) { Space = SpaceProcessingModeValues.Preserve });
    return new Paragraph(pPr, run);
  }

  private static void CriarEstilos(MainDocumentPart main, bool comHeading2)
  {
    var part = main.AddNewPart<StyleDefinitionsPart>();
    part.Styles = new Styles(
      new DocDefaults(
        new RunPropertiesDefault(new RunPropertiesBaseStyle(
          new RunFonts { Ascii = "Calibri", HighAnsi = "Calibri", ComplexScript = "Calibri" },
          new FontSize { Val = "22" },
          new Languages { Val = "pt-BR" }))),
      new Style(
        new StyleName { Val = "Normal" },
        new PrimaryStyle())
      { Type = StyleValues.Paragraph, StyleId = "Normal", Default = true },
      new Style(
        new StyleName { Val = "Title" },
        new BasedOn { Val = "Normal" },
        new NextParagraphStyle { Val = "Normal" },
        new PrimaryStyle(),
        new StyleParagraphProperties(new SpacingBetweenLines { After = "240" }),
        new StyleRunProperties(new Bold(), new FontSize { Val = "32" }))
      { Type = StyleValues.Paragraph, StyleId = "Title" },
      new Style(
        new StyleName { Val = "heading 1" },
        new BasedOn { Val = "Normal" },
        new NextParagraphStyle { Val = "Normal" },
        new PrimaryStyle(),
        new StyleParagraphProperties(
          new KeepNext(),
          new SpacingBetweenLines { Before = "360", After = "120" },
          new OutlineLevel { Val = 0 }),
        new StyleRunProperties(new Bold(), new Color { Val = "1F3864" }, new FontSize { Val = "28" }))
      { Type = StyleValues.Paragraph, StyleId = "Heading1" });
    // subtítulos do documento consolidado (etapas dentro de cada cenário); fora do índice, que lista só o nível 1
    if (comHeading2)
      part.Styles.AppendChild(new Style(
        new StyleName { Val = "heading 2" },
        new BasedOn { Val = "Normal" },
        new NextParagraphStyle { Val = "Normal" },
        new PrimaryStyle(),
        new StyleParagraphProperties(
          new KeepNext(),
          new SpacingBetweenLines { Before = "240", After = "80" },
          new OutlineLevel { Val = 1 }),
        new StyleRunProperties(new Bold(), new Color { Val = "1F3864" }, new FontSize { Val = "24" }))
      { Type = StyleValues.Paragraph, StyleId = "Heading2" });
  }

  private static SectionProperties CriarSecao(MainDocumentPart main)
  {
    var footerPart = main.AddNewPart<FooterPart>();
    footerPart.Footer = new Footer(
      new Paragraph(
        new ParagraphProperties(new Justification { Val = JustificationValues.Center }),
        new Run(new RunProperties(new Color { Val = "757575" }, new FontSize { Val = "18" }),
          new Text("Página ") { Space = SpaceProcessingModeValues.Preserve }),
        new Run(new RunProperties(new Color { Val = "757575" }, new FontSize { Val = "18" }),
          new FieldChar { FieldCharType = FieldCharValues.Begin }),
        new Run(new RunProperties(new Color { Val = "757575" }, new FontSize { Val = "18" }),
          new FieldCode(" PAGE ") { Space = SpaceProcessingModeValues.Preserve }),
        new Run(new RunProperties(new Color { Val = "757575" }, new FontSize { Val = "18" }),
          new FieldChar { FieldCharType = FieldCharValues.Separate }),
        new Run(new RunProperties(new Color { Val = "757575" }, new FontSize { Val = "18" }), new Text("1")),
        new Run(new RunProperties(new Color { Val = "757575" }, new FontSize { Val = "18" }),
          new FieldChar { FieldCharType = FieldCharValues.End })));
    footerPart.Footer.Save();

    // A4 retrato, margens de 2 cm (1134 twips)
    return new SectionProperties(
      new FooterReference { Type = HeaderFooterValues.Default, Id = main.GetIdOfPart(footerPart) },
      new PageSize { Width = 11906U, Height = 16838U },
      new PageMargin { Top = 1134, Right = 1134U, Bottom = 1134, Left = 1134U, Header = 708U, Footer = 567U, Gutter = 0U });
  }
}
