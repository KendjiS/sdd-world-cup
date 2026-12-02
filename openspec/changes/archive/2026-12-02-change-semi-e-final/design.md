# Design

## Context

Motivação em `proposal.md`. Estado atual relevante:

- O esquema já tem o que o chaveamento precisa: origens e tipo de vaga (`Vencedor`/`Perdedor`), pênaltis e as check constraints da migration `AdicionarChaveamentoMataMata`. Não há migration.
- `Data/Seed/jogos.json` já traz `origemMandante`/`origemVisitante` para "Terceiro lugar" (`Perdedor` de "Semifinal 1"/"Semifinal 2") e "Final" (`Vencedor`). O seeder só não chama `VincularOrigensAsync` para essas duas fases. As descrições gravadas são "Perd. Semifinal N" e "Venc. Semifinal N", como nas fontes.
- `ResolvedorChaveamento` já trata `TipoVaga.Perdedor` (`JogoResolvido.PerdedorId`). `MataMataService.SalvarResultadoAsync` já limpa, em cascata, todo jogo eliminatório cujo par de participantes mudou, incluindo os de fases sem registro liberado.
- `MataMataService.FasesComRegistro` contém Segunda Fase até Semifinal. `ObterFaseAsync(fase)` devolve os jogos de uma fase, agrupados por dia, como `JogoMataMataDto` (já com `LadoVencedor` e `Editavel`).
- `FaseMataMataPagina.razor` atende uma fase por página. `JogoCard` (Shared) e `JogoMataMataEditor` são reutilizáveis, mas `JogoCard` fixa o selo do vencedor em "Classificado".
- `BandeiraSelecao` tem os tamanhos xs, sm, md e lg. `LogoCopa`/`onerror` mostram o padrão de imagem da FIFA que se esconde quando falha.
- Testes que hoje fixam o 3º lugar e a Final sem vínculo e sem registro: `MataMataSeedTests.TerceiroLugarEFinal_SemVinculo`, `MataMataServiceTests.FaseForaDoRegistro_Rejeitada` (InlineData "Terceiro lugar"/"Final") e `ChaveamentoModeloTests.TipoSemVinculoERejeitado` (UPDATE em `Rotulo = 'Final'`).
- O gerador `tools/seed-generator/gerar_seed.py` lê `<prototipo>/fontes`. `./fontes` é a cópia oficial do repositório.

## Goals / Non-Goals

**Goals:**
- Uma página com dois jogos e o painel do campeão, montada com os componentes do mata-mata que já existem.
- Vínculos e registro do 3º lugar e da Final só por configuração (lista de fases e chamadas do seeder), sem tocar no resolvedor, na validação ou na cascata.
- Campeão e títulos calculados em memória, sem gravar nada.

**Non-Goals:**
- Placar da prorrogação separado (decisão do usuário: campo único "Gols (com prorrogação)").
- Mostrar o campeão em outras páginas (Home, Jogos).
- Confetes em JavaScript ou com biblioteca externa.

## Decisions

### D1. Registro: acrescentar `TerceiroLugar` e `Final` a `FasesComRegistro`
É a única mudança no `MataMataService`. A validação (`MensagensMataMata`, `RegraPenaltis`), o confronto indefinido e a cascata ficam iguais. Com isso, nenhuma fase eliminatória fica sem registro, e o `KeyNotFoundException` passa a valer só para jogos da fase de grupos ou inexistentes. O comentário de `FasesComRegistro` é atualizado.
*Alternativa*: um serviço próprio para gravar a Final. Foi descartada porque duplicaria a transação, o lock e a cascata.

### D2. Vínculos: duas chamadas a `VincularOrigensAsync` em `SeedAsync`
Logo depois das chamadas das Quartas e das Semifinais: `VincularOrigensAsync(context, jogos, Fase.TerceiroLugar, ..., ct)` e `(..., Fase.Final, ..., ct)`. O log hoje é "Seed vínculos das {Descricao}", o que daria "das Terceiro lugar" e "das Final". Por isso, o texto do log passa a "Seed vínculos ({Descricao})", e as descrições ficam "Oitavas", "Quartas", "Semifinais", "Terceiro lugar" e "Final". O método já é idempotente (só preenche vagas com origem nula), já registra no log e já interrompe a carga diante de um rótulo inexistente. `jogos.json` não muda. O comentário de `SeedJogosFasesFinaisAsync` passa a dizer que todas as fases finais recebem vínculos.

