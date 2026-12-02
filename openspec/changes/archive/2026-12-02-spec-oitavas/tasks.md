# Tasks

## 1. Modelo de dados

- [x] 1.1 Criar o enum `TipoVaga { Vencedor, Perdedor }` em `Models/Enums.cs` e adicionar a `Jogo` os campos `JogoOrigemMandanteId`/`JogoOrigemMandante`, `JogoOrigemVisitanteId`/`JogoOrigemVisitante`, `TipoVagaMandante`, `TipoVagaVisitante`, `PenaltisMandante` e `PenaltisVisitante`, com XML doc (gols incluem prorrogação). Verificar com `dotnet build` sem erros nem avisos novos
- [x] 1.2 Configurar em `JogoConfiguration` as duas FKs auto-referentes com `DeleteBehavior.Restrict`, `TipoVaga*` como string (`HasMaxLength(20)`) e as check constraints por lado (origem e tipo ambos nulos ou ambos preenchidos; origem preenchida ⇒ seleção nula). Verificar com testes em `BancoDeTeste`: excluir jogo referenciado é rejeitado; vínculo sem tipo é rejeitado; vaga com origem e seleção é rejeitada
- [x] 1.3 Gerar a migration `AdicionarChaveamentoMataMata` (`dotnet ef migrations add`) e conferir que ela recria `Jogos` sem perda de dados. Verificar aplicando-a numa **cópia** de `App_Data/portalcopa26.db`: mesma contagem de jogos, mesmos Ids, resultados oficiais da fase de grupos e simulações preservados, e `PRAGMA foreign_key_check` vazio

## 2. Dados de carga (gerador + seed)

- [x] 2.1 Em `tools/seed-generator/gerar_seed.py`, emitir `origemMandante`/`origemVisitante` (`{ rotulo, tipo }`) para toda vaga "Venc./Perd. <rótulo>" e validar que todo rótulo referenciado existe e que cada jogo da Segunda Fase alimenta exatamente uma vaga das Oitavas. Regenerar `Data/Seed/jogos.json` e verificar com `git diff` que só os campos de origem foram acrescentados (datas, cidades e confrontos idênticos)
- [x] 2.2 Em `DatabaseSeeder`, acrescentar `OrigemSeed` ao `JogoSeed`, ler `jogos.json` uma vez e restringir `SeedJogosAsync` (tabela vazia) à fase de Grupos. Criar `SeedJogosFasesFinaisAsync`, que insere os jogos ausentes de Quartas, Semifinal, TerceiroLugar e Final, sem vínculos. Verificar que o banco novo continua com 104 jogos e que `Id == Numero` para todos (teste de seed)
- [x] 2.3 Implementar `SeedJogosSegundaFase(context, jogos, ct)`: insere os jogos `SegundaFase` ausentes por `Numero` e gera erro se um `Numero` existente tiver outra fase ou outro rótulo. Verificar com testes: 16 jogos; "Segundafase 9" = BRA x JPN em 29/06 14:00 (Brasília) no NRG Stadium/Houston; todos sem placar; banco sem "Segundafase 3" recebe o jogo de volta sem alterar os demais
- [x] 2.4 Implementar `SeedJogosOitavas(context, jogos, ct)`: insere os jogos `Oitavas` ausentes e grava os vínculos de origem ainda não gravados, resolvendo o rótulo para o Id. Verificar com testes:
  - 8 jogos sem seleção;
  - "Oitavas 6" em 05/07 21:00 no Estádio Azteca, com origens "Segundafase 11"/"Segundafase 12" (Vencedor);
  - 16 vagas vinculadas a 16 jogos distintos da Segunda Fase;
  - quartas e fases seguintes sem vínculo;
  - rótulo de origem inexistente interrompe a carga com erro que cita o rótulo
- [x] 2.5 Chamar, em `SeedAsync`, em todo início e dentro da transação, na ordem Grupos → SegundaFase → Oitavas → fases finais, cada etapa com o seu `SaveChanges` e log. Verificar com testes: (a) segundo início não insere nem altera nenhum jogo; (b) banco com os 104 jogos sem vínculos, com resultado de grupo e simulação gravados, recebe os vínculos e mantém o resultado e a simulação

