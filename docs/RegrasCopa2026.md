# Regras Copa 2026

## Objetivo

Este documento define as regras de negócio da Copa do Mundo FIFA 2026 utilizadas pelo PortalCopa26.

---

## Estrutura da Competição

* 48 seleções participantes
* 12 grupos (A até L)
* 4 seleções por grupo
* 72 jogos na fase de grupos
* 104 jogos no total

---

## Fase de Grupos

Cada grupo possui 4 seleções.

Cada seleção realiza 3 partidas.

---

## Classificação dos Grupos

A classificação deve ser calculada a partir dos resultados dos jogos.

Pontuação:

* Vitória = 3 pontos
* Empate = 1 ponto
* Derrota = 0 ponto

Exibir:

* Jogos
* Vitórias
* Empates
* Derrotas
* Gols Pró
* Gols Contra
* Saldo de Gols
* Pontos

---

## Critérios de Desempate

Ordem de aplicação:

1. Pontos
2. Saldo de gols
3. Gols marcados
4. Confronto direto
5. Saldo de gols nos confrontos diretos
6. Fair Play
7. Ranking FIFA

Observação:

A primeira versão da aplicação poderá implementar apenas os três primeiros critérios.

---

## Classificação para o Mata-Mata

Classificam-se:

* Os 2 primeiros colocados de cada grupo
* Os 8 melhores terceiros colocados

Total:

* 32 seleções classificadas (12 primeiros, 12 segundos e 8 terceiros)

### Melhores terceiros colocados

Os 12 terceiros colocados são comparados entre si e os 8 melhores avançam. Critérios, em ordem (fonte: `./fontes/Copa2026_Regra_Terceiros_Colocados.txt`, conferidos com o regulamento FIFA):

1. Pontos conquistados
2. Saldo de gols
3. Gols marcados
4. Fair play (pontuação de conduta: cartões amarelos e vermelhos em todos os jogos do grupo)
5. Ranking FIFA

Não há confronto direto entre terceiros colocados, porque eles são de grupos diferentes.

---

## Resultados Oficiais

Os resultados oficiais são a única fonte de verdade para:

- Classificação dos grupos
- Estatísticas oficiais
- Exibição dos resultados na página Jogos
- Definição dos classificados para as fases eliminatórias

---

## Simulações

Os resultados simulados nunca devem alterar:

- Jogos oficiais
- Classificação oficial
- Estatísticas oficiais

As classificações geradas pelo simulador devem utilizar apenas os resultados simulados.

---

## Mata-Mata

Fonte oficial: `./fontes/copa2026_fases.txt`, `./fontes/copa2026_regras_negocio.txt` (RN-03) e os arquivos de jogos de cada fase listados abaixo.

Após a fase de grupos, a competição passa a ser disputada em partidas eliminatórias. Quem perde é eliminado, exceto nas Semifinais, cujo perdedor ainda disputa o Terceiro Lugar.

### Fases Eliminatórias

| Fase | Seleções | Jogos | Rótulo dos jogos | Arquivo oficial |
|---|---|---|---|---|
| Segunda Fase | 32 | 16 | Segundafase 1 a 16 | `copa2026_Jogos_Segunda_fase.txt` |
| Oitavas de Final | 16 | 8 | Oitavas 1 a 8 | `copa2026_jogos_oitavas.txt` |
| Quartas de Final | 8 | 4 | Quartas 1 a 4 | `copa2026_jogos_quartas.txt` |
| Semifinais | 4 | 2 | Semifinal 1 e 2 | `copa2026_jogos_semifinal.txt` |
| Disputa do Terceiro Lugar | 2 | 1 | Terceiro lugar | `copa2026_jogo_terceiro_lugar.txt` |
| Final | 2 | 1 | Final | `copa2026_jogo_final.txt` |

Total do mata-mata: 32 jogos. Somados aos 72 jogos da fase de grupos, o torneio tem 104 jogos.

Nomenclatura FIFA: a Segunda Fase é o *Round of 32* (16-avos de final) e as Oitavas são o *Round of 16*. A FIFA numera os jogos eliminatórios de 73 a 104: Round of 32 = 73 a 88, Oitavas = 89 a 96, Quartas = 97 a 100, Semifinais = 101 e 102, Terceiro Lugar = 103 e Final = 104. Os rótulos do portal ("Segundafase N", "Oitavas N"...) seguem os arquivos de `./fontes` e não correspondem a essa numeração.

Os 32 classificados da fase de grupos (ver "Classificação para o Mata-Mata") entram na Segunda Fase. Os confrontos da Segunda Fase são os definidos em `copa2026_Jogos_Segunda_fase.txt`. Não devem ser gerados nem sorteados pela aplicação.

### Composição da Segunda Fase (regulamento FIFA)

Os 16 jogos da Segunda Fase têm vagas fixas por grupo e posição, definidas pela FIFA antes do torneio:

