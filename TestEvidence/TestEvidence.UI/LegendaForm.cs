using AppsCm.Visual;

namespace TestEvidence.UI;

public sealed partial class LegendaForm : FormTema
{
  public string Legenda => txtLegenda.Text.Trim();
  public string Etapa => cboEtapa.Text;
  public bool Descartado { get; private set; }

  public LegendaForm(Bitmap print, IEnumerable<string> etapas, string etapaAtual)
  {
    InitializeComponent();
    picMiniatura.Image = CriarMiniatura(print, 220, 150);
    cboEtapa.Items.AddRange(etapas.Cast<object>().ToArray());
    cboEtapa.Text = etapaAtual;
    if (cboEtapa.SelectedIndex < 0 && cboEtapa.Items.Count > 0) cboEtapa.SelectedIndex = 0;
  }

  private void btnDescartar_Click(object? sender, EventArgs e)
  {
    Descartado = true;
    DialogResult = DialogResult.Cancel;
  }

  private void btnSalvar_Click(object? sender, EventArgs e) => DialogResult = DialogResult.OK;

  private void txtLegenda_KeyDown(object? sender, KeyEventArgs e)
  {
    if (e.KeyCode == Keys.Enter)
    {
      e.SuppressKeyPress = true;
      if (e.Shift) txtLegenda.SelectedText = Environment.NewLine;
      else DialogResult = DialogResult.OK;
    }
    else if (e.KeyCode == Keys.Escape)
    {
      e.SuppressKeyPress = true;
      txtLegenda.Clear();
      DialogResult = DialogResult.OK;
    }
  }

  private void LegendaForm_Shown(object? sender, EventArgs e)
  {
    Activate();
    txtLegenda.Focus();
  }

  private void LegendaForm_FormClosed(object? sender, FormClosedEventArgs e) => picMiniatura.Image?.Dispose();

  public void PosicionarPerto(Rectangle referencia)
  {
    var area = Screen.FromRectangle(referencia).WorkingArea;
    var x = Math.Clamp(referencia.Left, area.Left, Math.Max(area.Left, area.Right - Width));
    var y = referencia.Bottom + 8;
    if (y + Height > area.Bottom) y = Math.Max(area.Top, referencia.Top - Height - 8);
    Location = new Point(x, y);
  }

  private static Bitmap CriarMiniatura(Bitmap origem, int maxL, int maxA)
  {
    var escala = Math.Min(1.0, Math.Min((double)maxL / origem.Width, (double)maxA / origem.Height));
    var l = Math.Max(1, (int)(origem.Width * escala));
    var a = Math.Max(1, (int)(origem.Height * escala));
    var bmp = new Bitmap(l, a);
    using var g = Graphics.FromImage(bmp);
    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
    g.DrawImage(origem, 0, 0, l, a);
    return bmp;
  }
}
