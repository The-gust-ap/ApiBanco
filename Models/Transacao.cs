using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Enums;

namespace api_banco.Models
{
    
    public class Transacao
    {
        public int Id { get; set; }
        public TipoTransacao Tipo { get; set; }

        [Column(TypeName = "decimal (18,2)")]
        public decimal Valor { get; set; }
        public int ContaOrigemId { get; set; }
        public int ContaDestinoId { get; set; }

        public DateTime Data { get; set; } = DateTime.Now;
        public Conta ContaOrigem { get; set; } = null!;
        public Conta ContaDestino { get; set; } = null!;
        

    }
}