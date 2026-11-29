# Spec Delta

## MODIFIED Requirements

### Requirement: Jogadores
O sistema SHALL armazenar o elenco de cada seleção. Cada jogador SHALL ter:
- nome;
- posição (Goleiro, Defensor, Meio-campista ou Atacante);
- número de participações em Copas;
- a indicação de ter sido gerado ou vindo das fontes oficiais.

A idade e os gols marcados pela seleção SHALL ser armazenados quando informados nas fontes e SHALL ficar sem valor quando não informados. Cada jogador SHALL pertencer a exatamente uma seleção.

#### Scenario: Jogador vinculado à seleção
- **WHEN** os jogadores de uma seleção são consultados
- **THEN** apenas os jogadores daquela seleção são retornados, cada um com nome, posição, idade, gols, participações em Copas e a indicação de gerado

#### Scenario: Jogador oficial
- **WHEN** um jogador carregado das fontes oficiais é consultado
- **THEN** ele não está marcado como gerado

#### Scenario: Jogador oficial sem idade nem gols informados
- **WHEN** um jogador cujas fontes não informam idade nem gols é consultado
- **THEN** a idade e os gols estão sem valor, e não com zero
