using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Dtos.Clientes;
using api_banco.Models;

namespace api_sbanco.Interfaces
{
    public interface IClienteRepository
    {
    Task<List<Cliente>> GetAllAsync();
    Task<Cliente?> GetByIdAsync(int id);
    Task<Cliente?> GetByEmailSenhaAsync(string email, string senha); 
    Task<Cliente> AddAsync(Cliente cliente);
    Task<Cliente?> UpdateAsync(Cliente cliente);
    Task<bool> DeleteAsync(int id);
    }
}