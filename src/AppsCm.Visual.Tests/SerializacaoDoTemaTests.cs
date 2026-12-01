using System.ComponentModel;
using AppsCm.Visual;
using Xunit;

namespace AppsCm.Visual.Tests;

/// <summary>O Designer do Visual Studio grava no .Designer.cs toda propriedade que o descritor diz que deve ser serializada.
/// Se o estilo do tema fosse gravado lá, ele ficaria congelado em cada tela. Estes testes garantem que, no estado padrão,
/// nenhuma propriedade de estilo é serializada, e que as propriedades de conteúdo e layout continuam sendo.</summary>
public class SerializacaoDoTemaTests
{
  public static IEnumerable<object[]> Controles() => new[]
  {
    new object[] { typeof(BotaoPrimario) },
    new object[] { typeof(BotaoSecundario) },
    new object[] { typeof(BotaoPerigo) },
    new object[] { typeof(Rotulo) },
    new object[] { typeof(RotuloSecundario) },
    new object[] { typeof(CampoTexto) },
    new object[] { typeof(CampoCombo) },
    new object[] { typeof(ListaTema) },
    new object[] { typeof(AbasTema) },
    new object[] { typeof(FormTema) },
    new object[] { typeof(Cartao) },
    new object[] { typeof(FaixaComBorda) },
    new object[] { typeof(Aviso) },
  };

  // tipo do WinForms de que cada controle deriva: a referência de "estado padrão" (o que o Designer grava num controle recém-criado)
  private static Type Referencia(Type tipo) =>
    typeof(BotaoTema).IsAssignableFrom(tipo) ? typeof(Button)
    : typeof(Label).IsAssignableFrom(tipo) ? typeof(Label)
    : typeof(Panel).IsAssignableFrom(tipo) ? typeof(Panel)
    : tipo.BaseType!;

  private static string[] Serializadas(object componente) =>
    TypeDescriptor.GetProperties(componente)
      .Cast<PropertyDescriptor>()
      // o serializador do Designer ignora o que tem DesignerSerializationVisibility.Hidden
      .Where(p => p.Attributes[typeof(DesignerSerializationVisibilityAttribute)] is not DesignerSerializationVisibilityAttribute { Visibility: DesignerSerializationVisibility.Hidden })
      .Where(p => p.ShouldSerializeValue(componente))
      .Select(p => p.Name)
      .OrderBy(n => n)
      .ToArray();

  [Theory]
  [MemberData(nameof(Controles))]
  public void Estado_padrao_nao_serializa_nenhuma_propriedade(Type tipo)
  {
    using var controle = (IDisposable)Activator.CreateInstance(tipo)!;
    using var referencia = (IDisposable)Activator.CreateInstance(Referencia(tipo))!;
    // um controle do tema recém-criado grava exatamente o mesmo que o controle nativo equivalente (nada de estilo)
    var esperadas = Serializadas(referencia).ToList();
    // FormTema: AutoScaleMode/AutoScaleDimensions são gravados pelo Designer em todo form (o valor é o mesmo do tema)
    if (controle is FormTema) esperadas.AddRange(new[] { "AutoScaleDimensions", "AutoScaleMode" });
    // Size/ClientSize são layout e podem diferir do controle nativo (altura mínima do tema), mas continuam sendo gravados normalmente
    var extras = Serializadas(controle).Except(esperadas).Except(new[] { "Size", "ClientSize" }).ToArray();
    Assert.True(extras.Length == 0, $"{tipo.Name} serializa propriedades de estilo: {string.Join(", ", extras)}");
  }

  [Theory]
  [MemberData(nameof(Controles))]
  public void Propriedades_de_estilo_do_tema_nao_precisam_ser_serializadas(Type tipo)
  {
    using var controle = (IDisposable)Activator.CreateInstance(tipo)!;
    var props = TypeDescriptor.GetProperties(controle);
    foreach (var nome in new[] { "BackColor", "ForeColor", "Font", "FlatStyle", "Cursor", "Padding", "MinimumSize" })
    {
      var p = props[nome];
      if (p is null) continue;   // nem todo controle tem todas
      Assert.False(p.ShouldSerializeValue(controle), $"{tipo.Name}.{nome} seria gravada no .Designer.cs (valor {p.GetValue(controle)})");
    }
  }

