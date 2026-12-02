# Design

## Context

Motivação em `proposal.md`. Estado atual relevante:

- `Data/Seed/jogos.json` já tem os 104 jogos, gerados por `tools/seed-generator/gerar_seed.py` a partir de `./fontes`. Os jogos 73–88 são da Segunda Fase, com as seleções das fontes. Os jogos 89–96 são das Oitavas, com `DescricaoMandante`/`DescricaoVisitante` = "Venc. Segundafase N" e sem seleções. Os horários das fontes são de Brasília e o JSON guarda UTC (Brasília + 3h).
- `DatabaseSeeder.SeedJogosAsync` só roda com a tabela `Jogos` vazia. Os bancos existentes já têm os 104 jogos e, possivelmente, resultados oficiais da fase de grupos.
- `Jogo` tem `GolsMandante`/`GolsVisitante` (resultado oficial), `Rotulo` (ex.: "Segundafase 9") e `Numero` único. Não tem como ligar uma vaga a outro jogo, nem pênaltis.
- `GrupoService.SalvarResultadoAsync` é o modelo de gravação de resultado oficial: valida 0–30 por `PlacarRegras` e grava com `ExecuteUpdateAsync`. `JogoGrupoEditor.razor` é o modelo de editor (Salvar/Limpar/Cancelar).
- O layout do protótipo `../prototipo/jogos.html` já está implementado em `Components/Shared/JogoCard.razor` (+ `.razor.css`), `JogosDataHeader.razor` e nas classes `pc-page`, `pc-day-group` e `pc-game-list` de `wwwroot/css/portal.css`.
- `docs/EstruturaDados.md`: classificações não são persistidas, são calculadas. Os cálculos ficam em serviços.
- `docs/RegrasCopa2026.md` (seções "Mata-Mata" a "Resultados Oficiais e Simulações no Mata-Mata") é a base de regras desta change: chaveamento por referência ao jogo de origem, prorrogação somada aos gols, pênaltis, registro, propagação e isolamento das simulações. As regras foram conferidas com o regulamento da FIFA para 2026.
- **Numeração:** o `Numero` do seed (73–104) segue a ordem cronológica dos jogos nas fontes, e o `Rotulo` ("Segundafase N", "Oitavas N") segue os arquivos de `./fontes`. Nenhum dos dois é a numeração oficial da FIFA. Exemplo: Brasil x Japão é o `Numero` 74 no seed, mas é um jogo de 1º do Grupo C, que a FIFA numera como jogo 76. Telas e mensagens usam o `Rotulo`. Nenhuma regra desta change depende do número FIFA.

## Goals / Non-Goals

**Goals:**
- Um único mecanismo de chaveamento, sem regra específica de fase, que as próximas changes (quartas, semifinais, 3º lugar, final) usem só gravando vínculos de origem.
- O vencedor nunca é gravado: ele sai do resultado oficial a cada consulta.
- Migration segura para bancos com resultados e simulações (ver Risks: no SQLite ela recria a tabela `Jogos`).

**Non-Goals:**
- Vincular as vagas das quartas, semifinais, 3º lugar e final. O gerador já grava as origens no JSON, mas o seeder desta change só aplica as das Oitavas.
- Resolver confrontos na página Jogos ou na Landing Page. Elas continuam exibindo a descrição da vaga.
- Simular o mata-mata (`SimulacaoJogo` não muda).
- Montar a Segunda Fase a partir de uma classificação (vagas FIFA 73–88 e Anexo C, com as 495 combinações dos terceiros colocados). Nos resultados oficiais, os confrontos já vêm resolvidos de `copa2026_Jogos_Segunda_fase.txt`. A montagem fica para o futuro simulador de mata-mata.
- Cartões e suspensões. O portal não registra cartões. A regra está em `RegrasCopa2026.md` só como informação.
- Critérios de desempate da fase de grupos. O regulamento FIFA 2026 aplica o confronto direto antes do saldo geral, mas o RN-01 de `./fontes` e `RegrasCopa2026.md` usam o saldo geral primeiro. A divergência fica pendente de decisão, fora desta change.
- **Dívida registrada:** `/jogos` e a Landing Page continuarão mostrando "— : —" e "Venc. Segundafase N" mesmo com vencedor definido. `RegrasCopa2026.md` pede que a página Jogos exiba os resultados oficiais; isso fica para uma change própria, que pode reutilizar `IMataMataService`.

