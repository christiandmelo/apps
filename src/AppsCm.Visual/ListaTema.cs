using System.ComponentModel;

namespace AppsCm.Visual;

/// <summary>Lista em detalhes do tema (ver <see cref="Tema.EstilizarLista"/>): sem borda, linhas de 32 px,
/// cabeçalho plano e seleção no estilo do Explorer. Colunas e itens continuam normais no Designer.</summary>
public class ListaTema : ListView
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

  /// <summary>Se verdadeiro (padrão), o tema estica a última coluna até o fim da lista. Desligue quando a tela
  /// distribui as larguras sozinha: o "-2" do ListView ajusta a coluna ao conteúdo e desfaz essa distribuição.</summary>
  [DefaultValue(true), System.ComponentModel.Category("Layout")]
  public bool EsticarUltimaColuna { get; set; } = true;

  public ListaTema()
  {
    View = View.Details;
    Tema.EstilizarLista(this);
  }

  [DefaultValue(View.Details)]
  public new View View { get => base.View; set => base.View = value; }

  [DefaultValue(BorderStyle.None)]
  public new BorderStyle BorderStyle { get => base.BorderStyle; set => base.BorderStyle = value; }

  [DefaultValue(true)]
  public new bool OwnerDraw { get => base.OwnerDraw; set => base.OwnerDraw = value; }

  /// <summary>A lista de imagens de 1x32 px que define a altura da linha é interna do tema.</summary>
  [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
  public new ImageList? SmallImageList { get => base.SmallImageList; set => base.SmallImageList = value; }

  public override Color BackColor { get => base.BackColor; set => base.BackColor = value; }
  private bool ShouldSerializeBackColor() => BackColor != Tema.Superficie;
  public override void ResetBackColor() => BackColor = Tema.Superficie;

  public override Color ForeColor { get => base.ForeColor; set => base.ForeColor = value; }
  private bool ShouldSerializeForeColor() => ForeColor != Tema.Texto;
  public override void ResetForeColor() => ForeColor = Tema.Texto;
}

/// <summary>Abas planas do tema (ver <see cref="Tema.EstilizarAbas"/>): sublinhado azul na aba ativa.</summary>
public class AbasTema : TabControl
{
  public AbasTema()
  {
    Tema.EstilizarAbas(this);
  }

  [DefaultValue(TabDrawMode.OwnerDrawFixed)]
  public new TabDrawMode DrawMode { get => base.DrawMode; set => base.DrawMode = value; }

  [DefaultValue(typeof(Point), "18, 6")]
  public new Point Padding { get => base.Padding; set => base.Padding = value; }

  [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
  public new Size ItemSize { get => base.ItemSize; set => base.ItemSize = value; }

  [System.Diagnostics.CodeAnalysis.AllowNull]
  public override Font Font { get => base.Font; set => base.Font = value; }
  private bool ShouldSerializeFont() => !Equals(Font, Tema.Fonte);
  public override void ResetFont() => Font = Tema.Fonte;
}
