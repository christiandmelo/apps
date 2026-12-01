namespace AppsCm.Visual;

/// <summary>Guarda o fator de escala que o AutoScale já aplicou a um controle do tema.
/// Os valores do tema medidos em px (Padding, Margin, MinimumSize) crescem com a escala: o <c>ShouldSerialize</c>
/// compara com o padrão multiplicado por este fator, e assim o Designer não grava como "alterado" um valor que só foi escalado
/// (ex.: Padding 15 em vez de 10 quando a tela está a 150%).</summary>
internal sealed class FatorEscala
{
  private float _x = 1f;
  private float _y = 1f;

  /// <summary>Chamar de dentro de <c>ScaleControl</c>.</summary>
  public void Acumular(SizeF fator)
  {
    _x *= fator.Width;
    _y *= fator.Height;
  }

  public Padding Escalar(Padding padrao) => new(Arredondar(padrao.Left, _x), Arredondar(padrao.Top, _y), Arredondar(padrao.Right, _x), Arredondar(padrao.Bottom, _y));

  public Size Escalar(Size padrao) => new(Arredondar(padrao.Width, _x), Arredondar(padrao.Height, _y));

  /// <summary>Sem escala, a comparação é exata. Com escala, aceita 1 px de diferença por causa dos arredondamentos.</summary>
  public bool Confere(Padding atual, Padding padrao)
  {
    if (_x == 1f && _y == 1f) return atual == padrao;
    var esperado = Escalar(padrao);
    return Perto(atual.Left, esperado.Left) && Perto(atual.Top, esperado.Top) && Perto(atual.Right, esperado.Right) && Perto(atual.Bottom, esperado.Bottom);
  }

  public bool Confere(Size atual, Size padrao)
  {
    if (_x == 1f && _y == 1f) return atual == padrao;
    var esperado = Escalar(padrao);
    return Perto(atual.Width, esperado.Width) && Perto(atual.Height, esperado.Height);
  }

  private static int Arredondar(int valor, float fator) => (int)Math.Round(valor * fator);
  private static bool Perto(int a, int b) => Math.Abs(a - b) <= 1;
}
