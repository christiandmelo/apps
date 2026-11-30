using System.Net;
using System.Text.RegularExpressions;

namespace TestEvidence.Services.Jira;

/// <summary>Conversões puras de texto do Jira/Zephyr para texto simples.</summary>
public static class TextoJira
{
  private static readonly Regex Br = new(@"<br\s*/?>", RegexOptions.IgnoreCase | RegexOptions.Compiled);
  private static readonly Regex FimBloco = new(@"</(p|div|tr|ul|ol|h[1-6]|table|blockquote|pre)\s*>", RegexOptions.IgnoreCase | RegexOptions.Compiled);
  private static readonly Regex Li = new(@"<li(\s[^>]*)?>", RegexOptions.IgnoreCase | RegexOptions.Compiled);
  private static readonly Regex Td = new(@"</t[dh]\s*>", RegexOptions.IgnoreCase | RegexOptions.Compiled);
  private static readonly Regex Tags = new(@"<[^>]*>", RegexOptions.Compiled);

  /// <summary>O Zephyr Scale guarda os textos em HTML. br e fim de bloco viram quebra, li vira "- ", as demais tags somem.</summary>
  public static string HtmlParaTexto(string? html)
  {
    if (string.IsNullOrEmpty(html)) return "";
    var t = html.Replace("\r\n", "\n").Replace('\r', '\n');
    t = Br.Replace(t, "\n");
    t = FimBloco.Replace(t, "\n");
    t = Td.Replace(t, " ");
    t = Li.Replace(t, "\n- ");
    t = Tags.Replace(t, "");
    t = WebUtility.HtmlDecode(t).Replace(' ', ' ');
    return JuntarLinhas(t, manterUmaVazia: false);
  }

  private static readonly Regex Macros = new(@"\{(code|noformat|panel|quote|color|toc|anchor)(:[^}]*)?\}", RegexOptions.IgnoreCase | RegexOptions.Compiled);
  private static readonly Regex Mono = new(@"\{\{(.+?)\}\}", RegexOptions.Compiled);
  private static readonly Regex Titulo = new(@"^h[1-6]\.\s*", RegexOptions.Multiline | RegexOptions.Compiled);
  private static readonly Regex Marcador = new(@"^[ \t]*(\*+|#+|-)[ \t]+", RegexOptions.Multiline | RegexOptions.Compiled);
  private static readonly Regex Negrito = new(@"\*(\S(?:[^*\n]*?\S)?)\*", RegexOptions.Compiled);
  private static readonly Regex Italico = new(@"(?<!\w)_(\S(?:[^_\n]*?\S)?)_(?!\w)", RegexOptions.Compiled);
  private static readonly Regex LinkComTexto = new(@"\[([^\]|\n]+)\|[^\]\n]+\]", RegexOptions.Compiled);
  private static readonly Regex LinkSimples = new(@"\[(https?://[^\]\s]+)\]", RegexOptions.Compiled);
  private static readonly Regex Imagem = new(@"!\S+?\.(png|jpe?g|gif|bmp|svg|webp)(\|[^!\n]*)?!", RegexOptions.IgnoreCase | RegexOptions.Compiled);
  private static readonly Regex LinhaDeImagem = new(@"^[ \t]*!\S+?\.(png|jpe?g|gif|bmp|svg|webp)(\|[^!\n]*)?![ \t]*(\n|$)", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Compiled);
  private static readonly Regex Regua = new(@"^-{4,}\s*$", RegexOptions.Multiline | RegexOptions.Compiled);

  /// <summary>Descrição da issue (wiki markup do Jira) para texto simples.</summary>
  public static string WikiParaTexto(string? wiki)
  {
    if (string.IsNullOrEmpty(wiki)) return "";
    var t = wiki.Replace("\r\n", "\n").Replace('\r', '\n');
    t = Macros.Replace(t, "");
    t = Mono.Replace(t, "$1");
    t = LinhaDeImagem.Replace(t, "");   // linha só com imagem some inteira, sem deixar linha vazia
    t = Imagem.Replace(t, "");
    t = LinkComTexto.Replace(t, "$1");
    t = LinkSimples.Replace(t, "$1");
    t = Regua.Replace(t, "");
    t = Titulo.Replace(t, "");
    t = Marcador.Replace(t, "- ");
    t = Negrito.Replace(t, "$1");
    t = Italico.Replace(t, "$1");
    t = t.Replace(@"\\", "\n");
    t = string.Join("\n", t.Split('\n').Select(TabelaWiki));
    return JuntarLinhas(t, manterUmaVazia: true);
  }

  // linha de tabela: || cabeçalho || ou | célula | vira "a | b"
  private static string TabelaWiki(string linha)
  {
    var l = linha.Trim();
    if (!l.StartsWith('|')) return linha;
    l = l.Replace("||", "|").Trim('|');
    return string.Join(" | ", l.Split('|').Select(c => c.Trim()));
  }

  private static string JuntarLinhas(string texto, bool manterUmaVazia)
  {
    var saida = new List<string>();
    var vaziaAntes = false;
    foreach (var bruta in texto.Split('\n'))
    {
      var linha = bruta.TrimEnd();
      if (linha.Trim().Length == 0)
      {
        if (manterUmaVazia && saida.Count > 0) vaziaAntes = true;
        continue;
      }
      if (vaziaAntes) saida.Add("");
      vaziaAntes = false;
      saida.Add(linha);
    }
    return string.Join("\n", saida).Trim();
  }
}
