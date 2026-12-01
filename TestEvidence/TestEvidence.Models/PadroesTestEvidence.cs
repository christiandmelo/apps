using System.Text.Json;

namespace TestEvidence.Models;

/// <summary>
/// Padrões distribuídos com o app (arquivo test-evidence.padroes.json, ao lado da DLL, vai no instalador).
/// Diferente do configs.json, que é de cada usuário: aqui ficam os valores que toda QA deve receber pronto,
/// e que podem mudar a cada versão sem depender do que cada um já salvou.
/// </summary>
public sealed class PadroesTestEvidence
{
  public const string NomeArquivo = "test-evidence.padroes.json";

  public int Versao { get; set; } = 1;
  public PadroesDefeito Defeito { get; set; } = new();

  /// <summary>Usados quando o arquivo não existe ou não pode ser lido (o app nunca fica sem padrão).</summary>
  public static PadroesTestEvidence Embutidos() => new()
  {
    Defeito = new PadroesDefeito
    {
      SugestoesCampos = new(StringComparer.OrdinalIgnoreCase)
      {
        ["Identificador"] = "Teste Sistêmico",
        ["Tipo do Defeito"] = "Funcionalidade > Defeito de regra de negócio"
      }
    }
  };

  /// <summary>Lê o arquivo de padrões da pasta informada (padrão: a pasta desta DLL). Nunca lança.</summary>
  public static PadroesTestEvidence Carregar(string? pasta = null)
  {
    try
    {
      pasta ??= Path.GetDirectoryName(typeof(PadroesTestEvidence).Assembly.Location) ?? AppContext.BaseDirectory;
      var caminho = Path.Combine(pasta, NomeArquivo);
      if (!File.Exists(caminho)) return Embutidos();
      var lido = JsonSerializer.Deserialize<PadroesTestEvidence>(File.ReadAllText(caminho),
        new JsonSerializerOptions { ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
      if (lido?.Defeito?.SugestoesCampos == null) return Embutidos();
      lido.Defeito.SugestoesCampos = new(lido.Defeito.SugestoesCampos, StringComparer.OrdinalIgnoreCase);
      return lido;
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or NotSupportedException)
    {
      return Embutidos();
    }
  }

  /// <summary>Sugestões efetivas para os campos obrigatórios do defeito: as do arquivo de padrões,
  /// sobrepostas pelas que a QA configurou no próprio configs.json (se houver).</summary>
  public IReadOnlyDictionary<string, string> SugestoesDefeito(OpcoesJiraEvidencia opcoes)
  {
    var efetivas = new Dictionary<string, string>(Defeito.SugestoesCampos, StringComparer.OrdinalIgnoreCase);
    foreach (var (campo, valor) in opcoes.SugestoesCamposDefeito)
      if (!string.IsNullOrWhiteSpace(valor)) efetivas[campo] = valor;
    return efetivas;
  }
}

public sealed class PadroesDefeito
{
  /// <summary>Nome do campo no Jira → texto da opção ("Pai > Filho" nas cascatas) ou texto livre. Só pré-preenche a tela.</summary>
  public Dictionary<string, string> SugestoesCampos { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
