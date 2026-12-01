using System.ComponentModel;
using AppsCm.Visual;
using Xunit;

namespace AppsCm.Visual.Tests;

/// <summary>O Designer do VS a 125%/150% faz o AutoScale multiplicar Padding, Margin e MinimumSize dos controles.
/// Se o <c>ShouldSerialize</c> comparasse com o padrão a 100%, o valor só escalado seria gravado no .Designer.cs (Padding 15 em vez de 10).
/// Estes testes escalam os controles e conferem que nada disso vira "alterado".</summary>
public class EscalaDoTemaTests
{
  private static readonly string[] Propriedades = { "Padding", "Margin", "MinimumSize" };

  public static IEnumerable<object[]> Casos() =>
    from tipo in new[] { typeof(BotaoPrimario), typeof(BotaoSecundario), typeof(BotaoPerigo), typeof(CampoTexto), typeof(CampoCombo), typeof(Cartao), typeof(Aviso), typeof(Rotulo), typeof(ListaTema), typeof(FaixaComBorda) }
    from fator in new[] { 1.25f, 1.5f, 2f }
    select new object[] { tipo, fator };

  private static void ConferirNaoSerializa(Control controle)
  {
    var props = TypeDescriptor.GetProperties(controle);
    foreach (var nome in Propriedades)
      Assert.False(props[nome]!.ShouldSerializeValue(controle), $"{controle.GetType().Name}.{nome} seria gravada no .Designer.cs (valor {props[nome]!.GetValue(controle)})");
  }

  [Theory]
  [MemberData(nameof(Casos))]
  public void Controle_escalado_nao_serializa_padding_margin_nem_minimumsize(Type tipo, float fator)
  {
    using var controle = (Control)Activator.CreateInstance(tipo)!;
    controle.Scale(new SizeF(fator, fator));
    ConferirNaoSerializa(controle);
  }

  [Theory]
  [InlineData(120)]
  [InlineData(144)]
  [InlineData(192)]
  public void Autoescala_do_form_nao_serializa_padding_margin_nem_minimumsize(int dpi)
  {
    // simula o designer num monitor com mais de 96 DPI: o form de 96 DPI recebe AutoScaleDimensions maiores e escala os filhos
    using var form = new FormTema();
    var controles = new Control[] { new BotaoPrimario(), new BotaoSecundario(), new BotaoPerigo(), new CampoTexto(), new CampoCombo(), new Cartao(), new Aviso() };
    foreach (var c in controles) form.Controls.Add(c);
    form.AutoScaleDimensions = new SizeF(96F, 96F);
    form.AutoScaleMode = AutoScaleMode.Dpi;
    form.SuspendLayout();
    form.Scale(new SizeF(dpi / 96f, dpi / 96f));
    foreach (var c in controles) ConferirNaoSerializa(c);
  }

  [Fact]
  public void Escala_continua_valendo_em_execucao()
  {
    using var botao = new BotaoPrimario();
    botao.Scale(new SizeF(1.5f, 1.5f));
    Assert.Equal(new Padding(15, 0, 15, 0), botao.Padding);
    Assert.Equal(51, botao.MinimumSize.Height);
    Assert.Equal(new Padding(0, 0, 12, 0), botao.Margin);

    using var campo = new CampoTexto();
    campo.Scale(new SizeF(1.5f, 1.5f));
    Assert.Equal(28, campo.MinimumSize.Height);   // o TextBox não escala a altura mínima (comportamento do WinForms)
  }

  [Fact]
  public void Valor_realmente_alterado_continua_sendo_serializado_mesmo_escalado()
  {
    using var botao = new BotaoPrimario();
    botao.Scale(new SizeF(1.5f, 1.5f));
    botao.Padding = new Padding(40, 0, 40, 0);
    Assert.True(TypeDescriptor.GetProperties(botao)["Padding"]!.ShouldSerializeValue(botao));

    using var sem_escala = new BotaoPrimario { Padding = new Padding(15, 0, 15, 0) };   // 15 a 100% é diferente do tema (10)
    Assert.True(TypeDescriptor.GetProperties(sem_escala)["Padding"]!.ShouldSerializeValue(sem_escala));
  }
}
