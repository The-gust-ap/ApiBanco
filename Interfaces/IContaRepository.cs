using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Dtos.Contas;
using api_banco.Models;

namespace api_banco.Interfaces
{
    public interface IContaRepository
    {
    Task<List<Conta>> GetAllAsync();
    Task<Conta?> GetByIdAsync(int id);
    Task<Conta> AddAsync(Conta conta);
    Task<Conta?> UpdateAsync(Conta conta);
    Task<bool> DeleteAsync(int id);
    }   
}