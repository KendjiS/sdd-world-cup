# Proposal

## Why

O mata-mata já encadeia as fases pelo jogo de origem, grava o vencedor pelo resultado oficial (gols, prorrogação e pênaltis) e propaga mudanças em cascata, mas só expõe a Segunda Fase e as Oitavas. Os jogos das Quartas de Final e das Semifinais existem no banco, porém sem vínculo com as fases anteriores, e não há página para consultá-los ou registrar seus resultados. Esta change abre as duas fases seguintes com o mesmo mecanismo, sem regra nova.

## What Changes

- **Páginas**: duas novas páginas, `Quartas` (`/quartas`, título "Quartas de Final") e `Semifinais` (`/semifinais`, título "Semifinais"), usando o componente `FaseMataMataPagina` já existente e o layout de `../prototipo/jogos.html`. Cada página lista os jogos da fase já com o confronto resolvido, com placeholders ("Venc. Oitavas 1") enquanto a vaga não tiver vencedor.
- **Registro de resultado**: os jogos das Quartas e das Semifinais passam a aceitar o registro de resultado pelo mesmo editor das Oitavas, com as mesmas validações. O placar informado é o final da partida: gols do tempo regulamentar **somados aos da prorrogação** (campo "Gols (com prorrogação)") e, em caso de empate, os pênaltis. Não há placar da prorrogação separado, porque guardá-lo exigiria colunas novas no banco, o que as restrições desta change proíbem. Para decidir o vencedor, gols totais e pênaltis bastam.
- **Vínculos**: o seeder passa a gravar, nas vagas das Quartas, o vínculo com o vencedor das Oitavas correspondente, e, nas vagas das Semifinais, o vínculo com o vencedor das Quartas correspondente. Os jogos já existentes não são recriados nem duplicados. Os vínculos são gravados em bancos já carregados, sem tocar em placares, datas ou simulações.
- **Propagação**: vencedores das Quartas alimentam as Semifinais, e vencedores das Oitavas alimentam as Quartas, sem código específico por fase. Alterar ou remover um resultado recalcula as fases seguintes pelo mecanismo que já existe.
- **Menu**: a barra de navegação superior (menu global, exibido também na Landing Page) ganha os itens "Quartas" e "Semifinais", logo depois de "Oitavas". "Oitavas" já existe no menu e permanece.
- **Testes existentes**: três testes verificam hoje que as Quartas não têm vínculo e não aceitam resultado. Eles passam a usar a disputa do 3º lugar e a Final, que continuam fora do escopo.

Fora do escopo: Final, disputa de 3º lugar, vínculos desses dois jogos, placar da prorrogação separado do placar final, blocos ou atalhos no corpo da Home, alterações na página Jogos, alterações nas regras de Oitavas e Segunda Fase, e simulador do mata-mata. Nenhuma migration: as colunas de vínculo e de pênaltis já existem.

## Capabilities

### New Capabilities

Nenhuma. O comportamento cabe nas capacidades existentes.

### Modified Capabilities

- `chaveamento-mata-mata`: o registro de resultados passa a valer para Quartas de Final e Semifinais, com gols que incluem a prorrogação; o cenário de jogo fora das fases liberadas passa a usar 3º lugar e final; a propagação ganha cenários em três níveis (Oitavas → Quartas → Semifinais).
- `mata-mata-page`: novas páginas Quartas e Semifinais, com o mesmo comportamento de exibição, placeholders e registro de resultado das Oitavas.
- `seed-data`: os jogos das Quartas e das Semifinais recebem os vínculos com os jogos de origem, na mesma carga idempotente das Oitavas.
- `portal-layout`: a barra de navegação passa a mostrar Quartas e Semifinais após Oitavas, e o menu recolhe abaixo de 1200 px.

## Impact

- `Services/MataMataService.cs`: `FasesComRegistro` passa a incluir `Fase.Quartas` e `Fase.Semifinal`.
- `Data/Seed/DatabaseSeeder.cs`: a etapa de vínculos das Oitavas é generalizada para também gravar os vínculos das Quartas e das Semifinais, a partir de `Data/Seed/jogos.json` (gerado de `./fontes/copa2026_jogos_quartas.txt` e `./fontes/copa2026_jogos_semifinal.txt`). Os vínculos das Oitavas continuam idênticos.
- `Components/Pages/Quartas.razor` e `Components/Pages/Semifinais.razor` (novos), ambos delegando para `Components/Pages/MataMata/FaseMataMataPagina.razor`.
- `Components/Layout/PortalNavbar.razor`: dois itens novos. `PortalNavbar.razor.css`: o menu passa a recolher abaixo de 1200 px (antes, 768 px), para os dez links não ficarem cortados.
- `Services/MataMataServiceFalhaSimulada.cs`: só o comentário, que passa a citar as quatro páginas.
- `PortalCopa26.Tests`: testes novos do seeder (vínculos e idempotência) e do serviço (propagação e recálculo até as Semifinais). Ajuste de três testes existentes que dependiam das Quartas sem vínculo e sem registro: `MataMataSeedTests.QuartasEFasesSeguintes_SemVinculo`, `MataMataServiceTests.FaseForaDoRegistro_Rejeitada` e `ChaveamentoModeloTests.TipoSemVinculoERejeitado`.
- Sem alteração de esquema do banco, sem dependências novas, sem alteração em `Models/Jogo.cs`.
