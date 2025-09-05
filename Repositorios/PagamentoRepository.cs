using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Data;
using api_banco.Dtos.Pagamento;
using api_banco.Interfaces;
using api_banco.Models;
using Microsoft.EntityFrameworkCore;

namespace api_banco.Repositorios
{
 public class PagamentoRepository : IPagamentoRepository
{
    private readonly ApplicationDbContext _context;

    public PagamentoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Pagamento> AddAsync(Pagamento pagamento)
    {
        await _context.Pagamentos.AddAsync(pagamento);
        await _context.SaveChangesAsync();
        return pagamento;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var pagamento = await _context.Pagamentos.FindAsync(id);
        if (pagamento == null) return false;

        _context.Pagamentos.Remove(pagamento);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Pagamento>> GetAllAsync()
    {
        return await _context.Pagamentos.ToListAsync();
    }

        public Task<List<Pagamento>> GetByContaIdAsync(int contaId)
        {
            throw new NotImplementedException();
        }

        public async Task<Pagamento?> GetByIdAsync(int id)
    {
        return await _context.Pagamentos.FindAsync(id);
    }

    public async Task<Pagamento?> UpdateAsync(Pagamento pagamento)
    {
        var existing = await _context.Pagamentos.FindAsync(pagamento.Id);
        if (existing == null) return null;

        _context.Entry(existing).CurrentValues.SetValues(pagamento);
        await _context.SaveChangesAsync();
        return existing;
    }
}


}