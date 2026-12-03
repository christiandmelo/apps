using System.Text;
using System.Text.RegularExpressions;
using TestEvidence.Models;

namespace TestEvidence.Services.Jira;

/// <summary>Texto do defeito (resumo e descrição em wiki markup) e nomes dos anexos. Funções puras: sem rede nem disco.</summary>
public static class ModeloDefeito
{
  public const int LimiteResumo = 255;
  public const string TituloSecaoEvidencias = "h3. Evidências";

  private static readonly Regex Espacos = new(@"\s+", RegexOptions.Compiled);
  private static readonly Regex EtapaPasso = new(@"^Passo (\d+)$", RegexOptions.Compiled);

  /// <summary>"Defeito - {Título} - {nome do caso ou Cenário}", numa linha e com no máximo 255 caracteres.</summary>
  public static string Resumo(SessaoEvidencia sessao)
  {
    var titulo = Linha(string.IsNullOrWhiteSpace(sessao.Titulo) ? sessao.Tarefa : sessao.Titulo);
    var caso = Linha(CenariosDaTarefa.PrimeiraLinha(sessao.Cenario));
    var texto = new StringBuilder("Defeito");
    if (titulo.Length > 0) texto.Append(" - ").Append(titulo);
    if (caso.Length > 0) texto.Append(" - ").Append(caso);
    return Limitar(texto.ToString(), LimiteResumo);
  }

  /// <summary>Corta em <paramref name="max"/> caracteres, com reticências, sem deixar um par substituto pela metade.</summary>
  public static string Limitar(string texto, int max)
  {
    if (texto.Length <= max) return texto;
    var corte = max - 3;
    if (corte > 0 && char.IsHighSurrogate(texto[corte - 1])) corte--;
    return texto[..corte].TrimEnd() + "...";
  }

  /// <summary>Nome do anexo no Jira: evidencia-{Ordem:000}.png. Independe do nome do arquivo local, e a descrição usa o mesmo.</summary>
  public static string NomeNoJira(Evidencia ev) => $"evidencia-{ev.Ordem:000}.png";

  /// <summary>Nome de cada evidência no Jira (chave = Evidencia.Id). Se duas tiverem a mesma ordem, a segunda ganha um sufixo.</summary>
  public static Dictionary<string, string> Nomes(IEnumerable<Evidencia> evidencias)
  {
    var nomes = new Dictionary<string, string>();
    var usados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    foreach (var ev in evidencias)
    {
      var nome = NomeNoJira(ev);
      for (var i = 2; !usados.Add(nome); i++) nome = $"evidencia-{ev.Ordem:000}-{i}.png";
      nomes[ev.Id] = nome;
    }
    return nomes;
  }

  /// <summary>Nome do documento Word anexado: Evidencia_{tarefa}.docx.</summary>
  public static string NomeDocumento(SessaoEvidencia sessao)
  {
    var invalidos = Path.GetInvalidFileNameChars();
    var tarefa = new string((sessao.Tarefa ?? "").Trim().Select(c => invalidos.Contains(c) || char.IsWhiteSpace(c) ? '_' : c).ToArray());
    return $"Evidencia_{(tarefa.Length == 0 ? "sem-tarefa" : tarefa)}.docx";
  }

  /// <summary>Evidências pré-marcadas: as da etapa "Resultado" e as do último "Passo N" que tiver prints.</summary>
  public static IReadOnlyList<Evidencia> PreMarcadas(SessaoEvidencia sessao)
  {
    var marcadas = sessao.Evidencias
      .Where(e => string.Equals(e.Etapa?.Trim(), "Resultado", StringComparison.OrdinalIgnoreCase))
      .ToList();
    var ultimoPasso = sessao.Evidencias
      .Select(e => (ev: e, n: NumeroDoPasso(e.Etapa)))
      .Where(x => x.n > 0)
      .GroupBy(x => x.n)
      .OrderByDescending(g => g.Key)
      .FirstOrDefault();
    if (ultimoPasso != null) marcadas.AddRange(ultimoPasso.Select(x => x.ev));
    return marcadas.Distinct().OrderBy(e => e.Ordem).ToList();
  }

  /// <summary>Descrição em wiki markup (Jira DC). As evidências marcadas entram na ordem recebida.</summary>
  public static string Descricao(SessaoEvidencia sessao, IReadOnlyList<Evidencia> evidenciasMarcadas, IReadOnlyDictionary<string, string> nomesNoJira)
  {
    var sb = new StringBuilder();

    sb.Append("h3. Caso de teste\n");
    var cenario = Linha(CenariosDaTarefa.PrimeiraLinha(sessao.Cenario));
    // o cenário importado do Zephyr já começa com "CHAVE - nome": não repete a chave
    var chaveCaso = cenario.StartsWith(sessao.CasoTesteChave.Trim(), StringComparison.OrdinalIgnoreCase) ? "" : sessao.CasoTesteChave;
    var casoLinha = string.Join(" - ", new[] { chaveCaso, cenario }.Where(t => !string.IsNullOrWhiteSpace(t)).Select(t => Escapar(t)));
    sb.Append(casoLinha.Length > 0 ? casoLinha : Escapar(Linha(sessao.Tarefa))).Append("\n\n");

    sb.Append("h3. Passos executados\n");
    if (sessao.Passos.Count > 0)
    {
      foreach (var passo in sessao.Passos.OrderBy(p => p.Ordem))
        sb.Append("# ").Append(Escapar(Linha(passo.Descricao))).Append('\n');
    }
    else
    {
      foreach (var ev in sessao.Evidencias.OrderBy(e => e.Ordem).Where(e => Linha(e.Legenda).Length > 0))
        sb.Append("# ").Append(Escapar(Linha(ev.Legenda))).Append('\n');
    }
    sb.Append('\n');

    sb.Append("h3. Resultado esperado\n");
    sb.Append(Escapar(Multilinha(PassoQueFalhou(sessao, evidenciasMarcadas)?.ResultadoEsperado))).Append("\n\n");

    sb.Append("h3. Resultado obtido\n");
    sb.Append(Escapar(Multilinha(sessao.Observacoes))).Append("\n\n");

    sb.Append("h3. Ambiente\n");
    // o campo Ambiente saiu da tela; sessões antigas ainda têm o valor, e sem ele a coluna não aparece
    var comAmbiente = !string.IsNullOrWhiteSpace(sessao.Ambiente);
    sb.Append(comAmbiente ? "||Ambiente||Testador||Data||\n" : "||Testador||Data||\n");
    sb.Append('|');
    if (comAmbiente) sb.Append(Celula(sessao.Ambiente)).Append('|');
    sb.Append(Celula(sessao.Testador)).Append('|')
      .Append(Celula(sessao.Inicio.ToString("dd/MM/yyyy HH:mm"))).Append("|\n\n");

    sb.Append(SecaoEvidencias(evidenciasMarcadas, nomesNoJira));
    return sb.ToString();
  }

