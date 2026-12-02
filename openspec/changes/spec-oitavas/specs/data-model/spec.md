# Spec Delta

## MODIFIED Requirements

### Requirement: Jogos de mata-mata com confronto indefinido
Jogos de mata-mata SHALL permitir seleções mandante e visitante ausentes. Nesse caso SHALL guardar uma descrição textual de cada vaga (ex.: "Venc. Segundafase 1"). Cada vaga SHALL poder referenciar o jogo de origem que a define, com o tipo da vaga: vencedor ou perdedor desse jogo. Uma vaga com jogo de origem SHALL NOT ter seleção gravada. Um jogo SHALL NOT poder ser excluído enquanto outro jogo o referenciar como origem.

#### Scenario: Confronto ainda não definido
- **WHEN** uma vaga de um jogo de mata-mata ainda não tem seleção definida
- **THEN** o jogo continua válido e expõe a descrição textual daquela vaga

#### Scenario: Vaga com jogo de origem
- **WHEN** o jogo "Oitavas 1" é consultado
- **THEN** a vaga do mandante referencia o jogo "Segundafase 1" com o tipo vencedor
- **AND** a vaga do visitante referencia o jogo "Segundafase 2" com o tipo vencedor

#### Scenario: Vaga de perdedor
- **WHEN** uma vaga é definida como "Perd. Semifinal 1"
- **THEN** o modelo permite referenciar o jogo "Semifinal 1" com o tipo perdedor

#### Scenario: Jogo de origem protegido
- **WHEN** se tenta excluir o jogo "Segundafase 1", referenciado por "Oitavas 1"
- **THEN** a exclusão é rejeitada

## ADDED Requirements

### Requirement: Integridade do vínculo de origem
O banco SHALL rejeitar a gravação de uma vaga com jogo de origem sem o tipo da vaga, com tipo sem jogo de origem, ou com jogo de origem e seleção ao mesmo tempo.

#### Scenario: Vínculo incompleto rejeitado
- **WHEN** se tenta gravar uma vaga com jogo de origem e sem tipo, ou com tipo e sem jogo de origem
- **THEN** a gravação é rejeitada

#### Scenario: Vaga com origem e seleção rejeitada
- **WHEN** se tenta gravar uma seleção em uma vaga que tem jogo de origem
- **THEN** a gravação é rejeitada


### Requirement: Pênaltis no resultado oficial
O jogo SHALL armazenar, de forma opcional, os gols de cada lado na disputa de pênaltis, além do placar oficial. Os gols do placar oficial de um jogo eliminatório SHALL incluir os da prorrogação. Jogos sem disputa de pênaltis SHALL ficar com os pênaltis sem valor.

#### Scenario: Jogo decidido nos pênaltis
- **WHEN** um jogo eliminatório termina 1 x 1 e é decidido por 5 x 4 nos pênaltis
- **THEN** o jogo guarda os gols 1 e 1 e os pênaltis 5 e 4

#### Scenario: Jogo sem pênaltis
- **WHEN** um jogo da fase de grupos é consultado
- **THEN** seus pênaltis estão sem valor
