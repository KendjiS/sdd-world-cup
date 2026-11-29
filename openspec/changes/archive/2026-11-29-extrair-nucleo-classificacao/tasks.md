# Tasks

## 1. Linha de base

- [x] 1.1 Rodar `dotnet test` antes de qualquer alteração e registrar o resultado (todos os testes de simulador passam); verificar que a saída fica registrada na descrição da change antes do primeiro commit
  - Linha de base: 27 aprovados, 0 falhas (`dotnet test PortalCopa26.slnx`).

## 2. Núcleo de classificação neutro

- [x] 2.1 Criar `Services/Classificacao/` com os tipos neutros (`SelecaoClassificavel`, `PartidaClassificavel`, `LinhaClassificacao`, `TerceiroColocado`); verificar com `dotnet build` que a solução compila
  - Ajuste em relação ao texto original: `GrupoClassificavel` e `ClassificacaoGrupo` não foram criados. O núcleo recebe as seleções e as partidas completas diretamente; `Provisoria` permanece no DTO do simulador. Build: 0 erros, 0 avisos.
- [x] 2.2 Mover a lógica pura de `ClassificacaoCalculadora` (RN-01, confronto direto, ranking FIFA, terceiros) para o núcleo neutro; verificar que nenhum arquivo do núcleo referencia `Models/Dtos/SimuladorDtos.cs`
  - Verificado por busca: nenhuma referência a `Dtos` ou `Simulador` em `Services/Classificacao/`.
- [x] 2.3 Transformar `ClassificacaoCalculadora` em adaptador com a mesma assinatura pública; verificar que `ClassificacaoCalculadoraTests` passa sem alteração de código de teste
  - Verificado: os testes existentes passam sem alteração.
- [x] 2.4 Adicionar testes do núcleo neutro para: desempate por confronto direto, empate total pelo ranking FIFA, seleção sem posição no ranking, ranking de terceiros com 8 wildcards, e grupo com resultado parcial não contado; verificar com `dotnet test`
  - Arquivo `PortalCopa26.Tests/CalculadoraClassificacaoTests.cs` (5 testes). O caso de resultado parcial não é testado no núcleo, porque o núcleo só recebe partidas completas; ele é coberto pelo teste existente do adaptador (`ClassificacaoCalculadoraTests`).

## 3. Leitura compartilhada da fase de grupos

- [x] 3.1 Criar `FaseGruposConsulta` extraindo de `SimuladorService.ObterDadosAsync` a leitura de grupos, seleções com posição FIFA e os 72 jogos com `GolsMandante`/`GolsVisitante` de `Jogos`; verificar com teste de integração em `BancoDeTeste` que retorna 12 grupos e 72 jogos
  - Arquivo `PortalCopa26.Tests/FaseGruposConsultaTests.cs` (3 testes, inclui leitura de gols gravados em `Jogos`).
- [x] 3.2 Fazer `SimuladorService` combinar `FaseGruposConsulta` com `SimulacaoJogos`; verificar que `SimuladorPersistenciaTests` passa sem alteração
  - Verificado: `SimuladorPersistenciaTests` passa sem alteração.
- [x] 3.3 Registrar `FaseGruposConsulta` em `ServiceCollectionExtensions`; verificar que a aplicação inicia e `/simulador` renderiza com os 12 grupos
  - Registro: `services.AddScoped<FaseGruposConsulta>()` em `Extensions/ServiceCollectionExtensions.cs`. `SimuladorService` continua criando a consulta internamente, porque os testes existentes usam a assinatura atual `new SimuladorService(dbFactory, lock, relogio)`.
  - Verificado: a aplicação inicia; `/simulador` mostra as 12 abas (Grupo A a Grupo L) no navegador e não há erros no console. `dotnet test`: 35 aprovados, 0 falhas.

## 4. Constantes

- [x] 4.1 Criar `PlacarRegras` (GolsMinimo 0, GolsMaximo 30) e fazer `SimuladorService` usá-la sem mudar valores; verificar com `dotnet test` que os testes de limite passam
  - `PlacarRegras` usado em `SimuladorService` e em `SimuladorJogo.razor`. Testes de limite (31 e 0 a 31) passam.

## 5. Verificação final

- [x] 5.1 Rodar `dotnet test` completo e comparar com a linha de base da tarefa 1.1: mesmos testes, mesmos resultados, mais os testes novos
  - Resultado: 35 aprovados, 0 falhas. Linha de base 27 (todos continuam passando) + 8 novos (5 do núcleo, 3 da leitura compartilhada).
- [x] 5.2 Confirmar que `SimuladorService` não tem mais lógica de classificação própria (somente chamadas ao núcleo) por inspeção do arquivo
  - Verificado por inspeção: `SimuladorService` não calcula classificação; só lê `FaseGruposConsulta` e grava placares. A classificação do simulador está no adaptador `ClassificacaoCalculadora`.