* 4 primeiros colocados enfrentam segundos colocados;
* 8 primeiros colocados enfrentam terceiros colocados;
* os 8 segundos colocados restantes se enfrentam entre si.

| Jogo FIFA | Mandante | Visitante |
|---|---|---|
| 73 | 2º A | 2º B |
| 74 | 1º E | 3º A/B/C/D/F |
| 75 | 1º F | 2º C |
| 76 | 1º C | 2º F |
| 77 | 1º I | 3º C/D/F/G/H |
| 78 | 2º E | 2º I |
| 79 | 1º A | 3º C/E/F/H/I |
| 80 | 1º L | 3º E/H/I/J/K |
| 81 | 1º D | 3º B/E/F/I/J |
| 82 | 1º G | 3º A/E/H/I/J |
| 83 | 2º K | 2º L |
| 84 | 1º H | 2º J |
| 85 | 1º B | 3º E/F/G/I/J |
| 86 | 1º J | 2º H |
| 87 | 1º K | 3º D/E/I/J/L |
| 88 | 2º D | 2º G |

O terceiro colocado de cada vaga depende de quais 8 grupos classificaram seu terceiro. O regulamento traz, no Anexo C, uma tabela com as 495 combinações possíveis (C(12,8)). Cada combinação define qual terceiro enfrenta cada um dos primeiros colocados 1A, 1B, 1D, 1E, 1G, 1I, 1K e 1L.

Para o portal:

* Nos resultados oficiais, os confrontos da Segunda Fase já estão resolvidos em `copa2026_Jogos_Segunda_fase.txt`, e o portal não aplica essa tabela.
* Um futuro simulador de mata-mata que precise montar a Segunda Fase a partir de uma classificação simulada deve usar a tabela de vagas acima e o Anexo C oficial. A aplicação não deve criar uma regra própria para posicionar os terceiros.

---

## Formação dos Confrontos

### Chaveamento oficial

A partir das Oitavas, cada vaga é ocupada pelo vencedor ("Venc.") ou pelo perdedor ("Perd.") de um jogo da fase anterior:

| Jogo | Mandante | Visitante |
|---|---|---|
| Oitavas 1 | Venc. Segundafase 1 | Venc. Segundafase 2 |
| Oitavas 2 | Venc. Segundafase 3 | Venc. Segundafase 4 |
| Oitavas 3 | Venc. Segundafase 5 | Venc. Segundafase 6 |
| Oitavas 4 | Venc. Segundafase 7 | Venc. Segundafase 8 |
| Oitavas 5 | Venc. Segundafase 9 | Venc. Segundafase 10 |
| Oitavas 6 | Venc. Segundafase 11 | Venc. Segundafase 12 |
| Oitavas 7 | Venc. Segundafase 13 | Venc. Segundafase 14 |
| Oitavas 8 | Venc. Segundafase 15 | Venc. Segundafase 16 |
| Quartas 1 | Venc. Oitavas 1 | Venc. Oitavas 2 |
| Quartas 2 | Venc. Oitavas 3 | Venc. Oitavas 4 |
| Quartas 3 | Venc. Oitavas 5 | Venc. Oitavas 6 |
| Quartas 4 | Venc. Oitavas 7 | Venc. Oitavas 8 |
| Semifinal 1 | Venc. Quartas 1 | Venc. Quartas 2 |
| Semifinal 2 | Venc. Quartas 3 | Venc. Quartas 4 |
| Terceiro lugar | Perd. Semifinal 1 | Perd. Semifinal 2 |
| Final | Venc. Semifinal 1 | Venc. Semifinal 2 |

Cada jogo de uma fase alimenta exatamente uma vaga da fase seguinte. A única exceção são as Semifinais, que alimentam uma vaga da Final (vencedor) e uma vaga do Terceiro Lugar (perdedor).

### Referência ao jogo de origem

* Os confrontos não devem armazenar seleções fixas, mas sim referências aos jogos de origem, com o tipo da vaga (vencedor ou perdedor).
* A seleção de uma vaga é calculada a cada consulta, a partir do resultado oficial do jogo de origem. Nenhuma seleção é copiada entre fases.
* Enquanto o jogo de origem não tiver vencedor, a vaga fica indefinida e exibe sua descrição oficial (ex.: "Venc. Segundafase 1").
* A resolução segue a referência em qualquer profundidade (ex.: o mandante da Final depende da Semifinal 1, que depende das Quartas 1 e 2, e assim por diante). Não há regra específica por fase.

---

## Resultado do Jogo Eliminatório

Nas fases eliminatórias não pode existir empate.

Um jogo eliminatório pode terminar de três formas:

* Vitória no tempo regulamentar
* Vitória na prorrogação
* Vitória nos pênaltis

### Prorrogação

