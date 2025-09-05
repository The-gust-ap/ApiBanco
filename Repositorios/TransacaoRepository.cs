using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Data;
using api_banco.Dtos.Transacao;
using api_banco.Interfaces;
using api_banco.Models;
using Microsoft.EntityFrameworkCore;

namespace api_banco.Repositorios
{public class TransacaoRepository : ITransacaoRepository
{
    private readonly ApplicationDbContext _context; 

    public TransacaoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Transacao> AddAsync(Transacao transacao)
    {
        await _context.HistoricosTransacoes.AddAsync(transacao);
        await _context.SaveChangesAsync();
        return transacao;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var transacao = await _context.HistoricosTransacoes.FindAsync(id);
        if (transacao == null) return false;

        _context.HistoricosTransacoes.Remove(transacao);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Transacao>> GetAllAsync()
    {
        return await _context.HistoricosTransacoes.ToListAsync();
    }

    public async Task<Transacao?> GetByIdAsync(int id)
    {
        return await _context.HistoricosTransacoes.FindAsync(id);
    }

    // 🔹 usado no extrato
    public async Task<List<Transacao>> GetByContaIdAsync(int contaId)
    {
        return await _context.HistoricosTransacoes
            .Where(t => t.ContaOrigemId == contaId || t.ContaDestinoId == contaId)
            .OrderByDescending(t => t.Data)
            .ToListAsync();
    }

    public async Task<Transacao?> UpdateAsync(Transacao transacao)
    {
        var existing = await _context.HistoricosTransacoes.FindAsync(transacao.Id);
        if (existing == null) return null;

        _context.Entry(existing).CurrentValues.SetValues(transacao);
        await _context.SaveChangesAsync();
        return existing;
    }
}

    
    }
