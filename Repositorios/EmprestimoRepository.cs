using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Data;
using api_banco.Dtos.Emprestimo;
using api_banco.Interfaces;
using api_banco.Models;
using Microsoft.EntityFrameworkCore;

namespace api_banco.Repositorios
{
   public class EmprestimoRepository : IEmprestimoRepository
{
    private readonly ApplicationDbContext _context;

    public EmprestimoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Emprestimo> AddAsync(Emprestimo emprestimo)
    {
        await _context.Emprestimos.AddAsync(emprestimo);
        await _context.SaveChangesAsync();
        return emprestimo;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var emprestimo = await _context.Emprestimos.FindAsync(id);
        if (emprestimo == null) return false;

        _context.Emprestimos.Remove(emprestimo);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Emprestimo>> GetAllAsync()
    {
        return await _context.Emprestimos.ToListAsync();
    }

    public async Task<Emprestimo?> GetByIdAsync(int id)
    {
        return await _context.Emprestimos.FindAsync(id);
    }

    public async Task<Emprestimo?> UpdateAsync(Emprestimo emprestimo)
    {
        var existing = await _context.Emprestimos.FindAsync(emprestimo.Id);
        if (existing == null) return null;

        _context.Entry(existing).CurrentValues.SetValues(emprestimo);
        await _context.SaveChangesAsync();
        return existing;
    }
}

}