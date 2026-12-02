# Proposal

## Why

O portal já carrega os 32 jogos do mata-mata, mas eles são somente leitura e as vagas das fases seguintes são apenas texto ("Venc. Segundafase 1"). Não existe como registrar o resultado oficial de um jogo eliminatório, nem como saber quem venceu, nem como levar o vencedor para a fase seguinte. Esta change abre o mata-mata pela Segunda Fase e pelas Oitavas de Final, com um modelo de chaveamento que já serve às quartas, semifinais, 3º lugar e final.

## What Changes

- **Modelo**: o `Jogo` passa a referenciar, para cada lado, o jogo de origem da vaga e o tipo da vaga (vencedor ou perdedor). O jogo também ganha o placar dos pênaltis, para que todo jogo eliminatório encerrado tenha um vencedor. Uma migration aplica as mudanças sem perder dados.
- **Chaveamento calculado**: as seleções das Oitavas não são gravadas. Elas são resolvidas a cada consulta, seguindo a referência até o jogo de origem e aplicando o vencedor dele. Nenhuma seleção é copiada entre fases.
- **Resultados do mata-mata**: o usuário registra, altera ou remove o resultado oficial (gols, incluindo prorrogação, e pênaltis em caso de empate) de jogos da Segunda Fase e das Oitavas. Se o vencedor de um jogo muda ou deixa de existir, os resultados dos jogos que dependem dele são removidos em cascata, porque o confronto deixou de ser o mesmo.
- **Seed**: o `DatabaseSeeder` ganha `SeedJogosSegundaFase(...)` e `SeedJogosOitavas(...)`. Os 16 + 8 jogos já existem em `jogos.json` (gerados de `./fontes/copa2026_Jogos_Segunda_fase.txt` e `./fontes/copa2026_jogos_oitavas.txt`). Os novos métodos inserem os jogos que faltarem (na ordem do número do jogo) e gravam nas Oitavas os vínculos com os jogos de origem. Isso vale também para bancos já populados, sem tocar em placares.
- **Gerador de seed**: `tools/seed-generator` passa a gravar em `jogos.json` a origem estruturada de cada vaga ("Venc."/"Perd." + rótulo do jogo), lida das fontes oficiais.
- **Interface**: duas novas páginas, `Fase2` (`/fase2`) e `Oitavas` (`/oitavas`), no layout do protótipo `../prototipo/jogos.html` (cards de jogo agrupados por dia). Cada card mostra as seleções, o estádio, a cidade, a data, o horário de Brasília e o placar, e tem um editor de resultado.
- **Menu**: os itens "Fase2" e "Oitavas" entram na barra de navegação, depois de "Grupos".

As regras seguem `docs/RegrasCopa2026.md` (seções de mata-mata), conferidas com o regulamento da FIFA para 2026. Isso inclui a validação de que o placar dos pênaltis é possível no formato oficial da disputa (até 5 cobranças por seleção, com fim antecipado e morte súbita).

Fora do escopo: simulador do mata-mata (incluindo a montagem da Segunda Fase pelo Anexo C da FIFA), páginas e vínculos de quartas, semifinais, 3º lugar e final, alterações na página Jogos e na Landing Page (registradas como dívida no design), cartões e suspensões, e a revisão dos critérios de desempate da fase de grupos.

## Capabilities

### New Capabilities
- `chaveamento-mata-mata`: participantes de cada jogo eliminatório resolvidos a partir dos jogos de origem, determinação do vencedor/perdedor (gols e pênaltis), registro de resultados oficiais e remoção em cascata quando um vencedor muda.
- `mata-mata-page`: páginas Fase2 e Oitavas, que listam os jogos da fase e permitem informar os resultados.

### Modified Capabilities
- `data-model`: o jogo de mata-mata ganha referência ao jogo de origem de cada vaga (com tipo vencedor/perdedor) e placar de pênaltis.
- `seed-data`: os jogos da Segunda Fase e das Oitavas passam a ser conferidos por métodos próprios, e as Oitavas recebem os vínculos de origem, inclusive em bancos já carregados (nova exceção à carga idempotente).
- `portal-layout`: a barra de navegação ganha os links Fase2 e Oitavas.

## Impact

- `Models/Jogo.cs`, `Models/Enums.cs` (novo enum de tipo de vaga), `Data/Configurations/JogoConfiguration.cs`, nova migration em `Data/Migrations`.
- `Data/Seed/DatabaseSeeder.cs`, `Data/Seed/jogos.json`, `tools/seed-generator/gerar_seed.py`.
- Novo serviço `IMataMataService`/`MataMataService` e um resolvedor de chaveamento puro em `Services/`, registrados em `Extensions/ServiceCollectionExtensions.cs`. Novos DTOs em `Models/Dtos`.
- Novas páginas `Components/Pages/Fase2.razor` e `Components/Pages/Oitavas.razor`, com componentes em `Components/Pages/MataMata/`. Alteração em `Components/Layout/PortalNavbar.razor` e parâmetros opcionais em `Components/Shared/JogoCard.razor` (+ estilo `badge-done` em `wwwroot/css/portal.css`).
- Testes novos em `PortalCopa26.Tests`.
- Sem dependências novas. Simulações e resultados da fase de grupos não são afetados.