  /// <summary>Só a seção "h3. Evidências" (até o fim do texto), para regenerar quando a QA muda a seleção de prints.</summary>
  public static string SecaoEvidencias(IReadOnlyList<Evidencia> evidenciasMarcadas, IReadOnlyDictionary<string, string> nomesNoJira)
  {
    var sb = new StringBuilder(TituloSecaoEvidencias).Append('\n');
    foreach (var ev in evidenciasMarcadas)
    {
      var etapa = "*" + EscaparEmLinha(Linha(ev.Etapa)) + "*";
      var legenda = Linha(ev.Legenda);
      sb.Append(legenda.Length > 0 ? $"{etapa} - {Escapar(legenda)}" : etapa).Append('\n');
      var nome = nomesNoJira.TryGetValue(ev.Id, out var n) ? n : NomeNoJira(ev);
      sb.Append('!').Append(nome).Append("|thumbnail!\n");
    }
    return sb.ToString();
  }

  /// <summary>Troca, na descrição que a QA editou, só a seção de evidências (da última linha "h3. Evidências" até o fim).
  /// Sem a seção, acrescenta no final.</summary>
  public static string SubstituirSecaoEvidencias(string descricaoAtual, string novaSecao)
  {
    descricaoAtual ??= "";
    var normal = descricaoAtual.Replace("\r\n", "\n");
    var indice = -1;
    for (var i = normal.LastIndexOf(TituloSecaoEvidencias, StringComparison.Ordinal); i >= 0;
         i = i == 0 ? -1 : normal.LastIndexOf(TituloSecaoEvidencias, i - 1, StringComparison.Ordinal))
    {
      if (i == 0 || normal[i - 1] == '\n') { indice = i; break; }
    }
    if (indice < 0) return normal.TrimEnd() + (normal.Trim().Length > 0 ? "\n\n" : "") + novaSecao;
    return normal[..indice] + novaSecao;
  }

  /// <summary>Escapa os caracteres que quebram o wiki markup: { } [ ] | ! em qualquer posição e * # - no início do texto.</summary>
  public static string Escapar(string? texto, bool asteriscoSempre = false)
  {
    if (string.IsNullOrEmpty(texto)) return "";
    var sb = new StringBuilder();
    var inicioDeLinha = true;
    foreach (var c in texto)
    {
      if (c == '\n') { sb.Append(c); inicioDeLinha = true; continue; }
      if (c is '{' or '}' or '[' or ']' or '|' or '!' || (c == '*' && asteriscoSempre) || (inicioDeLinha && c is '*' or '#' or '-'))
        sb.Append('\\');
      sb.Append(c);
      if (!char.IsWhiteSpace(c)) inicioDeLinha = false;
    }
    return sb.ToString();
  }

  /// <summary>Como Escapar, mas para texto dentro de *...*: o * também é escapado em qualquer posição.</summary>
  private static string EscaparEmLinha(string texto) => Escapar(texto, asteriscoSempre: true);

  // ---------- internos ----------

  private static string Celula(string? texto)
  {
    var t = Escapar(Linha(texto));
    return t.Length > 0 ? t : " ";
  }

  /// <summary>Passo do caso de teste em que o defeito aconteceu: o último "Passo N" entre as evidências marcadas
  /// (o mais adiante) ou, sem nenhuma, null.</summary>
  private static PassoCasoTeste? PassoQueFalhou(SessaoEvidencia sessao, IReadOnlyList<Evidencia> marcadas)
  {
    var n = marcadas.Select(e => NumeroDoPasso(e.Etapa)).Where(x => x > 0).DefaultIfEmpty(0).Max();
    return n >= 1 && n <= sessao.Passos.Count ? sessao.Passos[n - 1] : null;
  }

  private static int NumeroDoPasso(string? etapa)
  {
    var m = EtapaPasso.Match(etapa ?? "");
    return m.Success && int.TryParse(m.Groups[1].Value, out var n) ? n : 0;
  }

  /// <summary>Texto numa linha só: quebras e espaços repetidos viram um espaço.</summary>
  private static string Linha(string? texto) => Espacos.Replace((texto ?? "").Trim(), " ");

  /// <summary>Preserva as quebras de linha (normalizando para \n) e apara as pontas.</summary>
  private static string Multilinha(string? texto) =>
    (texto ?? "").Replace("\r\n", "\n").Replace('\r', '\n').Trim();
}