## Decisions

### D1. Vínculo de origem como colunas no próprio `Jogo`
Novos campos em `Jogo`:
- `JogoOrigemMandanteId`, `JogoOrigemVisitanteId` (`int?`, auto-relacionamento, `DeleteBehavior.Restrict`);
- `TipoVagaMandante`, `TipoVagaVisitante` (`TipoVaga?`, novo enum `{ Vencedor, Perdedor }`, gravado como string, como `Fase`).

`DescricaoMandante`/`DescricaoVisitante` continuam valendo como texto da vaga indefinida.

Invariantes garantidos por check constraints em `JogoConfiguration` (entram na migration), para cada lado:
- `JogoOrigem*Id` e `TipoVaga*` ambos nulos ou ambos preenchidos;
- `JogoOrigem*Id` preenchido ⇒ `Selecao*Id` nulo.

- *Alternativa: tabela `VagaJogo` (jogo, lado, origem, tipo).* Rejeitada: todo jogo tem exatamente dois lados, e a tabela só traria joins e um índice composto a mais.
- *Alternativa: interpretar a descrição "Venc. Segundafase 1" em tempo de execução.* Rejeitada: acopla regra a texto livre e não tem integridade referencial.
- O tipo `Perdedor` entra agora, com custo zero, para que a disputa do 3º lugar não exija outra migration.

### D2. Pênaltis em campos próprios; prorrogação somada aos gols
Novos campos `PenaltisMandante`/`PenaltisVisitante` (`int?`). `GolsMandante`/`GolsVisitante` passam a ser o placar final, com a prorrogação incluída. Para decidir o vencedor, basta saber se houve pênaltis e o resultado deles. Não há flag de prorrogação, porque nenhuma tela ou regra desta change precisa distinguir vitória no tempo normal de vitória na prorrogação (o que pode ser acrescentado depois sem mudar a regra do vencedor).

A disputa de pênaltis segue o formato oficial: até 5 cobranças alternadas por seleção, com fim antecipado e morte súbita depois. Só alguns placares são possíveis nesse formato. Sendo V os pênaltis do vencedor e P os do perdedor, são válidos: V ≤ 4 com V − P ≤ 3; V = 5 com P ∈ {3, 4}; V ≥ 6 com V − P = 1. A regra fica em `RegraPenaltis.Possivel(int a, int b)`, uma função pura em `Services/MataMata`, usada pelo serviço e pelo editor. A faixa de 0 a 30 continua valendo e é verificada antes. Para chegar a essa regra, as disputas foram enumeradas simulando cada cobrança.

### D3. Resolução do chaveamento em um componente puro
Novo `Services/MataMata/ResolvedorChaveamento.cs` (estático, sem EF):
- entrada: lista de `JogoChave` (Id, seleções gravadas, origem e tipo de cada lado, gols, pênaltis);
- saída: para cada jogo, o participante resolvido de cada lado (seleção ou indefinido + descrição), o vencedor e o perdedor;
- algoritmo: resolução recursiva com memória por Id; um ciclo de origens gera `InvalidOperationException`.

As regras de vencedor (D2) ficam em `RegraVencedor`, função pura (gols → pênaltis → nenhum). Como os 32 jogos eliminatórios cabem em memória, o serviço carrega todos com uma consulta e resolve em memória. Isso cumpre o requisito de encadeamento em qualquer profundidade sem nenhum `switch` por fase.

- *Alternativa: gravar a seleção resolvida nas Oitavas a cada resultado.* Rejeitada pelo pedido ("não copiar seleções") e por `EstruturaDados.md` (nada derivado persistido). Também abriria a possibilidade de inconsistência entre fases.

