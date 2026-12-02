# Design

## Context

Motivação em `proposal.md`. Estado atual relevante:

- O esquema já tem tudo o que o chaveamento precisa: `Jogo` com `JogoOrigemMandanteId`/`JogoOrigemVisitanteId`, `TipoVagaMandante`/`TipoVagaVisitante`, `PenaltisMandante`/`PenaltisVisitante` e as check constraints (migration `AdicionarChaveamentoMataMata`). Nenhuma migration é necessária.
- `Fase` já tem `Quartas` e `Semifinal`. `ResolvedorChaveamento` resolve origens em qualquer profundidade, e `MataMataService.SalvarResultadoAsync` já propaga a mudança de vencedor a todos os jogos eliminatórios carregados, inclusive os que não têm registro liberado.
- `DatabaseSeeder.SeedJogosFasesFinaisAsync` insere Quartas, Semifinal, 3º lugar e Final com `NovoJogo`, que não grava origens. Por isso, hoje, as vagas das Quartas e das Semifinais existem no banco sem vínculo e nunca se resolveriam. É a lacuna principal desta change.
- `DatabaseSeeder.SeedJogosOitavas` já grava vínculos em bancos carregados, de forma idempotente (só preenche vagas com origem nula). Este é o padrão a reaproveitar.
- `FasesComRegistro` (em `MataMataService`) é a única lista de fases com registro de resultado. Hoje contém Segunda Fase e Oitavas.
- `FaseMataMataPagina.razor` já renderiza uma fase inteira a partir de `Fase` e `Titulo`. `Oitavas.razor` e `Fase2.razor` são apenas casca de rota.
- `PortalNavbar.razor` tem uma lista `Itens` com os links; "Oitavas" já está nela.
- `JogoMataMataEditor.razor` já rotula o campo de gols como "Gols (com prorrogação)" e exibe os pênaltis só no empate.
- Três testes existentes dependem das Quartas sem vínculo e sem registro (ver D7).

## Goals / Non-Goals

**Goals:**
- Duas páginas novas com a mesma implementação das Oitavas, sem componente novo.
- Vínculos das Quartas (com as Oitavas) e das Semifinais (com as Quartas), gravados pela carga inicial, em bancos novos e já carregados.
- Nenhuma mudança no código de resolução, de propagação ou de validação de placar.

**Non-Goals:**
- Vínculos da disputa do 3º lugar e da Final, e suas páginas.
- Qualquer alteração de esquema, migration ou entidade nova.
- Página Jogos e Landing Page (Home): continuam mostrando a descrição da vaga, como já registrado como dívida na change anterior.

## Decisions

### D1. Rotas e títulos
- `/quartas` → `Quartas.razor`, `Fase.Quartas`, título "Quartas de Final".
- `/semifinais` → `Semifinais.razor`, `Fase.Semifinal`, título "Semifinais".

Seguem o padrão de `Oitavas.razor` (`@page`, `@rendermode InteractiveServer`, `<FaseMataMataPagina>`). "Semifinais" (plural, sem maiúscula no meio) segue o nome dos arquivos de `./fontes` e a grafia do menu existente.

**Pasta das páginas:** o CLAUDE.md pede uma pasta por capacidade em `Components/Pages/`. `Quartas.razor` e `Semifinais.razor` ficam na raiz de `Components/Pages/`, ao lado de `Fase2.razor` e `Oitavas.razor`, porque são só cascas de rota. Os componentes do mata-mata continuam em `Components/Pages/MataMata/`. Mover as quatro cascas para `MataMata/` seria uma reorganização separada, sem mudança de comportamento, e fica fora desta change para não tocar nas Oitavas.

**Resumo esperado**, calculado pelos jogos de `jogos.json`, em horário de Brasília:
- Quartas: "4 partidas · 9 a 11 de julho de 2026 · horários de Brasília" (Quartas 4 é às 22:00 de 11/07 em Brasília, 01:00 UTC de 12/07).
- Semifinais: "2 partidas · 14 a 15 de julho de 2026 · horários de Brasília".

