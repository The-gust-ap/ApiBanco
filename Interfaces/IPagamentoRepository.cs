using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Dtos.Pagamento;
using api_banco.Models;

namespace api_banco.Interfaces
{
    public interface IPagamentoRepository
{
    Task<List<Pagamento>> GetAllAsync();
    Task<List<Pagamento>> GetByContaIdAsync(int contaId);
    Task<Pagamento?> GetByIdAsync(int id);
    Task<Pagamento> AddAsync(Pagamento pagamento);
    Task<Pagamento?> UpdateAsync(Pagamento pagamento);
    Task<bool> DeleteAsync(int id);
}

}