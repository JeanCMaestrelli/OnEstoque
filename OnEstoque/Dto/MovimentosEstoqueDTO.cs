using OnEstoque.Models;
using System.ComponentModel.DataAnnotations;

namespace OnEstoque.Dto
{
    public enum MovimentoTipo
    {
        Entrada = 1,
        Saida = 2,
        Retorno = 3,
        Ajuste = 4,
        Transferencia = 5
    }

    public class MovimentosEstoqueDTO : IValidatableObject
    {
        public int Id { get; set; }

        [Required]
        public int TenantId { get; set; }

        [Required]
        public int FilialId { get; set; }

        [Required]
        [Range(1, 5)]
        public int MovimentoTipoId { get; set; }

        public int IdOC { get; set; } = 0;

        public int IdOE { get; set; } = 0;

        // Obrigatorio quando MovimentoTipoId = 5
        public int? FilialTransferenciaId { get; set; }

        public int AprovStatusId { get; set; }

        public string? Motivo { get; set; }

        // Controle de auditoria
        public DateTime? CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }

        [Required]
        [MinLength(1)]
        public List<MovimentoEstoqueItemDto> Itens { get; set; } = new();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var tipo = (MovimentoTipo)MovimentoTipoId;

            if (tipo == MovimentoTipo.Transferencia)
            {
                if (!FilialTransferenciaId.HasValue || FilialTransferenciaId.Value <= 0)
                {
                    yield return new ValidationResult(
                        "Filial Transferencia e obrigatória.",
                        new[] { nameof(FilialTransferenciaId) });
                }

                if (FilialTransferenciaId == FilialId)
                {
                    yield return new ValidationResult(
                        "Filial de transferencia deve ser diferente da filial de origem.",
                        new[] { nameof(FilialTransferenciaId), nameof(FilialId) });
                }
            }

            // Tipos em que fornecedor nao e obrigatorio na UI: Saida (2) e Transferencia (5)
            if (tipo == MovimentoTipo.Saida || tipo == MovimentoTipo.Transferencia || tipo == MovimentoTipo.Ajuste || tipo == MovimentoTipo.Retorno)
            {
                if (Itens.Any(i => i.FornecedorId.HasValue && i.FornecedorId.Value > 0))
                {
                    yield return new ValidationResult(
                        "FornecedorId nao deve ser informado para saida/transferencia.",
                        new[] { nameof(Itens) });
                }
            }
            else
            {
                if (Itens.Any(i => !i.FornecedorId.HasValue || i.FornecedorId.Value <= 0))
                {
                    yield return new ValidationResult(
                        "FornecedorId e obrigatorio para este tipo de movimento.",
                        new[] { nameof(Itens) });
                }
            }
        }
    }

    public class MovimentoEstoqueItemDto
    {
        public int Id { get; set; }

        public int MovimentosEstoqueId { get; set; } 

        [Required]
        public int InsumoId { get; set; }

        // Nullable por regra de negocio (saida e transferencia nao exigem)
        public int? FornecedorId { get; set; }

        public int UnidadeId { get; set; }

        [Required]
        public decimal Quantidade { get; set; }

        [Required]
        public decimal QuantidadeAtual { get; set; }

        [Required]
        public decimal ValorUnitario { get; set; }

    }
}
