# Spec Delta

## ADDED Requirements

### Requirement: Vínculos das Quartas e das Semifinais com a fase anterior
Na inicialização, cada vaga das Quartas de Final SHALL ficar vinculada ao vencedor do jogo das Oitavas indicado nas fontes ("Venc. Oitavas N" → vencedor de "Oitavas N"), e cada vaga das Semifinais, ao vencedor do jogo das Quartas indicado nas fontes ("Venc. Quartas N" → vencedor de "Quartas N"). O vínculo SHALL ser gravado também em bancos já carregados, sem alterar placares, datas, estádios ou simulações.

#### Scenario: Banco novo
- **GIVEN** um banco vazio
- **WHEN** a aplicação é iniciada
- **THEN** as 8 vagas dos 4 jogos das Quartas ficam vinculadas aos 8 jogos das Oitavas, cada jogo das Oitavas alimentando exatamente uma vaga ("Quartas N" recebe os vencedores de "Oitavas 2N−1" e "Oitavas 2N")
- **AND** as 4 vagas dos 2 jogos das Semifinais ficam vinculadas aos 4 jogos das Quartas, cada jogo das Quartas alimentando exatamente uma vaga ("Semifinal 1" ← "Quartas 1" e "Quartas 2"; "Semifinal 2" ← "Quartas 3" e "Quartas 4")

#### Scenario: Banco carregado por versão anterior
- **GIVEN** um banco com os 104 jogos já carregados, sem vínculos nas Quartas e nas Semifinais, e com resultados oficiais gravados nas Oitavas
- **WHEN** a aplicação é iniciada com esta versão
- **THEN** os vínculos das Quartas e das Semifinais são gravados
- **AND** os resultados oficiais, as datas e as simulações permanecem inalterados

#### Scenario: Vínculo para jogo inexistente
- **WHEN** os dados de carga referenciam um jogo de origem com rótulo que não existe, como "Quartas 9"
- **THEN** a carga é interrompida com um erro que identifica o rótulo não encontrado

### Requirement: Quartas e Semifinais sem seleção gravada e sem duplicação
Os jogos das Quartas e das Semifinais SHALL ser garantidos sem duplicação, como nas demais fases. Nenhuma seleção SHALL ser gravada nesses jogos, e a disputa do terceiro lugar e a final SHALL NOT receber vínculos nesta carga. Uma inicialização seguinte SHALL NOT regravar vínculos já existentes.

#### Scenario: Segundo início não altera nada
- **GIVEN** que os vínculos das Quartas e das Semifinais já foram gravados
- **WHEN** a aplicação é iniciada novamente
- **THEN** nenhum jogo é inserido, duplicado ou alterado

#### Scenario: Jogos sem seleção gravada
- **WHEN** os jogos das Quartas e das Semifinais são consultados após a carga
- **THEN** nenhum deles tem seleção gravada, e a final e a disputa do terceiro lugar não têm vínculo