### D4. `IMataMataService` / `MataMataService`
- `ObterFaseAsync(Fase fase)`: retorna os jogos da fase agrupados por dia (Brasília), já resolvidos (`DiaJogosMataMataDto` → `JogoMataMataDto`).
- `SalvarResultadoAsync(int jogoId, int? golsM, int? golsV, int? penM, int? penV)`: aplica as validações do spec `chaveamento-mata-mata`, com as mensagens exatas como `ArgumentException`. Jogo inexistente ou fora de `FasesComRegistro` lança `KeyNotFoundException`. Confronto indefinido lança `InvalidOperationException("O confronto ainda não está definido.")`.
- **Mensagens:** as mensagens do serviço terminam com ponto final, como em `GrupoService` ("Informe de 0 a 30.", "Informe os gols das duas seleções."). Elas ficam em constantes de `MensagensMataMata`, usadas pelo serviço e pelo editor, para que tela e serviço exibam o mesmo texto.
- `FasesComRegistro = { SegundaFase, Oitavas }` é a única lista de fases do serviço. Ela delimita o escopo desta change, e as próximas changes só acrescentam fases a ela.
- `JogoMataMataDto` reutiliza `JogoResumoDto` (para o card) e acrescenta Id, gols, pênaltis, o lado vencedor e `Editavel` (as duas seleções definidas).

### D5. Propagação: limpar dependentes quando o confronto muda
Em `SalvarResultadoAsync`, dentro de uma transação e de um `MataMataGravacaoLock` singleton (mesmo padrão de `SimulacaoGravacaoLock`):
1. carrega os jogos eliminatórios com tracking e resolve o chaveamento ("antes");
2. aplica o novo resultado ao jogo;
3. repete até não haver mudança: resolve de novo e limpa gols e pênaltis de todo jogo com resultado cujo par de participantes mudou em relação ao "antes";
4. `SaveChanges` + commit.

Comparar os participantes, e não os placares, garante que só mudanças de vencedor propaguem: um novo placar com o mesmo vencedor não altera nada a jusante. A falha em qualquer passo desfaz a transação inteira.

- *Alternativa: manter o resultado das Oitavas mesmo com outro confronto.* Rejeitada: o placar ficaria atribuído a seleções que não jogaram aquela partida.
- *Alternativa: bloquear a alteração enquanto houver resultado a jusante.* Rejeitada: fica mais difícil corrigir um resultado digitado errado. A remoção em cascata está documentada no spec.

### D6. Seed: métodos por fase, que rodam em todo início
- O gerador passa a emitir, para cada vaga "Venc./Perd. <rótulo>", o campo `origemMandante`/`origemVisitante` = `{ "rotulo": "...", "tipo": "Vencedor|Perdedor" }`. Ele também passa a validar que todo rótulo referenciado existe e que, nas Oitavas, cada jogo da Segunda Fase alimenta exatamente uma vaga. Ao regenerar `jogos.json`, o diff só pode acrescentar esses campos.
- `DatabaseSeeder.SeedAsync` lê `jogos.json` uma vez e executa, nesta ordem, cada etapa com o seu próprio `SaveChanges` (para que os Ids sigam o `Numero`, 1 a 104, como nos bancos antigos):
  - `SeedJogosAsync` (só com a tabela vazia) insere os jogos da fase de **Grupos** (1–72);
  - `SeedJogosSegundaFase(context, jogos, ct)` insere os jogos `SegundaFase` ausentes por `Numero` (73–88). Um jogo existente com o mesmo `Numero` e outra `Fase`/`Rotulo` gera erro. Jogos existentes nunca são sobrescritos;
  - `SeedJogosOitavas(context, jogos, ct)` faz o mesmo para `Oitavas` (89–96) e, em seguida, grava `JogoOrigem*Id`/`TipoVaga*` nas vagas ainda sem vínculo, resolvendo o rótulo de origem para o Id. Um rótulo não encontrado gera erro com o rótulo;
  - `SeedJogosFasesFinaisAsync` insere os jogos ausentes de Quartas, Semifinal, TerceiroLugar e Final (97–104), sem vínculos (fora do escopo).
- As etapas de mata-mata rodam em todo início, dentro da transação do seed. Em banco novo, criam os 32 jogos. Em banco antigo, só gravam os 16 vínculos. Nas execuções seguintes, não fazem nada e registram isso em log, como `CompletarElencosAsync`. A spec `seed-data` ("Carga idempotente") lista a inserção de jogos do mata-mata ausentes como alteração permitida.

