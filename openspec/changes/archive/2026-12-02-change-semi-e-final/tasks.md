# Tasks

## 1. Títulos mundiais

- [x] 1.1 Criar `./fontes/copa2026_titulos_mundiais.txt` e a cópia em `../prototipo/fontes/`, com as 8 campeãs no formato de design.md (D4). Verificar: 22 anos distintos entre 1930 e 2022, e conteúdo validado pelo usuário antes da 1.2
- [x] 1.2 Acrescentar `ler_titulos(fontes)` em `tools/seed-generator/gerar_seed.py`, com as validações de D4, e gravar `Data/Seed/titulos_mundiais.json`. Verificar: o gerador mostra o total de títulos (22), e `git diff` só aponta o arquivo novo, sem mudança nos demais JSON
- [x] 1.3 Criar `Services/TitulosMundiais.cs`, um singleton com `Anteriores(codigoFifa)` (0 para código ausente) e `AnosPorSelecao`, que dá erro citando o caminho se o arquivo faltar. Registrar no DI e resolver em `Program.cs` antes de `app.Run()`. Verificar com teste: BRA = 5 (1958, 1962, 1970, 1994, 2002), GER = 4, ESP = 1, JPN = 0, total de 22 anos distintos, e pasta sem o arquivo → exceção
- [x] 1.4 Citar `copa2026_titulos_mundiais.txt` em `docs/RegrasCopa2026.md`, na parte do mata-mata ou das fontes, como origem da contagem de títulos do campeão. Verificar: `grep titulos_mundiais docs/RegrasCopa2026.md`

## 2. Vínculos do 3º lugar e da Final

- [x] 2.1 Chamar `VincularOrigensAsync` para `Fase.TerceiroLugar` ("Terceiro lugar") e `Fase.Final` ("Final") em `DatabaseSeeder.SeedAsync`, depois das Semifinais. Ajustar o texto do log para "Seed vínculos ({Descricao})" e atualizar o comentário de `SeedJogosFasesFinaisAsync`. Verificar: o log da carga lista as cinco fases com o texto novo
- [x] 2.2 Substituir `MataMataSeedTests.TerceiroLugarEFinal_SemVinculo` por `TerceiroLugarEFinal_VinculadosAsSemifinais`. Verificar com teste: o 3º lugar recebe o `Perdedor` de "Semifinal 1"/"Semifinal 2", a Final recebe o `Vencedor` de "Semifinal 1"/"Semifinal 2" e nenhuma seleção é gravada
- [x] 2.3 Estender `BancoComOitavasJogadas_RecebeVinculosDasQuartasESemifinaisSemAlterarResultados` (ou criar um teste ao lado dele) com resultados nas Semifinais e sem vínculos no 3º lugar e na Final. Verificar: os vínculos são gravados; placares, datas e simulações ficam iguais; o total continua em 104 jogos. `BancoAntigoSemVinculos_...` passa a cobrir os dois jogos sem mudança e deve continuar passando
- [x] 2.4 Verificar com teste: na segunda inicialização nada é inserido nem alterado, e a contagem por `Numero` não tem repetidos
- [x] 2.5 Ajustar `ChaveamentoModeloTests.TipoSemVinculoERejeitado` para `Rotulo = 'Segundafase 1'`. Verificar: o teste continua passando, rejeitado pela constraint `CK_Jogos_OrigemMandante`

## 3. Registro de resultado, propagação e campeão

Os testes deste grupo montam confrontos possíveis pelas fontes: "Semifinal 1" Alemanha x Espanha (Quartas 1 x Quartas 2) e "Semifinal 2" Brasil x Argentina (Quartas 3 x Quartas 4).

- [x] 3.1 Acrescentar `Fase.TerceiroLugar` e `Fase.Final` em `MataMataService.FasesComRegistro` e atualizar o comentário
- [x] 3.2 Remover `MataMataServiceTests.FaseForaDoRegistro_Rejeitada`, porque a fase de grupos continua coberta por `JogoDaFaseDeGrupos_Rejeitado`. Criar um teste que grava resultado no 3º lugar e na Final, cobrindo uma vitória na prorrogação (2 x 1 sem pênaltis) e um empate decidido nos pênaltis
- [x] 3.3 Verificar com teste: o 3º lugar e a Final com uma vaga indefinida rejeitam o registro com "O confronto ainda não está definido."
- [x] 3.4 Verificar com teste: "Semifinal 1" Alemanha 1 x 1 Espanha, com Espanha 5 x 4 nos pênaltis, põe a Espanha como mandante da Final e a Alemanha como mandante do 3º lugar
- [x] 3.5 Verificar com teste:
  - trocar o vencedor de "Semifinal 1" (Alemanha 2 x 1 Espanha → 1 x 2) limpa os resultados da Final e do 3º lugar;
  - mudar só o placar (3 x 1) os mantém;
  - remover o resultado volta às vagas "Venc. Semifinal 1" e "Perd. Semifinal 1"
- [x] 3.6 Verificar com teste: trocar o vencedor de "Quartas 1" limpa, em cascata, "Semifinal 1", a Final e o 3º lugar
- [x] 3.7 Criar `Models/Dtos/FinalCopaDtos.cs` (`FinalCopaDto`, `CampeaoDto`), `Services/IFinalCopaService.cs` e `Services/FinalCopaService.cs`, conforme D3, e registrar no DI
- [x] 3.8 Verificar com teste de `FinalCopaService`:
  - sem resultados → vagas descritas ("Perd./Venc. Semifinal N") e `Campeao` nulo;
  - Final Alemanha 1 x 2 Brasil → Brasil campeão, com 6 títulos;
  - resultado alterado para 1 x 0 → Alemanha, com 5;
  - Final 2 x 2, com Alemanha 5 x 3 nos pênaltis → Alemanha;
  - resultado removido → `Campeao` nulo;
  - campeão sem títulos anteriores → 1