## 3. Chaveamento (regras puras)

- [x] 3.1 Criar `Services/MataMata/RegraVencedor.cs` (gols → pênaltis → nenhum; devolve o lado vencedor). Verificar com testes unitários: 2x1, 1x1 com pênaltis 4x5, sem resultado
- [x] 3.2 Criar `Services/MataMata/ResolvedorChaveamento.cs` (entrada `JogoChave`, saída com os participantes resolvidos, a descrição da vaga indefinida e o vencedor/perdedor; resolução recursiva com memória e erro em ciclo). Verificar com testes unitários: vaga de vencedor, vaga de perdedor, origem sem resultado, encadeamento em dois níveis e ciclo detectado

## 4. Serviço do mata-mata

- [x] 4.1 Criar os DTOs `JogoMataMataDto`/`DiaJogosMataMataDto` em `Models/Dtos` (reutilizando `JogoResumoDto`) e `IMataMataService.ObterFaseAsync(Fase)`, que carrega os jogos eliminatórios em uma consulta, resolve e agrupa por dia em Brasília. Verificar com testes em `BancoDeTeste`: Segunda Fase com 16 jogos em ordem cronológica; "Oitavas 5" com mandante "Venc. Segundafase 9" e, depois de gravar BRA 2x0 JPN **diretamente no contexto do teste**, com mandante BRA
- [x] 4.2 Criar `MensagensMataMata` (constantes com ponto final) e implementar `SalvarResultadoAsync(jogoId, golsM, golsV, penM, penV)` com as validações e mensagens exatas do spec: 0–30, gols de um lado só, empate exige pênaltis, pênaltis de um lado só, pênaltis empatados, pênaltis sem empate, confronto indefinido, fase fora de `FasesComRegistro`. Verificar com um teste por cenário de "Registro de resultado de jogo eliminatório"
- [x] 4.3 Implementar a propagação (D5) com `MataMataGravacaoLock` singleton e transação: limpar gols e pênaltis dos dependentes cujo par de participantes mudou, até estabilizar. Verificar com testes:
  - vencedor alterado limpa "Oitavas 5";
  - placar alterado com o mesmo vencedor mantém "Oitavas 5";
  - remoção do resultado de origem limpa "Oitavas 5";
  - `SimulacaoJogos` fica inalterada;
  - falha no `SaveChanges` (interceptor de teste que lança exceção) não altera nem o jogo nem os dependentes
- [x] 4.4 Registrar `IMataMataService` e `MataMataGravacaoLock` em `ServiceCollectionExtensions` e criar `MataMataServiceFalhaSimulada`, ativado por `Testes:FalhaGravacaoMataMata=true` (desligado por padrão). Verificar que a aplicação inicia (`dotnet run`) sem erro de DI, com e sem o interruptor

## 5. Interface

- [x] 5.1 Estender `Components/Shared/JogoCard.razor` com os parâmetros opcionais `Placar`, `SeloClasse`, `LadoVencedor` e `ChildContent`, mantendo os padrões atuais, e criar `badge-done` em `wwwroot/css/portal.css` com as cores de `../prototipo/css/site.css`. Verificar no navegador que `/jogos` e a Landing Page (`/`) ficam visualmente iguais
- [x] 5.2 Criar `Components/Pages/MataMata/JogoMataMataEditor.razor` (gols, pênaltis só no empate, Salvar/Limpar/Cancelar, mensagens de `MensagensMataMata`, aviso de remoção em cascata). Verificar no navegador cada mensagem de validação
- [x] 5.3 Criar `Components/Pages/MataMata/FaseMataMataPagina.razor`:
  - header com o resumo calculado dos jogos;
  - `pc-day-group` + `JogosDataHeader`;
  - cards com selo "Agendado" (`badge-next`) ou "Encerrado" (`badge-done`), placar, linha de pênaltis e vencedor destacado;
  - botão "Informar resultado" só quando `Editavel`, com um editor aberto por vez;
  - recarga após salvar.

  Verificar no navegador comparando com `../prototipo/jogos.html`, e verificar a mensagem "Não foi possível salvar o resultado. Tente novamente." com `Testes__FalhaGravacaoMataMata=true`, mantendo o placar anterior
