# Design

## Context

- Dependência: `extrair-nucleo-classificacao` fornece o núcleo neutro (`Services/Classificacao/`), a `FaseGruposConsulta` e `PlacarRegras`. Esta change não reimplementa nada disso.
- `Jogo` já possui `GolsMandante` e `GolsVisitante`, nulos quando não há resultado oficial. Nenhuma tela grava esses campos nesta change.
- `Components/Pages/Simulador/ClassificacaoGrupo.razor` renderiza a tabela, o destaque e o aviso provisório, mas tem a legenda fixa ("Classificado", "Wildcard") e seu parâmetro de linhas é tipado com `LinhaClassificacaoDto` do simulador.
- `IGrupoService`/`GrupoService` existe e é usado pela página Jogos (`ObterGruposAsync`).
- Convenções: páginas e componentes Razor não acessam `DbContext`; serviços usam `IDbContextFactory`.

## Goals / Non-Goals

**Goals:**
- Página `/grupos` somente leitura, com classificação oficial e jogos do grupo.
- Componente de classificação reutilizável, com legenda configurável.

**Non-Goals:**
- Registro ou alteração de resultados (change `registrar-resultados-grupos`).
- Compartilhar as abas com o simulador. `GrupoAbas.razor` nasce local a Grupos; uma eventual unificação fica para depois.
- Ordem de desempate diferente da RN-01.

## Decisions

### D1. `ObterPaginaAsync` em `GrupoService`
Retorna, para os 12 grupos: classificação oficial (núcleo, alimentado pela `FaseGruposConsulta`), jogos do grupo com o placar oficial, ranking de terceiros e o indicador de provisório. `ObterGruposAsync` não muda.

*Alternativa descartada:* criar `GruposService` ao lado de `GrupoService`. Dois serviços com o mesmo papel.

### D2. Legenda parametrizada em `ClassificacaoGrupo.razor`
Novos parâmetros `TextoClassificado` e `TextoWildcard`, com padrão "Classificado" e "Wildcard". O simulador não passa nada e continua igual. A página Grupos passa "Classificado (1º e 2º)" e "Possível wildcard (3º)". Assim a tabela é a mesma nas duas páginas, e só o texto muda.

*Alternativa descartada:* criar um componente de tabela só para Grupos. Duplicaria a tabela que o simulador já usa.

### D3. Componentes de página
- `GruposPagina.razor` (`@page "/grupos"`, `InteractiveServer`, sem gravação).
- `GrupoAbas.razor` (abas A a L, local a Grupos).
- `JogoGrupoLinha.razor` (jogo somente leitura, com bandeiras via `BandeiraSelecao`).

### D4. Critérios
Segue RN-01. Mapeamento contra o pedido original está na proposta. Fair play igual; ranking FIFA como decisão final.

## Risks / Trade-offs

- **Quebra visual do simulador ao parametrizar a legenda** → Verificar `/simulador` após a mudança; o padrão preserva o texto atual.
- **Ordem de desempate divergente do pedido original** → Resolvido: a RN-01 é a ordem aplicada, confirmada pelo usuário.
- **Wildcard calculado só com resultados oficiais parciais** → Aviso de provisório, como no simulador.

## Migration Plan

Sem migração de banco. Rollback: reverter o commit.

## Open Questions

Nenhuma. Ordem de desempate: RN-01, com saldo de gols antes do confronto direto, confirmada pelo usuário.