  [Fact]
  public void Botao_desabilitado_continua_sem_serializar_o_visual_neutro()
  {
    using var botao = new BotaoPrimario();
    botao.Enabled = false;
    Assert.Equal(Tema.Fundo, botao.BackColor);
    Assert.Equal(Tema.TextoSecundario, botao.ForeColor);
    Assert.Equal(new[] { "Enabled" }, Serializadas(botao).Except(Serializadas(new Button())));
  }

  [Fact]
  public void Botao_aplica_o_visual_do_tema()
  {
    using var botao = new BotaoPrimario();
    Assert.Equal(FlatStyle.Flat, botao.FlatStyle);
    Assert.Equal(Tema.Primaria, botao.BackColor);
    Assert.Equal(Color.White, botao.ForeColor);
    Assert.Equal(Tema.PrimariaHover, botao.FlatAppearance.MouseOverBackColor);
    Assert.Equal(34, botao.MinimumSize.Height);
    Assert.Equal(Cursors.Hand, botao.Cursor);
  }

  [Fact]
  public void Conteudo_e_layout_continuam_serializando()
  {
    using var botao = new BotaoSecundario
    {
      Text = "Salvar",
      Size = new Size(120, 40),
      Location = new Point(10, 20),
      Anchor = AnchorStyles.Right | AnchorStyles.Bottom,
      Name = "btnSalvar",
    };
    // (Location e Name são "sombreadas" pelo próprio Designer, que as grava por conta própria)
    Assert.Equal(new[] { "Anchor", "Size", "Text" }, Serializadas(botao).Except(Serializadas(new Button())));

    using var campo = new CampoTexto { Text = "x", Dock = DockStyle.Fill };
    Assert.Contains("Text", Serializadas(campo));
    Assert.Contains("Dock", Serializadas(campo));
  }

  [Fact]
  public void Valor_diferente_do_tema_e_serializado()
  {
    using var botao = new BotaoPrimario { BackColor = Color.Red };
    Assert.Contains("BackColor", Serializadas(botao));
    botao.ResetBackColor();
    Assert.DoesNotContain("BackColor", Serializadas(botao));
  }

  [Fact]
  public void Faixa_com_borda_serializa_a_borda_em_cima()
  {
    using var faixa = new FaixaComBorda { BordaEmCima = true };
    Assert.Contains("BordaEmCima", Serializadas(faixa));
  }

  [Fact]
  public void Campo_somente_leitura_serializa_apenas_o_ReadOnly()
  {
    using var campo = new CampoTexto { ReadOnly = true };
    Assert.Equal(Tema.Fundo, campo.BackColor);
    Assert.Equal(new[] { "ReadOnly" }, Serializadas(campo).Except(Serializadas(new TextBox())).Except(new[] { "Size" }));
  }

  [Fact]
  public void Aba_nao_pinta_a_pagina_em_tempo_de_projeto()
  {
    using var abas = new AbasTema();
    var pagina = new TabPage("Geral");
    abas.TabPages.Add(pagina);
    Assert.Equal(Tema.Fundo, pagina.BackColor);   // em execução, a página recebe o fundo do tema
    var props = TypeDescriptor.GetProperties(abas);
    Assert.IsType<DesignerSerializationVisibilityAttribute>(props["ItemSize"]!.Attributes[typeof(DesignerSerializationVisibilityAttribute)]);
    Assert.Equal(DesignerSerializationVisibility.Hidden, ((DesignerSerializationVisibilityAttribute)props["ItemSize"]!.Attributes[typeof(DesignerSerializationVisibilityAttribute)]!).Visibility);
  }

  [Fact]
  public void FormTema_aplica_fonte_cores_e_escala_por_dpi()
  {
    using var form = new FormTema();
    Assert.Equal(Tema.Fundo, form.BackColor);
    Assert.Equal(Tema.Texto, form.ForeColor);
    Assert.Equal(Tema.Fonte, form.Font);
    Assert.Equal(AutoScaleMode.Dpi, form.AutoScaleMode);
    Assert.Equal(new SizeF(96F, 96F), form.AutoScaleDimensions);
  }
}