### D3. Serviço da página: `IFinalCopaService` / `FinalCopaService`
O CLAUDE.md pede um serviço por capacidade. O serviço novo compõe o que já existe, sem acessar `DbContext`:

```text
FinalCopaDto(JogoMataMataDto TerceiroLugar, JogoMataMataDto Final, CampeaoDto? Campeao)
CampeaoDto(string Nome, string CodigoFifa, int TitulosMundiais)   // títulos já incluem 2026
```

- `ObterAsync()` chama `IMataMataService.ObterFaseAsync(Fase.TerceiroLugar)` e `ObterFaseAsync(Fase.Final)` e pega o único jogo de cada fase. Se não houver exatamente um, lança `InvalidOperationException`, porque isso indica dado corrompido e não deve ser mascarado.
- O campeão é o lado indicado por `JogoMataMataDto.LadoVencedor` da Final, lido em `Resumo.Mandante` ou em `Resumo.Visitante`. Os títulos vêm de `TitulosMundiais.Anteriores(codigoFifa) + 1`.
- A gravação continua em `IMataMataService.SalvarResultadoAsync`, chamada direto pela página, como em `FaseMataMataPagina`.

Registro no DI: `AddScoped<IFinalCopaService, FinalCopaService>()`. Ele usa o `IMataMataService` registrado, então o interruptor `Testes:FalhaGravacaoMataMata` também vale aqui.
*Alternativa*: um `ObterJogosAsync(params Fase[])` no `MataMataService`, para uma consulta só. Foi descartada porque alteraria a interface existente para economizar uma leitura de cerca de 32 linhas.

### D4. Títulos mundiais: arquivo de fontes → JSON de seed → catálogo em memória
- Fonte: `./fontes/copa2026_titulos_mundiais.txt`, copiada para `../prototipo/fontes/`, de onde o gerador lê. Uma linha por campeã, no formato `Nome (COD): N - ano, ano, ...`:

```text
Brasil (BRA): 5 - 1958, 1962, 1970, 1994, 2002
Alemanha (GER): 4 - 1954, 1974, 1990, 2014
Itália (ITA): 4 - 1934, 1938, 1982, 2006
Argentina (ARG): 3 - 1978, 1986, 2022
França (FRA): 2 - 1998, 2018
Uruguai (URU): 2 - 1930, 1950
Inglaterra (ENG): 1 - 1966
Espanha (ESP): 1 - 2010
```

- O gerador ganha `ler_titulos(fontes)`, que confere quantidade = número de anos, 22 anos distintos entre 1930 e 2022 e códigos de três letras, e grava `Data/Seed/titulos_mundiais.json` (`[{ "codigoFifa", "titulos", "anos" }]`). A Itália não está entre os participantes de 2026 e fica no arquivo, porque o dado é histórico. O gerador não exige que a seleção seja participante.
- `Services/TitulosMundiais.cs` é um singleton que lê o JSON uma vez (mesma pasta `Data/Seed` usada pelo seeder, já copiada pelo `.csproj`). Ele expõe `int Anteriores(string codigoFifa)`, com 0 para código ausente, e `IReadOnlyDictionary<string, IReadOnlyList<int>> AnosPorSelecao`, usado nos testes de total (22 anos distintos). O construtor aceita a pasta para os testes.
- Para que um arquivo ausente apareça já no início, e não só no primeiro acesso a `/final`, o singleton é resolvido em `Program.cs`, logo depois de `app.Build()` e antes de `app.Run()`, ao lado da inicialização do banco. Sem o arquivo, a aplicação não sobe e o erro cita o caminho esperado.
*Alternativas*: tabela nova, proibida pela restrição; constante no código, que contraria a regra de dados só a partir de `./fontes`; ler o `.txt` em tempo de execução, que não funciona porque `./fontes` não é publicado com a aplicação.

