# Proposal

## Why

O link "Simulador" da barra de navegação e o botão "Iniciar Simulação" da Home apontam para `/simulador`, que ainda não existe. O visitante quer informar placares da fase de grupos e ver, na hora, quem se classifica pelos critérios oficiais (`./fontes`), sem perder o que digitou ao sair da página.

## What Changes

- Nova página `/simulador`, baseada em `../prototipo/simulador.html`, só com a fase de grupos:
  - abas dos 12 grupos (A a L), com o grupo aberto também pela URL (`/simulador?grupo=C`);
  - entrada de placar dos 6 jogos de cada grupo, com os confrontos oficiais do banco;
  - classificação do grupo recalculada a cada placar, com os critérios de desempate de `copa2026_regras_negocio.txt` (RN-01);
  - destaque dos classificados (1º e 2º) e dos wildcards (os 8 melhores terceiros, pela regra de `Copa2026_Regra_Terceiros_Colocados.txt`), marcados como provisórios enquanto faltarem placares;
  - seleções do grupo com a posição no ranking FIFA;
  - resumo geral: jogos preenchidos, classificados de cada grupo e tabela dos terceiros colocados;
  - botões "Limpar Grupo" e "Limpar Tudo" (este com confirmação na própria página).
- Entrada de placar que rejeita textos inválidos sem nunca apagar um placar já gravado.
- Persistência automática de uma única simulação atual no SQLite, sem nome informado pelo usuário: cada placar completo é gravado ao ser digitado e a simulação é restaurada ao voltar à página.
- Componentes: `SimuladorGrupo.razor`, `SimuladorJogo.razor`, `ClassificacaoGrupo.razor` e `SimuladorResumo.razor`, com tabelas Bootstrap responsivas (`table-responsive`), colunas numéricas alinhadas e layout empilhado em telas pequenas.
- Novo `SimuladorService` (leitura dos jogos do grupo, gravação dos placares e cálculo da classificação), sem acesso a `DbContext` nas páginas.

Fora do escopo: mata-mata (segunda fase em diante), simulações múltiplas ou nomeadas, cartões/fair play informados pelo usuário e alterações nos resultados oficiais dos jogos.

## Capabilities

### New Capabilities
- `simulador`: simulação da fase de grupos: entrada de placares, classificação com os critérios oficiais de desempate, classificados e wildcards, resumo e persistência automática da simulação atual.

### Modified Capabilities
<!-- Nenhuma. O requisito "Persistência de simulações" de data-model já cobre a gravação
     de simulações com nome e um resultado por jogo; a simulação atual usa um nome fixo
     definido pelo sistema e não muda o esquema. -->

## Impact

- **Código novo:** `Components/Pages/Simulador/` (página e os quatro componentes, com `.razor.css`), `Services/ISimuladorService.cs`, `Services/SimuladorService.cs`, `Services/SimulacaoGravacaoLock.cs`, a classe de cálculo da classificação e DTOs em `Models/Dtos/SimuladorDtos.cs`.
- **Testes:** novo projeto `PortalCopa26.Tests` (xUnit) na solução, com os testes da classificação e dos wildcards. É o primeiro projeto de testes do repositório.
- **Código alterado:** `Extensions/ServiceCollectionExtensions.cs` (registro do serviço e do lock), `wwwroot/css/portal.css` (botões de filtro e cores de destaque compartilhados), `JogosPage/JogosFiltro.razor.css` (estilos de filtro movidos para `portal.css`, sem mudança visual) e `PortalCopa26.slnx`.
- **Banco:** usa as tabelas existentes `Simulacoes` e `SimulacaoJogos`; nenhuma migração.
- **Renderização:** primeira página com `InteractiveServer` inteira (circuito SignalR por visitante).
- **Dados:** somente os 72 jogos da fase de grupos e o ranking FIFA carregados pelo seed a partir de `./fontes`.
