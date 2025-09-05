using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Models;

namespace api_banco.Dtos.Emprestimo
{
    public class UpdateEmprestimoRequestDto
    {
        public int Id { get; set; }
        public decimal Valor { get; set; }
        public decimal Taxa { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        
        public int ContaId { get; set; }
        public Conta Conta { get; set; } = null!;
    }
}