**Divergência entre fontes:** `copa2026_fases.txt` indica Quartas de 11 a 13/jul e Semifinais de 15 a 16/jul. Os arquivos de jogos (`copa2026_jogos_quartas.txt` e `copa2026_jogos_semifinal.txt`) indicam 9 a 11/jul e 14 a 15/jul, e são eles que geram `jogos.json`. Prevalecem os arquivos de jogos, porque detalham cada partida. A tabela de fases não é usada por esta change.

### D2. Menu na barra de navegação (decisão confirmada)
O pedido fala em "Landing Page". O menu global do portal é `PortalNavbar`, exibido em todas as páginas, inclusive na Landing Page, e as Oitavas já foram adicionadas lá pela change anterior. Os itens "Quartas" e "Semifinais" entram logo após "Oitavas". Blocos ou atalhos no corpo da Home (`Home.razor`) ficam fora do escopo.

### D3. Vínculos pela carga, com um único método reaproveitado
`SeedJogosOitavas` passa a delegar a gravação de vínculos a um método genérico `VincularOrigensAsync(context, jogos, fase, ct)`, que:
1. busca os jogos da `fase` com `Rotulo` e os jogos de origem por rótulo;
2. grava `JogoOrigem*Id` e `TipoVaga*` apenas nas vagas com origem nula (idempotente);
3. chama `SaveChangesAsync` e `ChangeTracker.Clear()` como hoje;
4. registra no log quantas vagas vinculou (ou "já gravados, nada alterado"), citando a fase;
5. devolve 1 se vinculou alguma vaga e 0 caso contrário, como as demais etapas. `SeedAsync` soma esses retornos para decidir o log "Seed já aplicado", e um segundo início deve continuar somando 0.

Os 4 jogos das Quartas têm 8 vagas, ligadas às 8 Oitavas (Quartas N ← Oitavas 2N−1 e 2N). Os 2 jogos das Semifinais têm 4 vagas, ligadas às 4 Quartas (Semifinal 1 ← Quartas 1 e 2; Semifinal 2 ← Quartas 3 e 4).

Chamadas, nesta ordem, em `SeedAsync`:
- `SeedJogosOitavas` (inalterado no resultado: insere e vincula Oitavas);
- `SeedJogosFasesFinaisAsync` (insere Quartas, Semifinal, 3º e Final, sem vínculo);
- `VincularOrigensAsync(Fase.Quartas)` e `VincularOrigensAsync(Fase.Semifinal)`.

A ordem importa: a origem das Quartas aponta para as Oitavas (já inseridas), e a das Semifinais aponta para as Quartas (inseridas na etapa anterior). Um rótulo de origem inexistente continua interrompendo a carga com erro (`Resolver`), como nas Oitavas.

Não se grava nenhuma seleção: `NovoJogo` continua deixando `SelecaoMandanteId` nulo para essas fases.

- *Alternativa: um método `VincularOrigensQuartasESemifinaisAsync` separado.* Rejeitada: duplicaria a lógica de vínculo das Oitavas, que já é testada.
- *Alternativa: ler o vínculo de `Jogo.DescricaoMandante` ("Venc. Oitavas 1").* Rejeitada: acopla regra a texto livre. O `jogos.json` já traz a origem estruturada (`origemMandante: {rotulo, tipo}`) e é a fonte usada pelas Oitavas.

### D4. Registro de resultado: só ampliar a lista de fases
`FasesComRegistro` passa a ser `{ SegundaFase, Oitavas, Quartas, Semifinal }`. Nenhum outro código muda: `SalvarResultadoAsync`, a validação em `MensagensMataMata` e o editor de `JogoMataMataEditor` já servem a qualquer fase da lista.

A propagação não depende dessa lista: `LimparDependentesComConfrontoAlterado` percorre todos os jogos eliminatórios carregados. Assim, alterar o vencedor de uma Quarta limpa a Semifinal que dependia dele, e alterar uma Oitava limpa a Quarta e, em cascata, a Semifinal.

### D5. Sem alteração da Final e do 3º lugar
Os jogos de 3º lugar e Final continuam inseridos pela carga (como hoje) sem vínculo e fora de `FasesComRegistro`. Como não têm origem, `ResolvedorChaveamento` os trata como vagas indefinidas. Nenhuma página os exibe nesta change.

