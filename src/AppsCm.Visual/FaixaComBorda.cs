using System.ComponentModel;

namespace AppsCm.Visual;

/// <summary>Painel com uma linha fina em cima ou embaixo (cabeçalho e rodapé das telas).</summary>
public sealed class FaixaComBorda : Panel
{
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
