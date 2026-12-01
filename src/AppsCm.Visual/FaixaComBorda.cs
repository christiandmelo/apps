using System.ComponentModel;

namespace AppsCm.Visual;

/// <summary>Painel com uma linha fina em cima ou embaixo (cabeçalho e rodapé das telas).</summary>
public sealed class FaixaComBorda : Panel
{

  // ---------- escala: o AutoScale multiplica Padding/Margin/MinimumSize; o Designer só grava o que difere do padrão já escalado ----------

  private readonly FatorEscala _fator = new();

  protected override void ScaleControl(SizeF factor, BoundsSpecified specified)
  {
    _fator.Acumular(factor);
    base.ScaleControl(factor, specified);
  }

  [System.ComponentModel.Localizable(true), System.ComponentModel.Category("Layout")]
  public new Padding Padding { get => base.Padding; set => base.Padding = value; }
  private bool ShouldSerializePadding() => !_fator.Confere(Padding, DefaultPadding);
  private void ResetPadding() => Padding = _fator.Escalar(DefaultPadding);

  [System.ComponentModel.Localizable(true), System.ComponentModel.Category("Layout")]
  public new Padding Margin { get => base.Margin; set => base.Margin = value; }
  private bool ShouldSerializeMargin() => !_fator.Confere(Margin, DefaultMargin);
  private void ResetMargin() => Margin = _fator.Escalar(DefaultMargin);

  private bool _bordaEmCima;

  /// <summary>true: a linha fica em cima (rodapé); false: embaixo (cabeçalho).</summary>
  [DefaultValue(false)]
  public bool BordaEmCima
  {
    get => _bordaEmCima;
    set
    {
      if (_bordaEmCima == value) return;
      _bordaEmCima = value;
      Invalidate();
    }
  }

  public FaixaComBorda()
  {
    BackColor = Tema.Superficie;
    DoubleBuffered = true;
    ResizeRedraw = true;
  }

  public override Color BackColor { get => base.BackColor; set => base.BackColor = value; }
  private bool ShouldSerializeBackColor() => BackColor != Tema.Superficie;
  public override void ResetBackColor() => BackColor = Tema.Superficie;

  protected override void OnPaint(PaintEventArgs e)
  {
    base.OnPaint(e);
    using var borda = new Pen(Tema.Borda);
    var y = BordaEmCima ? 0 : Height - 1;
    e.Graphics.DrawLine(borda, 0, y, Width, y);
  }
}