- [x] 5.4 Criar `Components/Pages/Fase2.razor` (`/fase2`, "Segunda Fase — PortalCopa26") e `Components/Pages/Oitavas.razor` (`/oitavas`, "Oitavas de Final — PortalCopa26"). Verificar no navegador:
  - `/fase2` mostra "16 partidas · 28 de junho a 3 de julho de 2026 · horários de Brasília" e "Segundafase 9" como Brasil x Japão, 14:00, NRG Stadium · Houston;
  - `/oitavas` mostra "8 partidas · 4 a 7 de julho de 2026 · horários de Brasília", com as vagas "Venc. Segundafase N" e sem botão de edição
- [x] 5.5 Acrescentar `("fase2", "Fase2")` e `("oitavas", "Oitavas")` a `PortalNavbar.Itens`, depois de Grupos. Verificar no navegador a ordem Home, Jogos, Grupos, Fase2, Oitavas, Seleções, Ranking, Simulador, o destaque do link ativo em `/oitavas` e o menu recolhido em tela estreita

## 6. Verificação integrada

- [x] 6.1 Rodar `dotnet test` completo e confirmar que todos os testes passam
- [x] 6.2 Fluxo ponta a ponta no navegador, com a aplicação apontando para uma **cópia** do banco (`ConnectionStrings__PortalCopa`):
  1. em `/fase2`, gravar Brasil 1x1 Japão com pênaltis 4x5 → em `/oitavas`, "Oitavas 5" mostra o Japão;
  2. definir "Segundafase 10" e gravar um resultado em "Oitavas 5";
  3. voltar a `/fase2` e mudar para Brasil 2x0 → "Oitavas 5" mostra o Brasil, sem resultado.

  Confirmar que o banco real não foi alterado

## 7. Placar de pênaltis possível (revisão pelas regras FIFA)

- [x] 7.1 Criar `Services/MataMata/RegraPenaltis.cs` com `Possivel(int a, int b)` (design, D2): V ≤ 4 ⇒ V − P ≤ 3; V = 5 ⇒ P ∈ {3, 4}; V ≥ 6 ⇒ V − P = 1. Verificar com testes unitários que comparam a regra a uma enumeração das disputas (até 5 cobranças alternadas, fim antecipado, morte súbita) para todo par de 0 a 30, e com os casos 4x0, 5x2 e 7x5 (inválidos) e 3x0, 4x1, 5x3, 5x4 e 8x7 (válidos, nos dois sentidos)
- [x] 7.2 Acrescentar a `MensagensMataMata` a constante "Placar de pênaltis impossível em uma disputa oficial." e aplicar `RegraPenaltis` em `SalvarResultadoAsync`, depois das validações de faixa e de pênaltis empatados. Verificar com testes do serviço: os cenários "Placar de pênaltis impossível é rejeitado" (nada é gravado) e "Placares de pênaltis possíveis são aceitos"
- [x] 7.3 Aplicar a mesma regra e a mesma mensagem em `JogoMataMataEditor.razor`. Verificar no navegador, numa cópia do banco, que França 1 x 1 Suécia com 4 x 0 nos pênaltis exibe a mensagem e não grava, e que 5 x 4 grava
- [x] 7.4 Rodar `dotnet test` completo e confirmar que todos os testes passam
- [x] 7.5 Atualizar `docs/RegrasCopa2026.md` ("Registro de Resultados do Mata-Mata") com a regra do placar possível e a nova mensagem

## Workflow follow-up

- Observação: Fase2 e Oitavas não estão em "Capacidades Principais" do `CLAUDE.md`. Cabe ao desenvolvedor decidir se atualiza o documento.
- Arquivar a change depois da revisão.
