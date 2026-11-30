using AppsCm.Visual;

namespace GitSubmoduleSync.UI;

/// <summary>Diálogo simples de texto único — evita a dependência do Microsoft.VisualBasic.Interaction.</summary>
public partial class PromptForm : Form
{
  public string Valor => txtValor.Text.Trim();

  public PromptForm() : this("", "")
  {
  }

  public PromptForm(string titulo, string rotulo, string valorInicial = "")
  {
    InitializeComponent();
    Tema.Aplicar(this);
    Tema.EstilizarCampo(txtValor);
    Tema.ComoPrimario(btnOk, tamanhoFixo: true);
    Tema.ComoSecundario(btnCancelar, tamanhoFixo: true);
    // ação principal à direita, Cancelar à esquerda dela (o Designer tinha as posições invertidas)
    btnCancelar.Location = new Point(btnOk.Left, btnOk.Top);
    btnOk.Location = new Point(txtValor.Right - btnOk.Width, btnOk.Top);
    btnCancelar.Location = new Point(btnOk.Left - 8 - btnCancelar.Width, btnOk.Top);
    lblRotulo.ForeColor = Tema.TextoSecundario;
    Icon = IconeApp.Obter();
    Text = titulo;
    lblRotulo.Text = rotulo;
    txtValor.Text = valorInicial;
  }
}
