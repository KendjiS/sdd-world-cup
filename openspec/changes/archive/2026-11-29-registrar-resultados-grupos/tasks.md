# Tasks

## 1. Gravação de resultados oficiais

- [x] 1.1 Implementar `SalvarResultadoAsync` em `GrupoService` com validação (jogo da fase de grupos, inteiros de 0 a 30 via `PlacarRegras`, os dois lados ou nenhum) e atualização de `GolsMandante`/`GolsVisitante` por `ExecuteUpdateAsync`; verificar com testes em banco de teste: gravar 2x1, atualizar para 3x1, remover resultado, rejeitar 31, rejeitar lado único, rejeitar jogo de mata-mata
- [x] 1.2 Verificar que a gravação altera somente os campos de gols do jogo indicado; verificar com teste que os outros jogos e `SimulacaoJogos` permanecem iguais

## 2. Editor de jogo

- [x] 2.1 Criar `JogoGrupoEditor.razor` com dois campos de gols, validação "Informe de 0 a 30", mensagem "Informe os gols das duas seleções" para resultado parcial, e botões "Salvar" e "Limpar"; verificar cada mensagem no navegador
- [x] 2.2 Substituir `JogoGrupoLinha` por `JogoGrupoEditor` no modo de edição de `GruposPagina`; verificar que a página Grupos continua somente leitura para os jogos sem edição

## 3. Atualização da página

- [x] 3.1 Após `SalvarResultadoAsync`, recarregar todo o estado com `ObterPaginaAsync` e substituí-lo na página, sem recarregar o navegador; verificar salvando um resultado no Grupo C e observando a tabela e o placar mudarem
- [x] 3.2 Verificar o destaque de wildcard de outro grupo: salvar um resultado que muda o 8º melhor terceiro e confirmar que o destaque de outro grupo é atualizado sem recarregar
  - Verificado no navegador: Brasil 1x0 Haiti, Marrocos 1x0 Haiti e Haiti 0x0 Escócia (Grupo C) fizeram a Escócia virar possível wildcard (3º, 1 pt) e a República Tcheca (Grupo A) perder o destaque. A verificação do Grupo A foi feita numa nova carga da página, e não na mesma sessão que salvou os resultados. Os três resultados de teste foram removidos.
- [x] 3.3 Exibir "Não foi possível salvar o resultado. Tente novamente." em falha de gravação e manter a classificação anterior; verificar simulando falha (banco indisponível em teste)
  - Teste `BancoIndisponivel_GravacaoFalhaSemAlterarNada`: `SalvarResultadoAsync` propaga o erro quando o banco não abre contexto.
  - Interruptor de teste: `Testes:FalhaGravacaoGrupos=true` (variável de ambiente `Testes__FalhaGravacaoGrupos`) registra `GrupoServiceFalhaSimulada`, que falha toda gravação. Desligado por padrão, sem config no projeto. Pode ser removido depois de usar.
  - Verificado no navegador com o interruptor ligado: ao salvar Brasil 2 x 1 Marrocos, a página mostra "Não foi possível salvar o resultado. Tente novamente.", a classificação continua zerada e o editor permanece aberto com os valores digitados.

## 4. Verificação final

- [x] 4.1 Rodar `dotnet test` completo e confirmar que todos os testes passam
- [x] 4.2 Confirmar no banco real, após gravar e remover um resultado de teste, que `Jogos` volta ao estado original e `SimulacaoJogos` não mudou
