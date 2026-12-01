using System.ComponentModel;

namespace AppsCm.Visual;

/// <summary>Superfície branca com borda fina, usada para agrupar conteúdo.</summary>
public sealed class Cartao : Panel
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

  public Cartao()
  {
    BackColor = Tema.Superficie;
    Padding = DefaultPadding;
    DoubleBuffered = true;
    ResizeRedraw = true;
  }

  // deixa a borda visível em volta do filho com Dock = Fill
  protected override Padding DefaultPadding => new(1);

  public override Color BackColor { get => base.BackColor; set => base.BackColor = value; }
  private bool ShouldSerializeBackColor() => BackColor != Tema.Superficie;
  public override void ResetBackColor() => BackColor = Tema.Superficie;

  protected override void OnPaint(PaintEventArgs e)
  {
    base.OnPaint(e);
    using var borda = new Pen(Tema.Borda);
    e.Graphics.DrawRectangle(borda, 0, 0, Width - 1, Height - 1);
  }
}