### D6. Placar com prorrogação somada, sem placar da prorrogação separado
O pedido cita três informações: placar do tempo regulamentar, da prorrogação e dos pênaltis. O modelo guarda o placar final (`GolsMandante`/`GolsVisitante`, prorrogação incluída) e os pênaltis. O editor reaproveitado pede "Gols (com prorrogação)" e, no empate, "Pênaltis". O usuário informa o placar ao fim da prorrogação (ou do tempo regulamentar, se não houve prorrogação).

Guardar o placar do tempo regulamentar separado do placar da prorrogação exigiria colunas novas em `Jogos`, o que violaria "não alterar o banco de dados". A decisão do vencedor não precisa dessa separação (RN-03: empate no tempo normal → prorrogação → pênaltis; o vencedor sai dos gols totais e, se empatados, dos pênaltis).

- *Alternativa: dois campos de gols no editor, somados antes de gravar.* Rejeitada: a soma não poderia ser desfeita ao reabrir o editor, pois só o total fica gravado, e o usuário veria valores diferentes dos que digitou.
- Se for preciso exibir "vitória na prorrogação", uma change futura poderá adicionar a coluna, sem mudar a regra do vencedor.

### D7. Testes existentes ajustados ao novo escopo
Três testes verificam o escopo anterior e vão falhar sem ajuste. Eles mantêm a intenção, mas usam jogos que continuam fora do escopo:

| Teste | Ajuste |
|---|---|
| `MataMataSeedTests.QuartasEFasesSeguintes_SemVinculo` | Passa a verificar só "Terceiro lugar" e "Final" (2 jogos, sem vínculo). Recomenda-se renomeá-lo para `TerceiroLugarEFinal_SemVinculo`. A cobertura das Quartas e das Semifinais vai para os testes novos do grupo 1 das tarefas. |
| `MataMataServiceTests.FaseForaDoRegistro_Rejeitada` | `InlineData("Quartas 1")` vira `InlineData("Terceiro lugar")` e `InlineData("Final")`. |
| `ChaveamentoModeloTests.TipoSemVinculoERejeitado` | O UPDATE passa a usar `Rotulo = 'Final'`, que continua sem vínculo; com "Quartas 1" vinculada, ele não violaria mais a constraint. |

Nenhum outro teste depende das Quartas ou das Semifinais (verificado por busca em `PortalCopa26.Tests`).

## Risks / Trade-offs

- **Carga em bancos existentes:** os vínculos das Quartas e das Semifinais são gravados em linhas já existentes. Não há conflito: as colunas são nulas antes. Se alguma Quarta ou Semifinal já tiver seleção gravada (não acontece com o seed atual), a check constraint `CK_Jogos_Origem*` rejeitará o vínculo e a carga falhará. Verificar antes de publicar, com um banco de teste.
- **Menu mais largo (resolvido na implementação):** com dez itens, a barra precisa de cerca de 1110 px. Com o limite anterior de recolhimento (768 px), os links finais ficavam cortados e surgia rolagem horizontal entre 768 e ~1110 px (com 8 itens, o defeito já existia entre 768 e ~940 px). Reduzir espaçamento não bastaria (faltam ~340 px em 768 px). Decisão: recolher o menu abaixo de 1200 px (breakpoint `xl` do Bootstrap), em `PortalNavbar.razor.css`, com o requisito "Menu em telas estreitas" atualizado. Alternativa rejeitada: submenu "Mata-mata", que mudaria a estrutura da navegação.
- **Nomenclatura:** o `Numero` do seed não é a numeração oficial da FIFA (ver `design.md` da change das Oitavas). Telas usam o `Rotulo`.
- **Texto de vaga:** as fontes usam "Venc. Oitavas 1", e as páginas mostram essa forma. O pedido escreve "Vencedor Oitavas 1". Mantemos "Venc." para ficar igual às fontes e às páginas já publicadas.

- **Testes existentes:** sem os ajustes de D7, `dotnet test` falha em três testes. O ajuste faz parte das tarefas, não é uma regressão.

## Open Questions

Nenhuma. Decisões fechadas na revisão: menu na barra de navegação (D2), placar com prorrogação somada (D6), pasta das páginas (D1) e datas pelos arquivos de jogos (D1).
