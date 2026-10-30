# Ordens de Compra

## Interface e permissões

O menu **Cadastro de Ordens de Compras** carrega `OrdensCompraForm.vue`. A tela usa `GenericModalHeader`, o store de autenticação, o cliente Axios e `useApiRequest` existentes. Os fornecedores e insumos vêm de endpoints da própria ordem para que o cadastro não dependa de permissões de leitura de outras telas.

`AprovaOC` habilita criar, editar, aprovar, conferir, cancelar, excluir uma ordem pendente e fechar. O acesso de leitura de `CAD_OC` continua permitindo consulta sem operação. Filial e usuário são resolvidos pelas claims assinadas. O filtro global valida a rota e a filial, e o repositório aplica novamente os filtros de tenant e filial em consultas e alterações.

Editar e excluir são ações disponíveis somente enquanto a ordem está pendente. A exclusão é lógica e tem snapshot. Após aprovação, as quantidades pedidas permanecem como referência da conferência.

O filtro **Exibir ordens excluídas** inicia desmarcado. A lista e sua contagem excluem esses registros explicitamente, inclusive nos joins que precisam consultar fornecedores arquivados com `IgnoreQueryFilters`. Ao ativar o filtro, as ordens excluídas são identificadas e permitem apenas consulta do cadastro e do histórico; os filtros de tenant e filial continuam obrigatórios.

## Persistência e consistência

`OrdensCompra`, `OrdensCompraItem` e `OrdensCompraHistorico` são mapeadas em `OrdensCompraMapping`. Foi escolhido EF Core para os comandos e consultas deste agregado: o mesmo `AppDbContext` permite gravar ordem, itens, movimento, estoque e snapshot na mesma transação. As consultas usam `AsNoTracking`, projeções e paginação. Dapper continua sendo usado pelos métodos existentes de movimento e consulta do insumo.

Cada alteração da ordem bloqueia sua linha durante a transação e verifica `Versao`. Cada sessão de recebimento usa um UUID e um hash do conteúdo; repetir a mesma sessão retorna seu resultado sem gerar outra entrada. Conteúdos diferentes com o mesmo UUID são rejeitados. O vínculo único `MovimentosEstoqueItens.OrdemCompraItemId` também impede duas entradas para o mesmo item de compra.

Os itens com quantidade recebida maior que zero são agrupados em um movimento de tipo **6 — Entrada OC**, aprovado pelo responsável pela conferência e vinculado pelo campo existente `IdOC`. O repositório chama `IMovimentosEstoqueRepository.Entrada` na mesma transação. Cancelamentos e itens sem conferência não entram nesse movimento. Uma sessão apenas de cancelamentos gera histórico, sem movimento.

O cadastro manual de movimentos não aceita `IdOC` informado pelo cliente: esse vínculo é criado exclusivamente pelo recebimento da ordem.

`Entrada` continua atualizando saldo, custo médio, custo total e indicadores. A regra anterior foi extraída sem alterar seus limites para `EstoqueIndicador.Calcular`, compartilhada com a seleção de insumos. A entrada e a aprovação manual usam transações e bloqueios para evitar atualização concorrente do mesmo saldo. Os triggers de código por tenant usados nas entradas também foram protegidos contra inserções concorrentes.

## Status e histórico

Os IDs foram conferidos no PostgreSQL: 1 Pendente, 2 A Receber, 3 Recebido Parcial, 4 Recebido Total, 5 Cancelado Total e 6 Cancelado Parcial. O fluxo não atribui o ID 6 à ordem.

As sessões mantêm o status 2. Ao fechar, `OrdensCompraFluxo.StatusFinal` escolhe 4 quando todos os itens foram conferidos, não cancelados e recebidos em quantidade igual ou maior que a pedida; escolhe 3 quando houve recebimento com alguma divergência, cancelamento ou item não conferido; escolhe 5 quando nada foi recebido. O fechamento não gera movimento. O cancelamento total encerra imediatamente apenas quando não houve recebimento.

Cada item só pode ser conferido uma vez. Uma quantidade zero explicitamente informada é uma conferência sem entrada de estoque. Quantidades menores deixam a divergência registrada; o saldo faltante não é cancelado automaticamente. A interface permite marcar itens com OK, salvar a sessão ou descartar apenas as alterações ainda não gravadas. Requisições sem resposta definitiva mantêm o UUID e o conteúdo da sessão para uma nova tentativa segura.

`OrdensCompraHistorico` guarda snapshots JSON de criação, edição, aprovação, sessões, cancelamento, exclusão e fechamento, com estado de todos os itens, data, usuário, razão quando informada e movimento vinculado. A consulta apresenta esse histórico em uma aba própria.

## Migration e compatibilidade

Migration: `20261029232530_FluxoOrdensCompra`, com o respectivo Designer e atualização do snapshot. Cria as três tabelas, índices, constraints, triggers e o vínculo dos itens do movimento.

O cadastro de tipo de movimento 10 já estava no banco, mas não estava no snapshot anterior do EF. A inserção gerada foi ajustada para ser idempotente (`ON CONFLICT DO NOTHING`) e preservar o cadastro existente. Os nomes legados dos status no seed diferem na grafia dos rótulos do banco; a tela consulta os rótulos existentes e usa os IDs conferidos.

O executável de regressão está em `verification/OrdensCompra`, com instruções no README.
