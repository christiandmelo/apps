using System.ComponentModel;

namespace AppsCm.Visual;

/// <summary>Rótulo de campo de formulário, em cor secundária e com a fonte do tema.</summary>
public class Rotulo : Label
{

  // ---------- escala: o AutoScale multiplica Padding/Margin/MinimumSize; o Designer só grava o que difere do padrão já escalado ----------

  private readonly FatorEscala _fator = new();

  protected override void ScaleControl(SizeF factor, BoundsSpecified specified)
  {
    _fator.Acumular(factor);
    base.ScaleControl(factor, specified);
  }

  [System.ComponentModel.Localizable(true), System.ComponentModel.Category("Layout")]
  public new Padding Margin { get => base.Margin; set => base.Margin = value; }
  private bool ShouldSerializeMargin() => !_fator.Confere(Margin, DefaultMargin);
  private void ResetMargin() => Margin = _fator.Escalar(DefaultMargin);

  public Rotulo() : this(Tema.TextoSecundario) { }

  protected Rotulo(Color cor)
  {
    _cor = cor;
    Tema.EstilizarRotulo(this, cor);
  }

  private readonly Color _cor;

  [DefaultValue(true)]
  public override bool AutoSize { get => base.AutoSize; set => base.AutoSize = value; }

  [System.Diagnostics.CodeAnalysis.AllowNull]
  public override Font Font { get => base.Font; set => base.Font = value; }
  private bool ShouldSerializeFont() => !Equals(Font, Tema.Fonte);
  public override void ResetFont() => Font = Tema.Fonte;

  public override Color ForeColor { get => base.ForeColor; set => base.ForeColor = value; }
  private bool ShouldSerializeForeColor() => ForeColor != _cor;
  public override void ResetForeColor() => ForeColor = _cor;
}

/// <summary>Rótulo secundário (mesmo visual do <see cref="Rotulo"/>; nome para o uso em legendas e dicas).</summary>
public class RotuloSecundario : Rotulo
{
  public RotuloSecundario() : base(Tema.TextoSecundario) { }
}
