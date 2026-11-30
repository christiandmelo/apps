# Exemplos de respostas do Jira / Zephyr Scale

**Estes arquivos são SINTÉTICOS.** Foram montados a partir do formato documentado da API do Zephyr Scale Server (`/rest/atm/1.0`) e do Jira REST v2, porque a etapa 0 da [fase 2](../FASE-2-JIRA-ZEPHYR.md) ainda não foi feita contra um Jira real.

Na etapa 0, trocar cada arquivo pela resposta real correspondente (sem o token, sem dados sensíveis) e ajustar os testes de `TestEvidence.Tests` se o formato diferir. Chaves e textos aqui são fictícios (`DEMO-...`).

| Arquivo | Rota |
| --- | --- |
| `issue.json` | `GET /rest/api/2/issue/DEMO-101?fields=summary,project,description,status,issuetype` |
| `search-testcases.json` | `GET /rest/atm/1.0/testcase/search?query=issueKeys IN ("DEMO-101")&fields=...` (STEP_BY_STEP com HTML, PLAIN_TEXT e BDD) |
| `testcase-step-by-step.json` | `GET /rest/atm/1.0/testcase/DEMO-T1` (com `issueLinks`) |
| `testcase-sem-link.json` | caso sem `issueLinks` |
| `erro-validacao.json` | corpo de um erro 400 do Jira |
