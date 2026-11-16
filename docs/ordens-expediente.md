# Seções e ordens de expediente

## Escopo e permissões

Cada filial possui suas próprias seções e saldos. `CAD_SECOES` usa as permissões usuais Ler/Salvar/Editar/Excluir. A migration registra essa tela no catálogo; os administradores atribuem as permissões no Cadastro de Perfis. É necessário renovar o login após alterar permissões, pois o sistema utiliza claims assinadas.

`CAD_OE_Ler` dá acesso operacional para criar OE, abastecer, transferir, devolver, registrar perdas e prestar contas. `AprovaOE` também permite consultar o fluxo e é obrigatório para aprovação, fechamento, reabertura, estornos e ajustes posteriores. Somente o criador ou um aprovador edita/cancela a pendente. Não são criadas roles novas.

Todas as consultas e operações resolvem usuário e tenant pelas claims. Filiais e referências de seção/insumo são validadas no backend; `VerFiliais` controla a troca de filial. Ações de escrita mantêm a proteção CSRF existente.

## Status e ciclo

IDs conferidos no banco: 1 Pendente, 2 Aberto, 3 Fechado. A migration acrescenta 4 Cancelado.

- Uma única OE de status 1 ou 2 por filial, protegida por índice único parcial no PostgreSQL e lock transacional.
- Criar/editar a pendente não movimenta estoque. Saldos positivos das seções são incluídos automaticamente. A permanência é atualizada novamente na aprovação, considerando eventuais ajustes posteriores à criação.
- Na criação e edição, use `Adicionar abastecimento` para incluir o insumo preenchido na lista. Se houver insumo ou quantidade ainda preenchidos, o salvamento é bloqueado com uma orientação; adicione o item ou limpe os campos para continuar.
- A aprovação exige confirmar as quantidades atendidas por seção. A soma por insumo não pode ultrapassar o estoque. O atendido não pode superar o solicitado. Faltas são preservadas por item; zero em todos os itens é permitido.
- Cancelamento exige motivo e só é permitido antes da aprovação. Aprovadas sempre passam pelo fechamento normal.
- Seções não podem ser excluídas/inativadas com saldo ou participação em OE pendente/aberta. Exclusão é lógica e manutenção tem histórico próprio.

## Saldos, movimentos e consumo

`SecoesSaldos` é o saldo permanente da seção; itens da OE são o registro do expediente. Durante a operação o saldo é contábil: o uso físico só é apurado ao prestar contas.

- Aprovação e abastecimento adicional: saída do estoque (tipo existente 8, Saída OE) e entrada no saldo da seção.
- Transferência entre seções: saída da origem e entrada no destino, sem movimentar o depósito.
- Devolução durante o expediente: entrada no estoque (tipo existente 3, Retorno OE), imediata.
- Perda durante o expediente: baixa imediata na seção com motivo obrigatório.
- As entradas e saídas usam os métodos existentes `MovimentosEstoqueRepository.Entrada` e `Saida`, responsáveis por custo e indicadores do estoque. O vínculo `IdOE` identifica a origem; o evento relaciona o movimento gerado.
- Abastecimentos e devoluções automáticos não representam nova aprovação pelo aprovador original. A OE preserva quem a aprovou; cada evento e movimento identifica quem executou a operação.

Disponível para prestar contas = saldo inicial + abastecimentos + transferências recebidas - transferências enviadas - devoluções já efetivadas - perdas já efetivadas + ajustes.

Consumo = disponível - devolução final - permanência - perda final.

Exemplo: disponibilizado 15 kg, devolução 3 kg, permanência 2 kg e perda 2 kg => consumo 8 kg. Os 2 kg que permanecem passam ao próximo expediente sem outra retirada do depósito.

## Conferência e fechamento

Qualquer operador da filial confere cada seção. Todos os itens devem ter devolução adicional, permanência e perda adicional explicitamente informadas, inclusive zero. Cada perda positiva exige motivo próprio. Não repetir operações já registradas durante o expediente.

Concluir bloqueia a seção, mas não efetiva seus lançamentos finais. O aprovador pode reabrir com motivo; os valores finais são limpos para uma nova contagem, preservando o snapshot anterior. Transferências exigem ambas as seções abertas.

Só o aprovador fecha e todas as seções precisam estar conferidas. O fechamento efetiva as devoluções finais em um movimento agrupado, registra perdas/consumo e mantém a permanência. A transação é integral: qualquer falha desfaz estoque, saldos, conferências e eventos envolvidos. A OE fechada não reabre.

## Estornos e correções

Abastecimento, transferência, devolução e perda podem ser estornados uma única vez por aprovador, com motivo, enquanto OE e seções envolvidas estiverem abertas. O original permanece e o estorno o referencia. É exigido saldo para qualquer saída do estorno, inclusive estoque ao estornar devolução.

Após fechar, ajustes positivos ou negativos no estoque ou na seção são vinculados à OE, sem modificar o fechamento original. Um ajuste na seção durante uma OE posterior aberta também registra o efeito nessa OE e bloqueia se a seção já tiver prestado contas. Se a posterior ainda for pendente, a aprovação recarrega o saldo inicial. Ajustes no estoque reutilizam entrada/saída existentes. Valores de estoque e seção não ficam negativos.

## Consistência e histórico

As operações da filial usam o mesmo advisory lock transacional do estoque. `Versao` exige atualizar uma consulta desatualizada. Cada escrita da OE exige UUID de operação e hash do pedido: reenviar a mesma operação não duplica lançamentos; reutilizar UUID com dados diferentes é rejeitado. O frontend preserva o payload em erros de rede/servidor e permite repetir o mesmo envio.

Os eventos guardam autor, horário, motivo, operações, snapshot de todos os itens/conferências, vínculo ao movimento e ao estorno. A interface exibe códigos de OE, insumos e movimentos; IDs são internos. O fechamento original e os históricos são imutáveis pelo fluxo.

## Arquivos e migration

- Models: `OrdensExpediente.cs`, `OrdensExpedienteItem.cs`, `Secoes.cs`, `SecoesSaldos.cs`, `OrdensExpedienteSecao.cs`, `OrdensExpedienteEvento.cs` e `SecoesHistorico.cs`.
- Mapping: `OrdensExpedienteMapping.cs`, integrado ao `AppDbContext` e às convenções existentes.
- API: controllers `Secoes` e `OrdensExpediente`, repositories próprios, DTOs e `ExpedienteAcesso`.
- Frontend: `SecoesForm.vue`, `OrdensExpedienteForm.vue`, menu Home e chave `CAD_SECOES`.
- Migration: `20261114210530_FluxoOrdensExpedienteSecoes`, cria sete tabelas, índices, constraints, status de cancelamento, tela de seções e triggers de código por tenant. Não remove tabelas existentes.

As operações de OE não podem ser forjadas via cadastro manual de movimentos com `IdOE`. A interface de movimentos passou a expor o método de saída já existente, sem reimplementar a regra de saldo ou indicadores.
