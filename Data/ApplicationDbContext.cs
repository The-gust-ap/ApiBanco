using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Models;
using Microsoft.EntityFrameworkCore;

namespace api_banco.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions dbContextOptions)
        : base(dbContextOptions)
        {
        }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Conta> Contas { get; set; }
        public DbSet<Transacao> HistoricosTransacoes { get; set; }
        public DbSet<Emprestimo> Emprestimos { get; set; }
        public DbSet<Investimento> Investimentos { get; set; } 
        public DbSet<Pagamento> Pagamentos { get; set; }
        
    }
}