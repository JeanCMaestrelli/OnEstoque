# Verificações de Ordens de Compra

Executar na raiz do repositório, com o PostgreSQL de desenvolvimento disponível e as migrations aplicadas:

```powershell
dotnet run --project verification/OrdensCompra/OrdensCompra.Verification.csproj -- --executar
```

A conexão vem dos User Secrets do backend ou de `ConnectionStrings__DefaultConnection`. A execução cria um tenant temporário aleatório após conferir que ele não contém dados. Os registros criados são removidos em um bloco `finally`. Nenhum cadastro ou saldo de outros tenants é alterado.

As verificações cobrem o filtro de autorização, isolamento de tenant e filial, criação e edição pendentes, aprovação, conferência obrigatória, cancelamento de itens, quantidades superiores e inferiores ao pedido, snapshots, fechamento total/parcial/cancelado, bloqueio de alterações após fechamento e exclusão lógica. Também simulam uma falha da entrada para conferir o rollback completo e enviam a mesma sessão simultaneamente para verificar a ausência de entradas duplicadas.

O executável usa o repositório e o método de entrada reais com EF Core e PostgreSQL. Não precisa de uma instância HTTP da API nem de credenciais de login do aplicativo.

Também verifica recebimentos em sessões sucessivas e a regressão da aprovação manual de entrada e saída, incluindo a rejeição de uma segunda aprovação da mesma entrada.
