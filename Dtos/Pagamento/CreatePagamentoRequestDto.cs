using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Models;

namespace api_banco.Dtos.Pagamento
{
    public class CreatePagamentoRequestDto
    {
        public int Id { get; set; }
        public string CodigoBarras { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public DateTime DataVencimento { get; set; }
        public DateTime DataPagamento { get; set; }
        
        public int ContaId { get; set; }
        public Conta Conta { get; set; } = null!;
    }
}