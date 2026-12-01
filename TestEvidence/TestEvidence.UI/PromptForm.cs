using AppsCm.Visual;

namespace TestEvidence.UI;

/// <summary>Diálogo simples de uma linha de texto.</summary>
public sealed partial class PromptForm : FormTema
{
  public string Valor => txtValor.Text.Trim();

  public PromptForm(string titulo, string mensagem, string valorInicial = "")
  {
    InitializeComponent();
    Text = titulo;
    rotMensagem.Text = mensagem;
    txtValor.Text = valorInicial;
  }
}