### D5. Componentes da página
```text
Components/Pages/Final/FinalPagina.razor      @page "/final", InteractiveServer; carga, edição, gravação, recarga, erros
Components/Pages/Final/JogoFinalSecao.razor   título da seção + foto do estádio + JogoCard ou JogoMataMataEditor
Components/Pages/Final/CampeaoPainel.razor    painel dourado + confetes
(+ .razor.css isolados)
```

Não existe `Components/Pages/Final.razor`. Um componente `Final` ao lado da pasta `Final/` geraria um tipo e um namespace com o mesmo nome completo (`PortalCopa26.Components.Pages.Final`), o que dá o erro CS0101. Por isso, o `@page` fica dentro da pasta, como em `Grupos/GruposPagina.razor` e `Ranking/RankingPagina.razor`.

- `FinalPagina` repete o fluxo de `FaseMataMataPagina`: carga só no circuito interativo, um jogo em edição por vez, `gravando`, `erroGravacao` com `MensagensMataMata.FalhaGravacao` e recarga completa (`IFinalCopaService.ObterAsync`) depois de salvar. O cabeçalho usa `pc-page`/`pc-page-header` e o resumo "2 partidas · 18 a 19 de julho de 2026 · horários de Brasília", calculado das datas dos dois jogos com `FormatoPtBr`, como em `FaseMataMataPagina.Resumo()`. Para não duplicar código, essa lógica vira um método estático compartilhado, `ResumoFase.Texto(IReadOnlyList<DateOnly> datasDosJogos)`, em `Components/Pages/MataMata/`. Ele recebe uma data (Brasília) por jogo, com repetições, para contar as partidas, e devolve "Horários de Brasília" para uma lista vazia. `FaseMataMataPagina` passa a usá-lo. A saída das páginas existentes não muda, e a função pura ganha teste unitário.
- Ordem: painel do campeão no topo, quando existir; depois "Disputa do 3º Lugar" e "Final". Isso segue a ordem cronológica dos jogos, com o resultado mais importante em evidência.
- `JogoFinalSecao` recebe `Titulo`, `FotoUrl`, `JogoMataMataDto`, `RotuloVencedor`, o estado de edição e os callbacks. A foto é um `<img loading="lazy" alt="Estádio · Cidade" onerror="this.style.display='none'">` em um `card` do Bootstrap. Com `FotoUrl` nula ou vazia, o `<img>` não é renderizado.
- `CampeaoPainel` recebe `CampeaoDto`. Ele mostra a taça (🏆 em `aria-hidden`, com o texto "Campeão da Copa do Mundo FIFA 2026" ao lado), `BandeiraSelecao Tamanho="lg"` aumentada pelo CSS isolado do painel com `::deep .bandeira` (cobre tanto o `<img>` quanto o `<span class="bandeira-fallback">`, cuja fonte também cresce), o nome em `display-4` e "N título(s) mundial(is)". O fundo usa um gradiente dourado com as cores do tema (`--gold`) e texto escuro para manter o contraste.

### D6. `JogoCard`: parâmetro `RotuloVencedor`
É um parâmetro opcional (`string RotuloVencedor = "Classificado"`) que substitui o texto fixo do selo. A página Final passa "Campeão" e "3º lugar". As demais páginas não mudam.
*Alternativa*: um card próprio para a Final. Foi descartada porque duplicaria o layout do protótipo.

### D7. Confetes opcionais, só em CSS
O pedido trata os confetes como opcionais. Eles são implementados, mas nada no painel depende deles.
São cerca de 24 `<span>` gerados por um laço no `CampeaoPainel`, com cor, posição e atraso definidos por `nth-child`. A animação `@keyframes` cai dentro do painel (`overflow: hidden`, `pointer-events: none`, `aria-hidden="true"`). Ela roda por um tempo finito (3 ciclos) para não distrair. Com `@media (prefers-reduced-motion: reduce)`, os confetes ficam ocultos (`display: none`). Sem JSInterop nem dependência nova.

