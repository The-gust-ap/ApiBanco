using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Dtos.Emprestimo;
using api_banco.Models;

namespace api_banco.Interfaces
{
    public interface IEmprestimoRepository
    {
    Task<List<Emprestimo>> GetAllAsync();
    Task<Emprestimo?> GetByIdAsync(int id);
    Task<Emprestimo> AddAsync(Emprestimo emprestimo);
    Task<Emprestimo?> UpdateAsync(Emprestimo emprestimo);
    Task<bool> DeleteAsync(int id);
    }
}