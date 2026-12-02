# Spec Delta

## MODIFIED Requirements

### Requirement: Barra de navegação superior
Todas as páginas SHALL exibir no topo uma barra de navegação com a marca "PortalCopa26" acompanhada do logo da Copa e links, nesta ordem, para Home (`/`), Jogos (`/jogos`), Grupos (`/grupos`), Fase2 (`/fase2`), Oitavas (`/oitavas`), Quartas (`/quartas`), Semifinais (`/semifinais`), Final (`/final`), Seleções (`/selecoes`), Ranking (`/ranking`) e Simulador (`/simulador`). A marca SHALL levar a `/`. O link da página atual SHALL aparecer destacado.

#### Scenario: Links da navegação
- **WHEN** qualquer página do portal é exibida
- **THEN** a barra superior mostra os links Home, Jogos, Grupos, Fase2, Oitavas, Quartas, Semifinais, Final, Seleções, Ranking e Simulador, nessa ordem

#### Scenario: Link ativo
- **WHEN** o visitante está na página inicial
- **THEN** apenas o link Home aparece destacado como ativo

#### Scenario: Link ativo nas Oitavas
- **WHEN** o visitante está na página `/oitavas`
- **THEN** apenas o link Oitavas aparece destacado como ativo

#### Scenario: Link ativo nas Quartas
- **WHEN** o visitante está na página `/quartas`
- **THEN** apenas o link Quartas aparece destacado como ativo

#### Scenario: Link ativo na Final
- **WHEN** o visitante está na página `/final`
- **THEN** apenas o link Final aparece destacado como ativo

#### Scenario: Acesso à Final pela Landing Page
- **WHEN** o visitante está na Landing Page (`/`) e aciona o link Final
- **THEN** a página `/final` é exibida

#### Scenario: Rota ainda não implementada
- **WHEN** o visitante segue um link para uma página que ainda não existe
- **THEN** a aplicação exibe a página "não encontrada", mantendo a barra de navegação e o rodapé
