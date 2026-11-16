# Painel da Home

- Seletor de filial limitado pelas claims `TenantId`, `FilialId` e `VerFiliais`.
- API de leitura: `GET /api/Painel/tenant/{tenantId}/filiais` e `GET /api/Painel/tenant/{tenantId}/filial/{filialId}`. Exige `HOME_Ler` pelo filtro global.
- Cada bloco exige sua permissão de origem: `CAD_ESTOQUE_Ler`, `CAD_MOVIMENTOS_ESTOQUE_Ler` e `CAD_OC_Ler` ou `AprovaOC`. Blocos sem acesso retornam `null`, sem expor contagens ou registros.
- Estoque considera os saldos ativos cadastrados na filial e insumos/unidades ativos. Usa `EstoqueIndicador.Calcular`, com saldo, mínimo e ideal do estoque da filial. Exibe até dez insumos para reposição, priorizando críticos.
- Movimentos pendentes são os de status 1 pertencentes à filial, seguindo a listagem existente de movimentos. Compras abertas excluem registros apagados ou fechados; status 1 indica pendência e status 2 indica recebimento.
- Pendências mostram até cinco registros por categoria, dos mais antigos para os mais recentes. Contagens abrangem todos os registros permitidos.
- Navegação transporta filial, status, código do movimento ou ID interno da ordem. A interface exibe códigos. Atalhos de criação respeitam as permissões existentes.
- Listagens de estoque e movimentos receberam filtros opcionais na API antes da paginação, preservando os parâmetros existentes. O código de movimento selecionado pode ser limpo na tela.
- Atualização ao abrir o painel, trocar filial ou clicar em Atualizar. A hora da consulta é exibida; erros têm opção de nova tentativa.
- Nenhuma alteração de schema, migration ou escrita de dados de negócio é necessária.

## Ordens de expediente

- O bloco de expedientes exige `CAD_OE_Ler` ou `AprovaOE`, assim como a tela de OE. Sem acesso, a API retorna o bloco como `null`.
- Todas as consultas filtram tenant autenticado e filial autorizada. Somente OEs não excluídas com status 1 (Pendente) ou 2 (Aberto) entram no resumo.
- Cards mostram OEs pendentes de aprovação e expedientes em andamento. A lista de pendências exibe código da OE, criação/início e, para expedientes abertos, seções conferidas sobre o total participante.
- Quando todas as seções prestaram contas, a lista sinaliza que falta o fechamento da filial. Isso não fecha a OE nem movimenta estoque.
- Cards e registros abrem a tela de OE com a filial/status selecionados e, quando houver uma ordem correspondente, sua modal de consulta. O atalho consulta a OE aberta ou oferece criar uma nova se não houver expediente aberto na filial.

Arquivos principais: `HomeDashboard.vue`, `Home.vue`, `PainelController.cs` e `ApiAuthorizationFilter.cs`. Os três formulários de destino recebem o contexto inicial do painel.
