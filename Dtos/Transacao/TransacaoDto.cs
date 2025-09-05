using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Enums;
using api_banco.Models;

namespace api_banco.Dtos.Transacao
{
    
    public class TransacaoDto
    {
        public int Id { get; set; }
        public TipoTransacao Tipo { get; set; }

        public decimal Valor { get; set; }
        public int ContaOrigemId { get; set; }
        public int ContaDestinoId { get; set; }

        public DateTime Data { get; set; }
        public Conta ContaOrigem { get; set; } = null!;
        public Conta ContaDestino { get; set; } = null!;
    }
}
