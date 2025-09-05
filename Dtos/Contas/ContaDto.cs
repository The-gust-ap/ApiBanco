using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Models;

namespace api_banco.Dtos.Contas

{
    public class ContaDto
    {
        public int Id { get; set; }
        public string NumeroConta { get; set; } = string.Empty;
        public decimal Saldo { get; set; }
        public decimal Limite { get; set; }

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!;
    }
}
