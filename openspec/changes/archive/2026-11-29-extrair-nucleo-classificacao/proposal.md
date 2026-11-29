# Proposal

## Why

A regra de classificação da fase de grupos (RN-01 e ranking de terceiros) e a leitura da estrutura da fase de grupos (grupos, seleções, ranking FIFA e jogos) estão hoje acopladas ao Simulador: `ClassificacaoCalculadora` opera sobre DTOs do simulador e `SimuladorService.ObterDadosAsync` mistura a leitura da estrutura com a leitura dos placares simulados. A página de Grupos (próxima change) precisa dessas mesmas regras e leituras sem depender dos tipos do simulador e sem copiá-las.

## What Changes

- Extração do núcleo de classificação para tipos neutros em `Services/Classificacao/`, sem dependência de `Models/Dtos/SimuladorDtos.cs`.
- `ClassificacaoCalculadora` passa a ser um adaptador do simulador: converte os DTOs para os tipos neutros, chama o núcleo e converte o resultado de volta.
- Extração da leitura da fase de grupos (`FaseGruposConsulta`) de `SimuladorService.ObterDadosAsync`, incluindo os gols oficiais de `Jogos`, usada pelo simulador e, depois, pela página de Grupos.
- Constante compartilhada `PlacarRegras` (limites 0 a 30) usada pelo simulador.

**Sem mudança de comportamento.** Nenhum requisito é adicionado, alterado ou removido; por isso esta change não tem delta de spec (`skip_specs: true`). Os testes existentes do simulador são a garantia de que nada mudou.

Fora do escopo: página de Grupos, gravação de resultados oficiais e qualquer alteração na interface do simulador.

## Capabilities

### New Capabilities
<!-- Nenhuma. -->

### Modified Capabilities
<!-- Nenhuma. O comportamento do simulador e da classificação não muda. -->

## Impact

- **Código alterado:** `Services/ClassificacaoCalculadora.cs`, `Services/SimuladorService.cs`, `Models/Dtos/SimuladorDtos.cs` (somente se algum tipo precisar sair do namespace do simulador), `Extensions/ServiceCollectionExtensions.cs` (registro de `FaseGruposConsulta`).
- **Código novo:** `Services/Classificacao/` (tipos neutros e núcleo), `Services/FaseGruposConsulta.cs`, constante `PlacarRegras`.
- **Testes:** `ClassificacaoCalculadoraTests` e `SimuladorPersistenciaTests` devem passar sem alteração; testes novos cobrem o núcleo neutro e a leitura compartilhada.
- **Banco:** nenhuma alteração de schema nem de dados.
- **Dependências:** a change precede `criar-grupos-classificacao`, que a usa.
