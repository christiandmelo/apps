# Exemplos de respostas do Jira / Zephyr Scale

Fixtures dos testes de `TestEvidence.Tests`.

## Reais (etapa 0, 01/12/2026, tarefa `CESBHPLATSEGE-658`)

Respostas do `jiraproducao`, gravadas sem headers nem token. Elas confirmam que a rota principal do Zephyr funciona e que o parser lê esse formato.

| Arquivo | Rota |
| --- | --- |
| `real-issue-CESBHPLATSEGE-658.json` | `GET /rest/api/2/issue/CESBHPLATSEGE-658?fields=summary,project,description,status,issuetype` |
| `real-search-CESBHPLATSEGE-658.json` | `GET /rest/atm/1.0/testcase/search?query=issueKeys IN ("CESBHPLATSEGE-658")&fields=key,name,objective,precondition,status,testScript` (6 casos) |
| `real-testcase-CESBHPLATSEGE-T77.json` | um caso da mesma busca sem `fields`, que traz também `issueLinks`, `projectKey`, `priority` etc. (o campo `createdBy` foi removido) |

O que a etapa 0 mostrou:
- `status` e `issueLinks` vêm como texto: `"Approved"` e `["CESBHPLATSEGE-658"]`.
- Os passos `STEP_BY_STEP` trazem `index`, `description` e `expectedResult`. O `testData` não vem quando está vazio, e os textos não vêm em HTML nesta tarefa.
- A busca com `fields=` devolve só os campos pedidos, sem `issueLinks` nem `precondition` vazios.

## Sintéticos

Os arquivos sem o prefixo `real-` foram montados a partir do formato documentado da API do Zephyr Scale Server (`/rest/atm/1.0`) e do Jira REST v2. Eles continuam porque cobrem o que a tarefa real não tem: textos em HTML, `PLAIN_TEXT`, `BDD`, caso sem `issueLinks` e erro 400. Chaves e textos são fictícios (`DEMO-...`).

| Arquivo | Rota |
| --- | --- |
| `issue.json` | `GET /rest/api/2/issue/DEMO-101?fields=summary,project,description,status,issuetype` |
| `search-testcases.json` | busca de casos com STEP_BY_STEP com HTML, PLAIN_TEXT e BDD |
| `testcase-step-by-step.json` | `GET /rest/atm/1.0/testcase/DEMO-T1` (com `issueLinks`) |
| `testcase-sem-link.json` | caso sem `issueLinks` |
| `erro-validacao.json` | corpo de um erro 400 do Jira |
