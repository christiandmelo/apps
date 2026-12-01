using System.ComponentModel;

namespace AppsCm.Visual;

/// <summary>Base das telas: fundo, cor de texto e fonte do tema, e escala por DPI (AutoScaleMode.Dpi, base 96).
/// O layout das telas que herdam deste form é pensado em 100% (96 DPI) e escala sozinho em 125%/150%.
/// Fundo, cor e fonte não vão para o .Designer.cs enquanto forem os do tema.</summary>
public class FormTema : Form
{
  public FormTema()
  {
    AutoScaleDimensions = new SizeF(96F, 96F);
    AutoScaleMode = AutoScaleMode.Dpi;
    Tema.Aplicar(this);
  }

  public override Color BackColor { get => base.BackColor; set => base.BackColor = value; }
  private bool ShouldSerializeBackColor() => BackColor != Tema.Fundo;
  public override void ResetBackColor() => BackColor = Tema.Fundo;

  public override Color ForeColor { get => base.ForeColor; set => base.ForeColor = value; }
  private bool ShouldSerializeForeColor() => ForeColor != Tema.Texto;
  public override void ResetForeColor() => ForeColor = Tema.Texto;

  [System.Diagnostics.CodeAnalysis.AllowNull]
  public override Font Font { get => base.Font; set => base.Font = value; }
  private bool ShouldSerializeFont() => !Equals(Font, Tema.Fonte);
  public override void ResetFont() => Font = Tema.Fonte;
}
