using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Data;
using api_banco.Dtos.Contas;
using api_banco.Interfaces;
using api_banco.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace api_banco.Repositorios
{
    public class ContaRepository : IContaRepository
{
    private readonly ApplicationDbContext _context;

    public ContaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Conta> AddAsync(Conta conta)
    {
        await _context.Contas.AddAsync(conta);
        await _context.SaveChangesAsync();
        return conta;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var conta = await _context.Contas.FindAsync(id);
        if (conta == null) return false;

        _context.Contas.Remove(conta);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Conta>> GetAllAsync()
    {
        return await _context.Contas.ToListAsync();
    }

    public async Task<Conta?> GetByIdAsync(int id)
    {
        return await _context.Contas.FindAsync(id);
    }

    public async Task<Conta?> UpdateAsync(Conta conta)
    {
        var existing = await _context.Contas.FindAsync(conta.Id);
        if (existing == null) return null;

        _context.Entry(existing).CurrentValues.SetValues(conta);
        await _context.SaveChangesAsync();
        return existing;
    }
}

}