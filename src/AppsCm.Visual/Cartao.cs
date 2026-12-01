using System.ComponentModel;

namespace AppsCm.Visual;

/// <summary>Superfície branca com borda fina, usada para agrupar conteúdo.</summary>
public sealed class Cartao : Panel
{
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
