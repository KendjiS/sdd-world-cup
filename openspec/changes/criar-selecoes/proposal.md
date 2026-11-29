# Proposal

## Why

O menu principal já tem o link "Seleções" (`/selecoes`), mas a página ainda não existe. O portal também não tem um lugar para consultar as 48 seleções, os técnicos e os elencos já carregados no banco. Esta change cria essa página com base em `../prototipo/equipes.html`.

O modal da página mostra o elenco de cada seleção. Quatro elencos estão incompletos no arquivo principal das fontes (`copa2026_selecoes_jogadores.txt`): Brasil 23, Escócia 22, Estados Unidos 24 e Nova Zelândia 25. Por decisão do usuário, esta change também completa esses elencos até no mínimo 26 jogadores. A página e o complemento ficam na mesma change porque a página depende dos elencos completos para cumprir seu objetivo.

**Exceção registrada ao CLAUDE.md.** A regra do projeto é "Não gerar dados fictícios". Esta change a respeita ao máximo e registra uma exceção limitada:
- Primeiro, os elencos são completados com os convocados que faltam, a partir de `./fontes/selecoes_jogadores_convocados.txt`, que também é fonte oficial.
- Só quando as fontes oficiais não têm nomes suficientes, os jogadores restantes são gerados. Isso acontece em 2 casos: 1 nos Estados Unidos e 1 na Nova Zelândia.
- Os jogadores gerados ficam marcados no banco (`Gerado`) e na interface. Eles são removidos automaticamente quando as fontes oficiais passarem a completar o elenco.

Essa exceção foi uma decisão explícita do usuário, tomada na revisão SDD desta change.

## What Changes

- Nova página em `/selecoes` com o título "Equipes", aberta pelo link "Seleções" do menu. Ela mostra as 48 seleções em cards, cada um com bandeira, nome, "Grupo X" e código FIFA, seguindo o visual do protótipo `equipes.html`.
- Busca por nome ou código FIFA, sem diferenciar maiúsculas, minúsculas ou acentos.
- Filtro por grupo com os botões "Todos" e "Grp A" a "Grp L". A busca e o filtro funcionam juntos.
- Ao clicar em um card abre-se um modal com:
  - bandeira, nome, grupo, técnico e posição no ranking FIFA;
  - tabela do elenco com nome, posição, idade e gols pela seleção. Também entra a coluna "Copas", que está no protótipo e já existe no banco;
  - estados de carregamento e de erro do elenco.
- O modal fecha pelo botão de fechar, pela tecla Esc ou com um clique fora dele.
- Novo serviço `ISelecaoService`/`SelecaoService`. A página não acessa o `DbContext` diretamente.
- Elencos completados até no mínimo 26 jogadores:
  - Os técnicos e jogadores continuam vindo das fontes oficiais em `./fontes`, já carregadas no seed.
  - **Complementos oficiais:** os convocados de `selecoes_jogadores_convocados.txt` cujo nome exato não está no arquivo principal são adicionados, só para as seleções com menos de 26 jogadores. A posição não entra na comparação, porque alguns jogadores aparecem com posições diferentes nos dois arquivos. Nesses casos, vale a do arquivo principal. São 9: Brasil 4 (Ederson, Marquinhos, Ibañez e Casemiro), Escócia 4 (McKenna, McGinn, McLean e McTominay) e Estados Unidos 1 (Mark McKenzie).
  - O Brasil fica com 27 jogadores. Os 23 do arquivo principal incluem "Roger", que não está na lista de convocados, e ele é mantido porque também vem das fontes.
  - **Complementos gerados:** só o que ainda faltar até 26, que são 2 jogadores: Estados Unidos 1 e Nova Zelândia 1.
  - Os complementos oficiais não trazem idade nem gols nas fontes. Esses campos ficam sem valor e aparecem como "—", em vez de receber valores inventados. As participações em Copas seguem a convenção atual do gerador: vêm de `../prototipo/js/site.js` quando o nome está lá, e são 0 quando não está.
  - Nenhum técnico é gerado, porque os 48 técnicos oficiais já estão nas fontes.
- Mudanças na entidade `Jogador`, com uma nova migração:
  - ganha o indicador `Gerado`;
  - `Idade` e `Gols` passam a ser anuláveis.

  A relação Seleção → Jogadores (1:N) já existe.

## Capabilities

### New Capabilities
- `selecoes-page`: a página de consulta das seleções participantes, com grade de cards, busca, filtro por grupo e modal com dados da seleção e elenco.

### Modified Capabilities
- `seed-data`:
  - o requisito "Elencos" passa a garantir no mínimo 26 jogadores por seleção. Primeiro usa os convocados oficiais ausentes e, só depois, jogadores gerados. A carga funciona também em bancos já populados;
  - o requisito "Carga idempotente" passa a admitir a etapa de complemento, que insere complementos ausentes e remove gerados excedentes.
- `data-model`: o requisito "Jogadores" passa a registrar se um jogador foi gerado, e idade e gols passam a ser opcionais.

## Impact

- **Código novo:**
  - `Components/Pages/Selecoes/`:
    - `Equipes.razor`, `CartaoTime.razor`, `FiltroTime.razor`, `ModalTime.razor` e `TabelaElencoTime.razor`;
    - os estilos isolados `Equipes.razor.css`, `CartaoTime.razor.css`, `FiltroTime.razor.css`, `ModalTime.razor.css` e `TabelaElencoTime.razor.css`;
    - `FiltroSelecoes.cs`, com a lógica pura de busca e filtro;
  - `Services/ISelecaoService.cs` e `Services/SelecaoService.cs`;
  - `Models/Dtos/SelecaoDtos.cs`;
  - `Models/PosicaoExtensions.cs`, com o método de extensão `ParaTexto()`;
  - `Data/Seed/jogadores_complementares.json`, gerado pelo script.
- **Código alterado:**
  - `Models/Jogador.cs` e `Data/Configurations/JogadorConfiguration.cs`;
  - `Data/Seed/DatabaseSeeder.cs`:
    - a nova etapa que completa os elencos;
    - o record `JogadorSeed` com `Idade` e `Gols` anuláveis e o campo `Gerado`, para ler `jogadores_complementares.json`;
  - `Extensions/ServiceCollectionExtensions.cs`, com o registro do serviço;
  - `tools/seed-generator/gerar_seed.py`, que passa a ler `selecoes_jogadores_convocados.txt` e gerar `jogadores_complementares.json`.
- **Banco:** nova migração `AjustarJogadoresComplemento`. Ela adiciona em `Jogadores` a coluna booleana `Gerado`, com padrão `false`, e torna `Idade` e `Gols` anuláveis.
- **Testes:** novos testes do `SelecaoService`, da lógica de filtro e da etapa de complemento em `PortalCopa26.Tests`.
- **Sem novas dependências:** usa Bootstrap 5, EF Core e SQLite, que já estão no projeto.
