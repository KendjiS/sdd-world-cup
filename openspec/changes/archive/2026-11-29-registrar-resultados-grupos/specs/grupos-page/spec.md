# Spec Delta

## ADDED Requirements

### Requirement: Registro de resultado oficial
Cada jogo do grupo SHALL permitir informar o resultado oficial com dois campos de gols, aceitando apenas inteiros de 0 a 30. Um resultado SHALL ser gravado somente quando os dois campos estiverem preenchidos e válidos; ao salvar, os gols SHALL ser persistidos nos campos GolsMandante e GolsVisitante do jogo na tabela Jogos. Um resultado SHALL poder ser atualizado ou removido (campos vazios).

#### Scenario: Salvar resultado completo
- **WHEN** o visitante informa 2 e 1 em Brasil x Marrocos e salva
- **THEN** os gols 2 e 1 são gravados no jogo e o placar Brasil 2 — 1 Marrocos é exibido

#### Scenario: Atualizar resultado existente
- **GIVEN** que Brasil x Marrocos está gravado com 2 x 1
- **WHEN** o visitante altera para 3 x 1 e salva
- **THEN** o jogo passa a ter 3 x 1 gravado e a classificação é recalculada

#### Scenario: Remover resultado
- **WHEN** o visitante apaga os dois campos de um jogo e salva
- **THEN** o resultado oficial do jogo é removido e o jogo deixa de contar para a classificação

#### Scenario: Valor inválido
- **WHEN** o visitante informa 31 em um campo ou um texto que não é inteiro
- **THEN** o campo é marcado como inválido com a mensagem "Informe de 0 a 30", nada é gravado e a classificação não muda

#### Scenario: Resultado parcial
- **WHEN** o visitante preenche apenas um dos campos e salva
- **THEN** nada é gravado e a mensagem "Informe os gols das duas seleções" é exibida

### Requirement: Atualização da página após salvar
Ao salvar ou remover um resultado, a página SHALL recarregar os dados de todos os grupos a partir da tabela de jogos, sem recarregar o navegador. A página SHALL atualizar a classificação do grupo afetado, as estatísticas das seleções envolvidas, o placar do jogo, o aviso de classificação provisória e os destaques de possível wildcard de todos os grupos.

#### Scenario: Classificação refletida na hora
- **WHEN** o visitante salva o resultado de um jogo do Grupo C
- **THEN** a tabela de classificação do Grupo C e o placar do jogo mostram os novos valores sem recarregar a página

#### Scenario: Wildcard de outro grupo atualizado
- **GIVEN** que o 3º colocado do Grupo C é o 8º melhor terceiro
- **WHEN** o visitante salva um resultado de outro grupo que faz o 3º do Grupo C deixar de ser um dos 8 melhores
- **THEN** o destaque de possível wildcard do Grupo C é removido sem recarregar a página

#### Scenario: Falha ao gravar
- **WHEN** a gravação do resultado falha
- **THEN** a página exibe a mensagem "Não foi possível salvar o resultado. Tente novamente." e mantém a classificação anterior
