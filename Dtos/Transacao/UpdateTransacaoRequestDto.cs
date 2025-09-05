using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Enums;
using api_banco.Models;

namespace api_banco.Dtos.Transacao
{
    public class UpdateTransacaoRequestDto
    {
        public int Id { get; set; }
        public TipoTransacao tipo { get; set; }

        public decimal valor { get; set; }
        public int ContaOrigemId { get; set; }
        public int ContaDestinoId { get; set; }

        public DateTime data { get; set; }
        public Conta ContaOrigem { get; set; } = null!;
        public Conta ContaDestino { get; set; } = null!;
    }
}