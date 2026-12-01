using System.ComponentModel;

namespace AppsCm.Visual;

/// <summary>Campo de texto plano do tema: borda fina, fundo branco (cinza quando somente leitura) e altura mínima de 28 px.</summary>
public class CampoTexto : TextBox
{
  public CampoTexto()
  {
    Tema.EstilizarCampo(this);
  }

  protected override Size DefaultMinimumSize => new(0, 28);

  [DefaultValue(BorderStyle.FixedSingle)]
  public new BorderStyle BorderStyle { get => base.BorderStyle; set => base.BorderStyle = value; }

  protected override void OnReadOnlyChanged(EventArgs e)
  {
    base.OnReadOnlyChanged(e);
    BackColor = CorFundo;
  }

  private Color CorFundo => ReadOnly ? Tema.Fundo : Tema.Superficie;

  public override Color BackColor { get => base.BackColor; set => base.BackColor = value; }
  private bool ShouldSerializeBackColor() => BackColor != CorFundo;
  public override void ResetBackColor() => BackColor = CorFundo;

  public override Color ForeColor { get => base.ForeColor; set => base.ForeColor = value; }
  private bool ShouldSerializeForeColor() => ForeColor != Tema.Texto;
  public override void ResetForeColor() => ForeColor = Tema.Texto;

  [System.Diagnostics.CodeAnalysis.AllowNull]
  public override Font Font { get => base.Font; set => base.Font = value; }
  private bool ShouldSerializeFont() => !Equals(Font, Tema.Fonte);
  public override void ResetFont() => Font = Tema.Fonte;
}

/// <summary>Combo do tema: borda nativa e fundo branco (o ComboBox ignora MinimumSize; a altura vem da fonte).</summary>
public class CampoCombo : ComboBox
{
  public CampoCombo()
  {
    Tema.EstilizarCampo(this);
  }

  [DefaultValue(false)]
  public new bool IntegralHeight { get => base.IntegralHeight; set => base.IntegralHeight = value; }

  [DefaultValue(20)]
  public new int ItemHeight { get => base.ItemHeight; set => base.ItemHeight = value; }

  public override Color BackColor { get => base.BackColor; set => base.BackColor = value; }
  private bool ShouldSerializeBackColor() => BackColor != Tema.Superficie;
  public override void ResetBackColor() => BackColor = Tema.Superficie;

  public override Color ForeColor { get => base.ForeColor; set => base.ForeColor = value; }
  private bool ShouldSerializeForeColor() => ForeColor != Tema.Texto;
  public override void ResetForeColor() => ForeColor = Tema.Texto;

  [System.Diagnostics.CodeAnalysis.AllowNull]
  public override Font Font { get => base.Font; set => base.Font = value; }
  private bool ShouldSerializeFont() => !Equals(Font, Tema.Fonte);
  public override void ResetFont() => Font = Tema.Fonte;
}
