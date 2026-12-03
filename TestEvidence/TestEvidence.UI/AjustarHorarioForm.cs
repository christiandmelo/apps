using AppsCm.Visual;

namespace TestEvidence.UI;

/// <summary>Pede quanto somar (ou subtrair) ao horário de todos os prints da evidência. Só devolve o deslocamento: quem aplica é a Revisão.</summary>
public sealed partial class AjustarHorarioForm : FormTema
{
  private readonly DateTime? _primeiroPrint;

  /// <summary>Deslocamento escolhido (pode ser negativo).</summary>
  public TimeSpan Deslocamento => new((int)numHoras.Value, (int)numMinutos.Value, 0);

  public AjustarHorarioForm(DateTime? primeiroPrint)
  {
    InitializeComponent();
    _primeiroPrint = primeiroPrint;
    Tema.EstilizarCampo(numHoras);     // não há controle do tema para o NumericUpDown
    Tema.EstilizarCampo(numMinutos);
    AtualizarPrevia();
  }

  private void num_ValueChanged(object? sender, EventArgs e) => AtualizarPrevia();

  private void AtualizarPrevia()
  {
    var desloc = Deslocamento;
    btnAplicar.Enabled = desloc != TimeSpan.Zero;
    if (_primeiroPrint is not { } antes)
    {
      rotPrevia.Text = "Esta evidência não tem prints.";
      return;
    }
    rotPrevia.Text = desloc == TimeSpan.Zero
      ? $"Primeiro print: {antes:dd/MM HH:mm} (sem alteração)"
      : $"Primeiro print: {antes:dd/MM HH:mm} → {antes + desloc:dd/MM HH:mm}";
  }
}
