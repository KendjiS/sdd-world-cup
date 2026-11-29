# Design

## Context

- `ClassificacaoCalculadora` (`Services/ClassificacaoCalculadora.cs`) implementa RN-01 e o ranking de terceiros, mas recebe `GrupoSimuladorDto`, `JogoSimuladorDto`, `PlacarSimuladoDto` e devolve `LinhaClassificacaoDto` com `SelecaoSimuladorDto`. Esses tipos pertencem ao simulador (`Models/Dtos/SimuladorDtos.cs`).
- `SimuladorService.ObterDadosAsync` lê grupos, seleções com posição no ranking FIFA e os 72 jogos da fase de grupos, e depois lê `SimulacaoJogos`. A primeira parte é a mesma leitura que a página de Grupos precisará.
- `ClassificacaoGrupo.razor` já recebe linhas prontas, mas seu parâmetro é tipado com `LinhaClassificacaoDto`.

## Goals / Non-Goals

**Goals:**
- Um único núcleo de classificação, sem tipos do simulador.
- Uma única leitura da estrutura da fase de grupos.
- Comportamento do simulador idêntico ao atual.

**Non-Goals:**
- Página de Grupos, resultados oficiais, mudanças de interface.
- Mudança em regras de desempate, nos limites ou no formato dos dados.

## Decisions

### D1. Tipos neutros em `Services/Classificacao/`
- `SelecaoClassificavel(int Id, string Nome, string CodigoFifa, int? PosicaoRanking)`
- `PartidaClassificavel(int SelecaoMandanteId, int SelecaoVisitanteId, int GolsMandante, int GolsVisitante)`
- `GrupoClassificavel(string Codigo, IReadOnlyList<SelecaoClassificavel> Selecoes)`
- `LinhaClassificacao`, `ClassificacaoGrupo` (com `Provisoria`) e `TerceiroColocado`.

O núcleo recebe somente partidas com placar completo; quem converte o placar opcional do simulador (ou o resultado oficial) é o chamador.

*Alternativa descartada:* manter os DTOs do simulador e reutilizá-los na página de Grupos. Acopla a página oficial ao simulador.

### D2. Adaptador do simulador
`ClassificacaoCalculadora` continua com a mesma assinatura pública. Internamente converte, chama o núcleo e devolve `ResultadoSimulacaoDto` como antes. Assim `ClassificacaoCalculadoraTests` não muda.

### D3. `FaseGruposConsulta`
Serviço interno que devolve `DadosFaseGrupos`: grupos com seleções e posição FIFA, e os 72 jogos da fase de grupos com ids, número, data, grupo, seleções e gols oficiais de `Jogos`. `SimuladorService` chama esse serviço e combina o resultado com os placares de `SimulacaoJogos`. A página de Grupos chamará o mesmo serviço, sem ler `SimulacaoJogos`.

### D4. Constante compartilhada
`PlacarRegras.GolsMinimo` (0) e `PlacarRegras.GolsMaximo` (30) substituem as constantes de `SimuladorService`, com o mesmo valor.

## Risks / Trade-offs

- **Regressão no simulador** → Rodar `ClassificacaoCalculadoraTests` e `SimuladorPersistenciaTests` antes da extração (linha de base) e depois dela; ambos devem passar sem alteração de teste.
- **Tipo neutro mal desenhado força mudança depois** → A página de Grupos é o segundo consumidor real; a change seguinte valida o desenho antes de ser arquivada.
- **Ordem de desempate mudar sem perceber** → O teste de "empate total desfeito pelo ranking FIFA" e o de confronto direto (Marrocos x Brasil) são a garantia.

## Migration Plan

Refatoração sem migração de dados. Rollback: reverter o commit.

## Open Questions

Nenhuma.
