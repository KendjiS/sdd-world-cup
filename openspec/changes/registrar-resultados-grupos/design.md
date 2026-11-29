# Design

## Context

- Dependências: `extrair-nucleo-classificacao` (núcleo e `FaseGruposConsulta`, `PlacarRegras`) e `criar-grupos-classificacao` (`GrupoService.ObterPaginaAsync`, `GruposPagina`, `JogoGrupoLinha`).
- `Jogo.GolsMandante`/`GolsVisitante` são nullable e já existem no schema.
- Convenções: Razor não acessa `DbContext`; serviços usam `IDbContextFactory`.

## Goals / Non-Goals

**Goals:**
- Gravar e remover resultados oficiais pela página, com validação em um único lugar.
- Atualizar a página inteira após cada gravação.

**Non-Goals:**
- Controle de acesso à edição: decidido que não haverá restrição.
- Alterar a classificação, o núcleo ou o simulador.

## Decisions

### D1. Validação no serviço
`GrupoService.SalvarResultadoAsync(int jogoId, int? golsMandante, int? golsVisitante, CancellationToken)` valida: jogo da fase de grupos, inteiros de 0 a 30 (`PlacarRegras`), e os dois lados preenchidos ou ambos nulos. Erros de validação viram `ArgumentException`; o editor mostra a mensagem. O editor também valida no cliente, mas a regra oficial é a do serviço.

### D2. Gravação com `ExecuteUpdateAsync`
Atualiza somente `GolsMandante` e `GolsVisitante` do jogo, filtrando por `Id` e `Fase == Grupos`. Sem carregar a entidade inteira. Última gravação vence.

### D3. Recarga completa após salvar
Depois de gravar, a página chama `ObterPaginaAsync` de novo e substitui todo o estado. Substituir só o grupo afetado deixaria o destaque de wildcard de outros grupos desatualizado, porque um terceiro lugar pode mudar de grupo para grupo. O custo é uma leitura de 72 jogos e 48 seleções, pequena para o porte da aplicação.

*Alternativa descartada:* atualizar só o grupo afetado e recalcular os terceiros no cliente. Duplicaria a regra de ranking de terceiros na página.

### D4. Editor de jogo
`JogoGrupoEditor.razor` substitui `JogoGrupoLinha` no modo de edição. Estado local (valores digitados, erro, em gravação) fica no componente; a página recebe o resultado da gravação e recarrega.

## Risks / Trade-offs

- **Resultados oficiais editáveis por qualquer visitante** (página pública, sem autenticação) → Risco aceito pelo usuário: não haverá restrição de acesso à edição.
- **Gravação concorrente do mesmo jogo** → Última gravação vence; a página recarregada mostra o valor final.
- **Recarga completa a cada gravação** → Custo baixo (uma consulta com 72 jogos); medir se houver lentidão.
- **Falha parcial** (gravação feita, recarga falha) → Mensagem de erro e a página mantém o último estado válido; o usuário pode recarregar.

## Migration Plan

Sem migração. Rollback: reverter o commit; os resultados gravados permanecem válidos.

## Open Questions

Nenhuma. Controle de acesso: decidido que a edição é aberta, sem login nem senha.
