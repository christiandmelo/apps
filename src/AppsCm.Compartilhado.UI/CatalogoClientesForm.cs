using AppsCm.Visual;

namespace AppsCm.Compartilhado.UI;

/// <summary>Janela que hospeda o <see cref="CatalogoClientesControl"/>: o cadastro de clientes e projetos aberto de dentro dos apps.</summary>
public sealed partial class CatalogoClientesForm : FormTema
{
  /// <param name="criadoPor">Id do app que abre o cadastro (ex.: "test-evidence"): aparece em "criado por" nos itens novos.</param>
  public CatalogoClientesForm(string criadoPor = "shell")
  {
    InitializeComponent();
    catalogo.CriadoPor = criadoPor;
  }
}
