# Proposal

## Why

A página Grupos existe apenas como protótipo estático (`../prototipo/grupos.html`), com classificação e jogos fixos no JavaScript. O portal precisa mostrar os 12 grupos da fase de grupos oficial, com a classificação calculada a partir dos resultados oficiais já gravados na tabela `Jogos`. Esta change cria somente a leitura; o registro de resultados fica em `registrar-resultados-grupos`.

## What Changes

- Nova página `/grupos`, baseada em `../prototipo/grupos.html`, com a mesma estrutura visual (cabeçalho, legenda, abas, card de classificação e card de jogos):
  - abas dos 12 grupos (A a L), com o grupo aberto também pela URL (`/grupos?grupo=C`);
  - legenda: "Classificado (1º e 2º)" e "Possível wildcard (3º)";
  - tabela de classificação com Posição, Seleção, Jogos, Vitórias, Empates, Derrotas, Gols Pró, Gols Contra, Saldo de Gols e Pontos;
  - lista dos 6 jogos do grupo, com bandeiras, horário de Brasília, estádio, cidade e placar oficial ("—" quando não há resultado completo);
  - botão "Simular" em cada grupo, que abre `/simulador?grupo=X`.
- Classificação calculada a partir de `Jogos`, sem tabela persistida, usando o núcleo compartilhado criado em `extrair-nucleo-classificacao`.
- Os resultados do Simulador não entram nessa classificação.

### Critérios de desempate

A proposta original listava oito critérios em outra ordem. A ordem aplicada é a de RN-01 em `copa2026_regras_negocio.txt`, que é a fonte oficial (CLAUDE.md). Mapeamento:

| Pedido original | Critério aplicado (RN-01) |
|---|---|
| 1. Pontos | 1. Pontos |
| 2. Confronto direto | 4 e 5. Pontos e saldo no confronto direto entre empatadas |
| 3. Saldo de gols | 2. Saldo de gols |
| 4. Gols marcados | 3. Gols marcados |
| 5. Saldo geral | Já coberto por 2 (saldo da classificação geral) |
| 6. Gols marcados gerais | Já coberto por 3 |
| 7. Cartões | 6. Fair play, tratado como igual enquanto não houver cartões |
| 8. Sorteio | 7. Ranking FIFA (decisão final determinística, igual ao simulador) |

**Decisão:** a ordem segue a RN-01 oficial, com saldo de gols antes do confronto direto, conforme confirmado pelo usuário. O pedido original coloca o confronto direto antes do saldo; essa diferença não será aplicada.

## Capabilities

### New Capabilities
- `grupos-page`: página de Grupos com abas, legenda, classificação oficial calculada a partir de `Jogos`, lista de jogos do grupo e atalho para o Simulador.

### Modified Capabilities
<!-- Nenhuma. -->

## Impact

- **Código novo:** `Components/Pages/Grupos/GruposPagina.razor` (com `.razor.css`), `Components/Pages/Grupos/GrupoAbas.razor` (abas locais da página, sem reuso com o simulador nesta change), `Components/Pages/Grupos/JogoGrupoLinha.razor` (linha de jogo somente leitura).
- **Código alterado:** `Services/GrupoService.cs` e `IGrupoService.cs` (método `ObterPaginaAsync`; `ObterGruposAsync` continua usado pela página Jogos), `Components/Pages/Simulador/ClassificacaoGrupo.razor` (legenda passa a ser parâmetro, com o texto padrão do simulador preservado), `Extensions/ServiceCollectionExtensions.cs` quando necessário.
- **Testes:** leitura em banco de teste; a página Simulador deve continuar com a legenda "Classificado" e "Wildcard".
- **Banco:** nenhuma alteração.
- **Dependências:** exige `extrair-nucleo-classificacao` arquivada antes de começar.