Se o placar estiver empatado ao final do tempo regulamentar, a partida é disputada em uma prorrogação de dois tempos de 15 minutos.

Não há gol de ouro nem gol de prata: a prorrogação é jogada por completo.

### Pênaltis

Persistindo o empate após a prorrogação, o vencedor é decidido por disputa de pênaltis.

Na disputa, cada seleção cobra até 5 pênaltis, alternadamente. Ela termina antes quando uma seleção não consegue mais alcançar a outra. Se continuar empatada após 5 cobranças de cada lado, as cobranças seguem alternadas, uma por vez, até que uma seleção converta e a outra não (morte súbita).

### Determinação do Vencedor

* Os gols registrados no placar incluem os gols da prorrogação.
* Vence quem marcar mais gols.
* Com gols iguais, vence quem marcar mais gols na disputa de pênaltis.
* Os gols da disputa de pênaltis não entram no placar do jogo. São registrados separadamente.
* Um jogo eliminatório com resultado oficial tem exatamente um vencedor e um perdedor.
* Um jogo sem resultado oficial não tem vencedor nem perdedor.

Todo jogo eliminatório, exceto a Final e a disputa do Terceiro Lugar, produz um classificado para a próxima fase. A Final define o campeão e o vice-campeão. A disputa do Terceiro Lugar define o 3º e o 4º colocados.

O campeão é calculado a partir do resultado oficial da Final e nunca é gravado. A quantidade de títulos mundiais exibida para o campeão é o número de Copas vencidas antes de 2026, segundo `./fontes/copa2026_titulos_mundiais.txt` (campeões de 1930 a 2022, uma seleção por edição), mais o título de 2026. Uma seleção ausente desse arquivo não tem título anterior.

---

## Registro de Resultados do Mata-Mata

Para que um resultado oficial de jogo eliminatório seja aceito:

* As duas seleções do confronto devem estar definidas. Não se registra resultado em um jogo cuja vaga ainda depende de um jogo de origem sem vencedor.
* Os gols das duas seleções devem ser informados, com valores de 0 a 30.
* Com gols diferentes, não se informam pênaltis.
* Com gols iguais, os pênaltis das duas seleções são obrigatórios, com valores de 0 a 30, e não podem terminar empatados.
* O placar dos pênaltis deve ser possível no formato oficial da disputa (ver "Pênaltis"). Sendo V os pênaltis do vencedor e P os do perdedor:
  * V até 4: diferença de no máximo 3 (ex.: 3x0 e 4x1 são válidos, 4x0 não é);
  * V = 5: P é 3 ou 4 (5x3 e 5x4 são válidos, 5x2 não é);
  * V a partir de 6 (morte súbita): diferença de exatamente 1 (8x7 é válido, 7x5 não é).
* Remover o resultado (gols e pênaltis vazios) deixa o jogo sem vencedor.

Mensagens de validação (terminam com ponto final):

| Situação | Mensagem |
|---|---|
| Valor fora da faixa | Informe de 0 a 30. |
| Gols de um lado só | Informe os gols das duas seleções. |
| Empate sem pênaltis | Em caso de empate, informe os pênaltis. |
| Pênaltis de um lado só | Informe os pênaltis das duas seleções. |
| Pênaltis empatados | Os pênaltis não podem terminar empatados. |
| Pênaltis sem empate | Pênaltis só valem com empate no placar. |
| Placar de pênaltis impossível | Placar de pênaltis impossível em uma disputa oficial. |
| Confronto indefinido | O confronto ainda não está definido. |

---

## Propagação de Resultados

Quando o resultado de um jogo eliminatório for gravado, alterado ou removido:

* O vencedor deve ser recalculado.
* Os confrontos das fases seguintes devem ser atualizados automaticamente.
* Se o vencedor mudar ou deixar de existir, os resultados oficiais dos jogos que dependem dele são removidos na mesma operação, de forma transitiva (ex.: Segunda Fase → Oitavas → Quartas → ...), porque o confronto deixou de ser o mesmo.
* Se só o placar mudar e o vencedor continuar o mesmo, os jogos dependentes ficam intactos.
* A gravação é atômica: se falhar, nem o jogo nem os jogos dependentes são alterados.

---

## Cartões e Suspensões (informativo)

Regra do regulamento FIFA para a Copa 2026, registrada só como referência. O portal não registra cartões.

* Um cartão vermelho ou dois amarelos acumulados em jogos diferentes suspendem o jogador da partida seguinte.
* Os amarelos isolados são zerados duas vezes: ao fim da fase de grupos (antes da Segunda Fase) e ao fim das Quartas de Final. Assim, um jogador só fica fora da Final se for expulso na Semifinal.

---

## Resultados Oficiais e Simulações no Mata-Mata

* O registro de resultados do mata-mata altera apenas resultados oficiais.
* O registro de resultados oficiais não cria, altera nem remove simulações ou resultados simulados.