### D7. Interface
- Páginas finas `Components/Pages/Fase2.razor` (`@page "/fase2"`) e `Components/Pages/Oitavas.razor` (`@page "/oitavas"`), no mesmo nível de `Jogos.razor`, como pedido. As duas apenas renderizam `Components/Pages/MataMata/FaseMataMataPagina.razor`, passando `Fase` e o título.
- `FaseMataMataPagina` segue a estrutura de `Jogos.razor`: `pc-page-header`, resumo "N partidas · período · horários de Brasília", `pc-day-group` com `JogosDataHeader` e `pc-game-list`.
- **Reutilização do card:** `Components/Shared/JogoCard.razor` ganha três parâmetros opcionais, compatíveis com os usos atuais:
  - `Placar` (padrão "— : —");
  - `LadoVencedor` (destaque visual + texto "Classificado" para leitores de tela);
  - `ChildContent`, renderizado abaixo do meta (linha "Pênaltis x : y" e botão "Informar resultado").

  Os usos atuais (Jogos e Landing Page) não passam esses parâmetros e não mudam.
- **Selo fiel ao protótipo:** o protótipo usa `badge-next` para "Agendado" e `badge-done` para "Encerrado". `JogoCard` ganha o parâmetro opcional `SeloClasse` (padrão `badge-next`), e `badge-done` é criado em `wwwroot/css/portal.css`, com as cores de `../prototipo/css/site.css`.
- `MataMata/JogoMataMataEditor.razor`, baseado em `JogoGrupoEditor`: quatro campos, e os pênaltis só aparecem quando os gols são iguais e preenchidos. A validação na tela repete as regras do serviço, e o serviço continua sendo a fonte de verdade. O editor substitui o card enquanto está aberto, e um só fica aberto por vez.
- **Falha simulada:** como em Grupos, `Testes:FalhaGravacaoMataMata=true` registra `MataMataServiceFalhaSimulada`, um decorator que faz toda gravação falhar. Ele permite verificar no navegador a mensagem "Não foi possível salvar o resultado. Tente novamente." e fica desligado por padrão.
- Depois de salvar, a página recarrega `ObterFaseAsync`. Como `/oitavas` sempre resolve na carga, a navegação entre as páginas já mostra o estado atual.
- `PortalNavbar.Itens` ganha `("fase2", "Fase2")` e `("oitavas", "Oitavas")` depois de Grupos. O rodapé não muda.

## Risks / Trade-offs

- [Migration sobre banco com dados] → As colunas novas são anuláveis, mas o SQLite não adiciona FKs nem check constraints com `ALTER TABLE`, então o EF Core **recria a tabela `Jogos`** (tabela temporária, cópia, troca de nome). `SimulacaoJogos` referencia `Jogos`, então a migration roda numa cópia do banco antes (tarefa 1.3), que confere a contagem de jogos, a preservação dos Ids, os resultados oficiais e a integridade das FKs de `SimulacaoJogos` (`PRAGMA foreign_key_check`). Os vínculos são gravados pelo seed (D6), não pela migration.
- [Remoção em cascata surpreende o usuário] → O comportamento está no spec. O editor avisa abaixo dos botões: "Alterar o vencedor remove os resultados das fases seguintes que dependem deste jogo."
- [Mudança no `JogoCard` compartilhado afetar Jogos/Landing] → Parâmetros opcionais com o padrão atual. A tarefa de verificação inclui abrir `/jogos` e `/`.
- [Dados das fontes com nomes de cidade diferentes dos estádios ("Seattle Field", "Azteca", "Vancouver Place", "Nova Jersey", "Santa Clara")] → O mapeamento já existe no gerador e produziu as cidades atuais de `jogos.json`. Os testes de seed fixam os estádios dos 24 jogos para detectar regressões.
- [Concorrência entre abas] → Lock singleton + transação. É suficiente para uma instância única, que é o cenário do portal.

## Migration Plan

1. Migration `AdicionarChaveamentoMataMata`: adiciona `JogoOrigemMandanteId`, `JogoOrigemVisitanteId`, `TipoVagaMandante`, `TipoVagaVisitante`, `PenaltisMandante`, `PenaltisVisitante` e os índices/FKs.
2. No início seguinte, `MigrateAsync` aplica a migration e o seed grava os vínculos das Oitavas.
3. Rollback: reverter a migration remove os vínculos e os pênaltis (a tabela `Jogos` é recriada de novo). `GolsMandante`/`GolsVisitante` do mata-mata **continuam** no banco, o que pode deixar empates sem vencedor (ex.: 1x1 sem pênaltis). Antes de reverter, limpar os gols dos jogos eliminatórios: `UPDATE Jogos SET GolsMandante = NULL, GolsVisitante = NULL WHERE Fase <> 'Grupos'`. Os resultados da fase de grupos e as simulações não são tocados.
