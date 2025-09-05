using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Dtos.Transacao;
using api_banco.Models;

namespace api_banco.Interfaces
{
    public interface ITransacaoRepository
    {
        Task<List<Transacao>> GetAllAsync();
    Task<List<Transacao>> GetByContaIdAsync(int contaId); 
    Task<Transacao?> GetByIdAsync(int id);
    Task<Transacao> AddAsync(Transacao transacao);
    Task<Transacao?> UpdateAsync(Transacao transacao);
    Task<bool> DeleteAsync(int id);
    }
}