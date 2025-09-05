using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Dtos.Investimento;
using api_banco.Models;

namespace api_banco.Interfaces
{
    public interface IInvestimentoRepository
    {
    Task<List<Investimento>> GetAllAsync();
    Task<Investimento?> GetByIdAsync(int id);
    Task<Investimento> AddAsync(Investimento investimento);
    Task<Investimento?> UpdateAsync(Investimento investimento);
    Task<bool> DeleteAsync(int id);
    }
}