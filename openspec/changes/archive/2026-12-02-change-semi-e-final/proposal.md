# Proposal

## Why

O mata-mata já vai da Segunda Fase às Semifinais, com placeholders, registro de resultado e propagação em cascata. Ainda faltam os dois últimos jogos da Copa: a disputa do 3º lugar e a Final. Os dois já estão no banco, mas sem vínculo com as Semifinais e sem página. Esta change fecha o torneio com uma página única: os dois jogos e o campeão em destaque. Usa o mesmo mecanismo de chaveamento, sem regra nova.

## What Changes

- **Página Final**: nova página `/final`, com o título "Final da Copa do Mundo". Ela tem três blocos: "Disputa do 3º Lugar" (Perd. Semifinal 1 x Perd. Semifinal 2), "Final" (Venc. Semifinal 1 x Venc. Semifinal 2) e o painel do campeão. Se a foto de um estádio não tiver URL definida ou não carregar, a seção aparece sem ela. As URLs do pedido chegaram cortadas e serão completadas pelo usuário. Cada jogo aparece no card do protótipo `../prototipo/jogos.html`, já usado nas outras fases (`JogoCard`), com a foto do estádio: Hard Rock Stadium, em Miami, para o 3º lugar, e MetLife Stadium, em Nova York/New Jersey, para a Final. Desde o primeiro acesso, as vagas mostram as descrições das fontes ("Perd. Semifinal 1", "Venc. Semifinal 2"). Cada descrição dá lugar à seleção, com bandeira e código FIFA, assim que o jogo de origem tiver vencedor.
- **Registro de resultado**: o 3º lugar e a Final passam a aceitar o registro de resultado, com o mesmo editor e as mesmas validações das outras fases. O campo "Gols (com prorrogação)" recebe o placar final, com a prorrogação incluída, e os pênaltis só aparecem em caso de empate. A prorrogação não tem campo próprio: guardá-la exigiria uma coluna nova no banco, que esta change não pode criar. Decisão do usuário: manter o campo único das outras fases.
- **Vínculos**: o seeder passa a gravar os vínculos do 3º lugar (perdedores das Semifinais) e da Final (vencedores das Semifinais). Eles já constam de `Data/Seed/jogos.json`, gerado a partir das fontes. A carga não recria nem duplica jogos, não altera placares e funciona também em bancos já carregados.
- **Propagação**: alterar ou remover o resultado de uma semifinal recalcula o 3º lugar e a Final, e o campeão sai do vencedor da Final. Tudo usa o resolvedor e a limpeza em cascata que já existem, sem mexer na lógica das Semifinais.
- **Painel do campeão**: aparece só quando a Final tem vencedor. O painel tem fundo dourado, a taça, a bandeira grande, o nome da seleção em fonte maior e a quantidade de títulos mundiais, já com o de 2026. Os confetes são opcionais, como no pedido: animação só em CSS, desligada com `prefers-reduced-motion`. O painel não depende deles. Remover o resultado da Final ou trocar o vencedor atualiza o painel ou o esconde.
- **Títulos mundiais**: novo arquivo oficial, `./fontes/copa2026_titulos_mundiais.txt`, com os campeões das Copas de 1930 a 2022. Decisão do usuário: nenhuma fonte atual tem esse dado, e o CLAUDE.md proíbe inventá-lo. O gerador de seed transforma o arquivo em `Data/Seed/titulos_mundiais.json`, que é lido em memória. Não há tabela nem entidade nova.
- **Menu**: a barra de navegação global, exibida também na Landing Page, ganha o item "Final" logo depois de "Semifinais".
- **Testes existentes**: três testes dependem hoje de o 3º lugar e a Final não terem vínculo nem registro. Eles serão ajustados ao novo escopo.

Fora do escopo: placar da prorrogação separado, fases depois da Final, vice-campeão e pódio, mudanças no Simulador, na página Jogos ou nas regras das Semifinais e das fases anteriores, migrations e entidades novas.

## Capabilities

### New Capabilities

- `final-page`: página `/final` com o 3º lugar, a Final, as fotos dos estádios, o registro de resultado e o painel do campeão, com a contagem de títulos mundiais.

### Modified Capabilities

- `chaveamento-mata-mata`: o registro de resultados passa a valer também para o 3º lugar e a Final. O cenário "fora das fases liberadas" passa a citar só a fase de grupos. A propagação ganha cenários Semifinal → 3º lugar/Final, incluindo a vaga de perdedor.
- `seed-data`: o 3º lugar e a Final recebem os vínculos com as Semifinais, e a regra que proibia esses vínculos é revista. Entra o arquivo de títulos mundiais nas fontes oficiais carregadas.
- `portal-layout`: a barra de navegação passa a mostrar "Final" depois de "Semifinais".

## Impact

- `Services/MataMataService.cs`: `Fase.TerceiroLugar` e `Fase.Final` entram em `FasesComRegistro`.
- `Data/Seed/DatabaseSeeder.cs`: `VincularOrigensAsync` também é chamado para `Fase.TerceiroLugar` e `Fase.Final`.
- `Services/FinalCopaService.cs` e `IFinalCopaService.cs` (novos): montam a página a partir de `IMataMataService` e do catálogo de títulos. `Models/Dtos/FinalCopaDtos.cs` (novo): `FinalCopaDto` e `CampeaoDto`. `Services/TitulosMundiais.cs` (novo) lê `titulos_mundiais.json` e é resolvido em `Program.cs` antes de `app.Run()`.
- `Services/MataMataServiceFalhaSimulada.cs`: só o comentário, que passa a citar a página Final.
- `Components/Pages/Final/` (novo): `FinalPagina.razor` (com `@page "/final"`), `JogoFinalSecao.razor` e `CampeaoPainel.razor`, com seus CSS isolados. Não há `Components/Pages/Final.razor`, para evitar conflito entre o tipo e o namespace.
- `Components/Pages/MataMata/ResumoFase.cs` (novo): cálculo do resumo, extraído de `FaseMataMataPagina.razor`, que passa a usá-lo.
- `Components/Shared/JogoCard.razor`: novo parâmetro opcional para o texto do selo do vencedor, com "Classificado" como padrão.
- `Components/Layout/PortalNavbar.razor`: novo item "Final".
- `tools/seed-generator/gerar_seed.py`, `./fontes` e `../prototipo/fontes`: novo arquivo de títulos, validado pelo usuário, e geração do JSON. `docs/RegrasCopa2026.md` passa a citar o novo arquivo.
- `Data/Seed/DatabaseSeeder.cs`: o texto do log de vínculos é ajustado para descrições como "Terceiro lugar" e "Final".
- `PortalCopa26.Tests`: testes novos (vínculos, registro, propagação e campeão) e ajuste de `MataMataSeedTests.TerceiroLugarEFinal_SemVinculo`, `MataMataServiceTests.FaseForaDoRegistro_Rejeitada` e `ChaveamentoModeloTests.TipoSemVinculoERejeitado`.
- Nada muda no esquema do banco, nas dependências ou em `Models/Jogo.cs`.
