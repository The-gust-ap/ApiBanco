using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Data;
using api_banco.Dtos.Investimento;
using api_banco.Interfaces;
using api_banco.Models;
using Microsoft.EntityFrameworkCore;

namespace api_banco.Repositorios
{public class InvestimentoRepository : IInvestimentoRepository
{
    private readonly ApplicationDbContext _context;

    public InvestimentoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Investimento> AddAsync(Investimento investimento)
    {
        await _context.Investimentos.AddAsync(investimento);
        await _context.SaveChangesAsync();
        return investimento;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var investimento = await _context.Investimentos.FindAsync(id);
        if (investimento == null) return false;

        _context.Investimentos.Remove(investimento);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Investimento>> GetAllAsync()
    {
        return await _context.Investimentos.ToListAsync();
    }

    public async Task<Investimento?> GetByIdAsync(int id)
    {
        return await _context.Investimentos.FindAsync(id);
    }

    public async Task<Investimento?> UpdateAsync(Investimento investimento)
    {
        var existing = await _context.Investimentos.FindAsync(investimento.Id);
        if (existing == null) return null;

        _context.Entry(existing).CurrentValues.SetValues(investimento);
        await _context.SaveChangesAsync();
        return existing;
    }
}

}