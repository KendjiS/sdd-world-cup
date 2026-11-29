# Tasks

## 1. Gravação de resultados oficiais

- [ ] 1.1 Implementar `SalvarResultadoAsync` em `GrupoService` com validação (jogo da fase de grupos, inteiros de 0 a 30 via `PlacarRegras`, os dois lados ou nenhum) e atualização de `GolsMandante`/`GolsVisitante` por `ExecuteUpdateAsync`; verificar com testes em banco de teste: gravar 2x1, atualizar para 3x1, remover resultado, rejeitar 31, rejeitar lado único, rejeitar jogo de mata-mata
- [ ] 1.2 Verificar que a gravação altera somente os campos de gols do jogo indicado; verificar com teste que os outros jogos e `SimulacaoJogos` permanecem iguais

## 2. Editor de jogo

- [ ] 2.1 Criar `JogoGrupoEditor.razor` com dois campos de gols, validação "Informe de 0 a 30", mensagem "Informe os gols das duas seleções" para resultado parcial, e botões "Salvar" e "Limpar"; verificar cada mensagem no navegador
- [ ] 2.2 Substituir `JogoGrupoLinha` por `JogoGrupoEditor` no modo de edição de `GruposPagina`; verificar que a página Grupos continua somente leitura para os jogos sem edição

## 3. Atualização da página

- [ ] 3.1 Após `SalvarResultadoAsync`, recarregar todo o estado com `ObterPaginaAsync` e substituí-lo na página, sem recarregar o navegador; verificar salvando um resultado no Grupo C e observando a tabela e o placar mudarem
- [ ] 3.2 Verificar o destaque de wildcard de outro grupo: salvar um resultado que muda o 8º melhor terceiro e confirmar que o destaque de outro grupo é atualizado sem recarregar
- [ ] 3.3 Exibir "Não foi possível salvar o resultado. Tente novamente." em falha de gravação e manter a classificação anterior; verificar simulando falha (banco indisponível em teste)

## 4. Verificação final

- [ ] 4.1 Rodar `dotnet test` completo e confirmar que todos os testes passam
- [ ] 4.2 Confirmar no banco real, após gravar e remover um resultado de teste, que `Jogos` volta ao estado original e `SimulacaoJogos` não mudou