### D8. Fotos dos estádios
As URLs da FIFA (3º lugar e Final) ficam como constantes em `FinalPagina`, porque são conteúdo de apresentação e não dado do torneio. As URLs que chegaram no pedido estavam cortadas:

```text
3º lugar (Hard Rock Stadium): https://digitalhub.fifa.com/transform/de6d7cbc-3a06-4540-8023-900f9b75c6ed/Saudi-Arabia-v-Uruguay-Grand... (incompleta)
Final (MetLife Stadium):      https://digitalhub.fifa.com/transform/931fdcec-f7f8-4301-88c8-74d46568eb6e/FWC-2026-MetLife-Stadium-... (incompleta)
```

Enquanto o usuário não enviar as URLs completas, as constantes ficam nulas e as seções aparecem sem foto, como diz a spec. Isso não trava o apply. A tarefa 4.1 grava as URLs completas aqui e no código quando elas chegarem.

### D9. Navegação
`("final", "Final")` entra em `PortalNavbar.Itens` depois de `("semifinais", "Semifinais")`. Com 11 links, a barra completa a partir de 1200 px precisa ser conferida (tarefa 6.3). Se faltar espaço, o ajuste é no espaçamento ou na fonte dos links em `PortalNavbar.razor.css`, sem mudar o breakpoint exigido pela spec.

### D10. Ajuste dos testes existentes
- `TerceiroLugarEFinal_SemVinculo` passa a se chamar `TerceiroLugarEFinal_VinculadosAsSemifinais` e verifica os tipos `Perdedor`/`Vencedor` e as origens.
- `FaseForaDoRegistro_Rejeitada` perde os InlineData do 3º lugar e da Final. Como `JogoDaFaseDeGrupos_Rejeitado` já cobre a rejeição, o teste é removido, e um teste novo verifica que o 3º lugar e a Final aceitam registro.
- `TipoSemVinculoERejeitado` passa a fazer o UPDATE em `Rotulo = 'Segundafase 1'` (vaga com seleção e sem origem), mantendo o objetivo de checar a constraint.
- `BancoAntigoSemVinculos_RecebeVinculosEPreservaResultadoESimulacao` já apaga todos os vínculos e compara o retrato completo, então passa a cobrir o 3º lugar e a Final sem mudança. O cenário com resultados nas Semifinais estende `BancoComOitavasJogadas_RecebeVinculosDasQuartasESemifinaisSemAlterarResultados`.
- Os testes novos montam o chaveamento com confrontos possíveis pelas fontes: "Semifinal 1" Alemanha x Espanha (Quartas 1 e 2) e "Semifinal 2" Brasil x Argentina (Quartas 3 e 4).

## Risks / Trade-offs

- [Bancos já carregados com resultados nas Semifinais ganham vínculos e passam a mostrar o 3º lugar e a Final resolvidos] → Esse é o comportamento esperado. Os jogos ainda não têm resultado, então nada é limpo.
- [URLs das fotos ainda ausentes] → As seções aparecem sem foto até a tarefa 4.1 ser concluída. O `onerror` evita quebra visual se a URL mudar no futuro.
- [Dado novo em `./fontes` escrito pelo agente] → O arquivo de títulos é validado pelo usuário antes de gerar o JSON (tarefa 1.1) e passa a ser citado em `docs/RegrasCopa2026.md`.
- [`titulos_mundiais.json` ausente na publicação] → O `.csproj` já copia `Data\Seed\*.json`, e o catálogo é resolvido em `Program.cs` antes de `app.Run()` (D4). Sem o arquivo, a aplicação não sobe e o erro cita o caminho, em vez de mostrar 0 título em silêncio.
- [Duas leituras do mata-mata por carga da página] → Volume desprezível (32 jogos). Fica registrado para não otimizar antes da hora.
- [Contraste do texto sobre o dourado] → Texto escuro (`#151f2e`) sobre o dourado, conferido na verificação.

## Migration Plan

Sem migration. Na primeira inicialização desta versão, o seeder grava os 4 vínculos que faltam (terceiro lugar e final) e não altera mais nada. Rollback: voltar a versão. Os vínculos gravados são inofensivos para a versão anterior, que não registra resultados nesses jogos.
