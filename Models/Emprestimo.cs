using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api_banco.Models
{
    public class Emprestimo
    {
        public int Id { get; set; }
        public decimal Valor { get; set; }
        public int Taxa { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        
        public int ContaId { get; set; }
        public Conta Conta { get; set; } = null!;
    }
}