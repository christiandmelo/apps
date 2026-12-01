using System.ComponentModel;

namespace AppsCm.Visual;

/// <summary>Aviso em destaque: fundo amarelo-claro com uma barra de cor à esquerda.</summary>
public sealed class Aviso : Panel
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

  public Aviso()
  {
    BackColor = Tema.AlertaFundo;
    Padding = DefaultPadding;
    DoubleBuffered = true;
    ResizeRedraw = true;
  }

  protected override Padding DefaultPadding => new(16, 8, 10, 8);

  public override Color BackColor { get => base.BackColor; set => base.BackColor = value; }
  private bool ShouldSerializeBackColor() => BackColor != Tema.AlertaFundo;
  public override void ResetBackColor() => BackColor = Tema.AlertaFundo;

  protected override void OnPaint(PaintEventArgs e)
  {
    base.OnPaint(e);
    using var barra = new SolidBrush(Tema.AlertaBorda);
    e.Graphics.FillRectangle(barra, 0, 0, 4, Height);
    using var borda = new Pen(Color.FromArgb(250, 224, 160));
    e.Graphics.DrawRectangle(borda, 0, 0, Width - 1, Height - 1);
  }
}
