# Proposal

## Why

Com a página `/grupos` somente leitura (change `criar-grupos-classificacao`), a classificação só muda quando os resultados oficiais são gravados fora da aplicação. O pedido exige que o registro e a atualização dos resultados oficiais da fase de grupos sejam feitos diretamente na página, com a classificação refletida na hora.

## What Changes

- Em cada jogo do grupo, dois campos de gols e os botões "Salvar" e "Limpar".
- Validação: inteiros de 0 a 30; um resultado só é gravado com os dois lados preenchidos; campo inválido mostra "Informe de 0 a 30" e nada é gravado.
- Gravação em `Jogos.GolsMandante` e `Jogos.GolsVisitante`; resultado pode ser atualizado ou removido.
- Após cada gravação, a página é recarregada com os dados completos (`ObterPaginaAsync`), sem recarregar o navegador. Assim a classificação do grupo, as estatísticas, o placar do jogo e os destaques de wildcard de **todos** os grupos ficam corretos.
- Mensagem de falha: "Não foi possível salvar o resultado. Tente novamente.", mantendo a classificação anterior.

Decisão: não haverá restrição de acesso à edição dos resultados; a página é pública, como as demais. Fora do escopo: mata-mata e cartões.

## Capabilities

### New Capabilities
<!-- Nenhuma. -->

### Modified Capabilities
- `grupos-page`: acrescenta a gravação de resultados oficiais e a atualização da página após salvar. Depende da change `criar-grupos-classificacao` estar arquivada, pois o capability só existe no spec principal depois disso.

## Impact

- **Código novo:** `Components/Pages/Grupos/JogoGrupoEditor.razor` (campos, validação e mensagens), método `SalvarResultadoAsync` em `GrupoService` e `IGrupoService`.
- **Código alterado:** `Components/Pages/Grupos/GruposPagina.razor` (recarga completa após salvar), `JogoGrupoLinha.razor` (passa a ser substituída por `JogoGrupoEditor` no modo de edição).
- **Banco:** uso das colunas existentes `Jogos.GolsMandante` e `Jogos.GolsVisitante`; nenhuma migração.
- **Dependências:** exige `criar-grupos-classificacao` arquivada.
