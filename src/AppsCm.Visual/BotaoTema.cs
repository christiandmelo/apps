using System.ComponentModel;

namespace AppsCm.Visual;

/// <summary>Base dos botões do tema. Aplica o estilo do <see cref="Tema"/> no construtor.
/// As propriedades de estilo informam ao Designer que não precisam ser gravadas no .Designer.cs
/// (enquanto tiverem o valor do tema), para que uma mudança no Tema chegue a todas as telas.</summary>
public abstract class BotaoTema : Button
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

  [System.ComponentModel.Localizable(true), System.ComponentModel.Category("Layout")]
  public new Size MinimumSize { get => base.MinimumSize; set => base.MinimumSize = value; }
  private bool ShouldSerializeMinimumSize() => !_fator.Confere(MinimumSize, DefaultMinimumSize);
  private void ResetMinimumSize() => MinimumSize = _fator.Escalar(DefaultMinimumSize);

  private readonly Color _fundo;
  private readonly Color _texto;
  private readonly Color _borda;
  private readonly Color _hover;

  protected BotaoTema(Color fundo, Color texto, Color borda, Color hover)
  {
    _fundo = fundo;
    _texto = texto;
    _borda = borda;
    _hover = hover;
    Tema.Estilizar(this, fundo, texto, borda, hover);
  }

  // ---------- valores padrão do tema (o Designer não grava o que for igual a eles) ----------

  protected override Padding DefaultPadding => new(10, 0, 10, 0);
  protected override Padding DefaultMargin => new(0, 0, 8, 0);
  protected override Size DefaultMinimumSize => new(0, 34);
  protected override Cursor DefaultCursor => Cursors.Hand;

  [DefaultValue(FlatStyle.Flat)]
  public new FlatStyle FlatStyle { get => base.FlatStyle; set => base.FlatStyle = value; }

  [DefaultValue(false)]
  public new bool UseVisualStyleBackColor { get => base.UseVisualStyleBackColor; set => base.UseVisualStyleBackColor = value; }

  [DefaultValue(true)]
  public override bool AutoSize { get => base.AutoSize; set => base.AutoSize = value; }

  [DefaultValue(AutoSizeMode.GrowOnly)]
  public new AutoSizeMode AutoSizeMode { get => base.AutoSizeMode; set => base.AutoSizeMode = value; }

  /// <summary>As cores do botão vêm do tema; ficam fora do Designer.</summary>
  [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
  public new FlatButtonAppearance FlatAppearance => base.FlatAppearance;

  // cores e fonte: desabilitado vira neutro (ver Tema.Estilizar)
  public override Color BackColor { get => base.BackColor; set => base.BackColor = value; }
  private bool ShouldSerializeBackColor() => BackColor != (Enabled ? _fundo : Tema.Fundo);
  public override void ResetBackColor() => BackColor = Enabled ? _fundo : Tema.Fundo;

  public override Color ForeColor { get => base.ForeColor; set => base.ForeColor = value; }
  private bool ShouldSerializeForeColor() => ForeColor != (Enabled ? _texto : Tema.TextoSecundario);
  public override void ResetForeColor() => ForeColor = Enabled ? _texto : Tema.TextoSecundario;

  [System.Diagnostics.CodeAnalysis.AllowNull]
  public override Font Font { get => base.Font; set => base.Font = value; }
  private bool ShouldSerializeFont() => !Equals(Font, Tema.FonteSemibold);
  public override void ResetFont() => Font = Tema.FonteSemibold;

  [System.Diagnostics.CodeAnalysis.AllowNull]
  public override Cursor Cursor { get => base.Cursor; set => base.Cursor = value; }
  private bool ShouldSerializeCursor() => Cursor != (Enabled ? Cursors.Hand : Cursors.Default);
  public override void ResetCursor() => Cursor = Enabled ? Cursors.Hand : Cursors.Default;
}

/// <summary>Ação principal da tela (azul, texto branco).</summary>
public class BotaoPrimario : BotaoTema
{
  public BotaoPrimario() : base(Tema.Primaria, Color.White, Tema.Primaria, Tema.PrimariaHover) { }
}

/// <summary>Ação secundária (branco com borda fina).</summary>
public class BotaoSecundario : BotaoTema
{
  public BotaoSecundario() : base(Tema.Superficie, Tema.Texto, Tema.Borda, Tema.Fundo) { }
}

/// <summary>Ação destrutiva (branco com texto vermelho).</summary>
public class BotaoPerigo : BotaoTema
{
  public BotaoPerigo() : base(Tema.Superficie, Tema.Perigo, Tema.Borda, Tema.PerigoSuave) { }
}