## 4. Página Final

- [ ] 4.1 Receber do usuário as URLs completas das fotos dos estádios do 3º lugar e da Final, gravá-las em design.md (D8) e nas constantes de `FinalPagina`. Até lá, as constantes ficam nulas e as seções aparecem sem foto. Verificar: as duas URLs abrem a imagem no navegador e aparecem em `/final`
- [x] 4.2 Acrescentar o parâmetro opcional `RotuloVencedor` (padrão "Classificado") em `Components/Shared/JogoCard.razor`. Verificar: `/oitavas` continua mostrando "Classificado"
- [x] 4.3 Extrair o cálculo do resumo de `FaseMataMataPagina` para `Components/Pages/MataMata/ResumoFase.cs` (`Texto(IReadOnlyList<DateOnly>)`, uma data por jogo) e usá-lo na página existente. Verificar com teste unitário: lista vazia → "Horários de Brasília"; 2 jogos em 18 e 19/07 → "2 partidas · 18 a 19 de julho de 2026 · horários de Brasília"; 16 jogos entre 28/06 e 03/07 → "16 partidas · 28 de junho a 3 de julho de 2026 · horários de Brasília"; um único dia → sem intervalo
- [x] 4.4 Criar `Components/Pages/Final/JogoFinalSecao.razor` (+ `.razor.css`) com:
  - o título da seção;
  - a foto com `alt` "Estádio · Cidade", não renderizada sem URL e ocultada se falhar;
  - o `JogoCard` (selo, placar, pênaltis e "Informar resultado" só se `Editavel`) ou o `JogoMataMataEditor`
- [x] 4.5 Criar `Components/Pages/Final/CampeaoPainel.razor` (+ `.razor.css`) com:
  - fundo dourado, taça e texto "Campeão da Copa do Mundo FIFA 2026";
  - bandeira ampliada via `::deep .bandeira`, incluindo o fallback do código;
  - nome em fonte maior e "N título(s) mundial(is)" no singular ou no plural;
  - confetes opcionais, só em CSS, ocultos com `prefers-reduced-motion`.

  Verificar: contraste legível, cliques não bloqueados e painel completo sem os confetes
- [x] 4.6 Criar `Components/Pages/Final/FinalPagina.razor` com `@page "/final"` e `@rendermode InteractiveServer` (não criar `Components/Pages/Final.razor`, ver D5). A página faz carga interativa, edição, gravação e recarga, e mostra as mensagens de erro de carga e de gravação. Conteúdo:
  - título "Final da Copa do Mundo" e aba "Final da Copa do Mundo — PortalCopa26";
  - resumo via `ResumoFase`;
  - painel no topo quando houver campeão;
  - seções "Disputa do 3º Lugar" (selo "3º lugar") e "Final" (selo "Campeão").

  Verificar: `/final` abre com o Hard Rock Stadium (Miami) em 18/07 às 18:00 e o MetLife Stadium (Nova York/New Jersey) em 19/07 às 16:00, e o build não tem conflito de nome
- [x] 4.7 Atualizar os comentários de `Services/MataMataServiceFalhaSimulada.cs` para citar a página Final. Verificar com `Testes:FalhaGravacaoMataMata=true`: `/final` mostra "Não foi possível salvar o resultado. Tente novamente." e mantém o placar

## 5. Navegação

- [x] 5.1 Acrescentar `("final", "Final")` em `PortalNavbar.Itens`, logo depois de `("semifinais", "Semifinais")`. Verificar: o link aparece na Landing Page, leva a `/final` e fica destacado como ativo só nessa página

## 6. Verificação

- [x] 6.1 `dotnet build` sem erros e sem avisos novos
- [x] 6.2 `dotnet test`: todos os testes passando, os existentes (com os ajustes de 2.2, 2.5 e 3.2) e os novos
- [x] 6.3 Conferir a barra de navegação em 1000, 1199, 1200 e 1280 px. Abaixo de 1200 px, ela fica recolhida; a partir de 1200 px, os 11 links aparecem sem corte e sem rolagem horizontal. Se não couberem, ajustar o espaçamento ou a fonte em `PortalNavbar.razor.css` (D9)
- [x] 6.4 Rodar a aplicação e percorrer o roteiro, com confrontos possíveis pelas fontes:
  1. `/final` mostra só as vagas descritas.
  2. Levar Alemanha e Espanha a "Semifinal 1" pelas fases anteriores e registrar Alemanha 2 x 1 Espanha em `/semifinais`. `/final` passa a mostrar "Alemanha x Venc. Semifinal 2" e "Espanha x Perd. Semifinal 2".
  3. Levar Brasil e Argentina a "Semifinal 2" e decidi-la nos pênaltis. Os dois confrontos ficam completos, com bandeiras.
  4. Registrar o resultado da Final. O painel do campeão aparece.
  5. Alterar o resultado da Final. O campeão é recalculado.
  6. Remover o resultado de uma semifinal. As vagas descritas voltam e o painel some.
- [x] 6.5 Em um banco de teste, confirmar 104 jogos, com um "Terceiro lugar" e uma "Final" e sem `Numero` repetido. As simulações e os jogos da fase de grupos à Semifinal só podem ter mudado nos resultados informados no roteiro

## Workflow follow-up

- Depois da verificação, revisar com `sdd-review` se quiser e arquivar a change com `openspec-archive-change` para sincronizar `final-page`, `chaveamento-mata-mata`, `seed-data` e `portal-layout`.
