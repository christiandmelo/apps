using TestEvidence.Models;
using Xunit;

namespace TestEvidence.Tests;

public sealed class AjusteHorarioTests
{
  private static SessaoEvidencia Sessao(DateTime? fim = null) => new()
  {
    Inicio = new DateTime(2026, 12, 1, 7, 50, 0),
    Fim = fim,
    JiraImportadoEm = new DateTime(2026, 12, 1, 7, 40, 0),
    Evidencias =
    {
      new Evidencia { Ordem = 1, CapturadoEm = new DateTime(2026, 12, 1, 8, 0, 0) },
      new Evidencia { Ordem = 2, CapturadoEm = new DateTime(2026, 12, 1, 8, 30, 15) },
    },
    Defeitos = { new DefeitoRegistrado { Chave = "ABC-9", CriadoEm = new DateTime(2026, 12, 1, 9, 0, 0) } },
  };

  [Fact]
  public void Soma_tres_horas_em_prints_inicio_e_fim()
  {
    var s = Sessao(fim: new DateTime(2026, 12, 1, 9, 0, 0));
    AjusteHorario.Aplicar(s, TimeSpan.FromHours(3));
    Assert.Equal(new DateTime(2026, 12, 1, 11, 0, 0), s.Evidencias[0].CapturadoEm);
    Assert.Equal(new DateTime(2026, 12, 1, 11, 30, 15), s.Evidencias[1].CapturadoEm);
    Assert.Equal(new DateTime(2026, 12, 1, 10, 50, 0), s.Inicio);
    Assert.Equal(new DateTime(2026, 12, 1, 12, 0, 0), s.Fim);
  }

  [Fact]
  public void Aceita_deslocamento_negativo_inclusive_virando_o_dia()
  {
    var s = Sessao(fim: new DateTime(2026, 12, 1, 9, 0, 0));
    AjusteHorario.Aplicar(s, new TimeSpan(-9, -30, 0));
    Assert.Equal(new DateTime(2026, 11, 30, 22, 30, 0), s.Evidencias[0].CapturadoEm);
    Assert.Equal(new DateTime(2026, 11, 30, 22, 20, 0), s.Inicio);
    Assert.Equal(new DateTime(2026, 11, 30, 23, 30, 0), s.Fim);
  }

  [Fact]
  public void Sessao_sem_Fim_continua_sem_Fim()
  {
    var s = Sessao(fim: null);
    AjusteHorario.Aplicar(s, TimeSpan.FromHours(1));
    Assert.Null(s.Fim);
    Assert.Equal(new DateTime(2026, 12, 1, 8, 50, 0), s.Inicio);
  }

  [Fact]
  public void Defeitos_e_importacao_do_Jira_nao_mudam()
  {
    var s = Sessao(fim: new DateTime(2026, 12, 1, 9, 0, 0));
    AjusteHorario.Aplicar(s, TimeSpan.FromHours(3));
    Assert.Equal(new DateTime(2026, 12, 1, 9, 0, 0), s.Defeitos[0].CriadoEm);
    Assert.Equal(new DateTime(2026, 12, 1, 7, 40, 0), s.JiraImportadoEm);
  }

  [Fact]
  public void Deslocamento_zero_nao_altera_nada()
  {
    var s = Sessao(fim: new DateTime(2026, 12, 1, 9, 0, 0));
    AjusteHorario.Aplicar(s, TimeSpan.Zero);
    Assert.Equal(new DateTime(2026, 12, 1, 8, 0, 0), s.Evidencias[0].CapturadoEm);
    Assert.Equal(new DateTime(2026, 12, 1, 9, 0, 0), s.Fim);
  }
}
