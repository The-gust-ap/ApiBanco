using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Dtos.Emprestimo;
using api_banco.Models;

namespace api_banco.Mappers
{
    public static class EmprestimoMapper
    {
        public static EmprestimoDto toEmprestimoDto(this Emprestimo emprestimo)
        {
            return new EmprestimoDto
            {
                Id = emprestimo.Id,
                Valor = emprestimo.Valor,
                Taxa = emprestimo.Taxa,
                Conta = emprestimo.Conta,
                ContaId = emprestimo.ContaId,
                DataFim = emprestimo.DataFim,
                DataInicio = emprestimo.DataInicio,

            };
        }
        public static Emprestimo toEmprestimoCreate(this CreateEmprestimoRequestDto emprestimoDto) {
            return new Emprestimo
            {
                Id = emprestimoDto.Id,
                Valor = emprestimoDto.Valor,
                Taxa = emprestimoDto.Taxa,
                Conta = emprestimoDto.Conta,
                ContaId = emprestimoDto.ContaId,
                DataFim = emprestimoDto.DataFim,
                DataInicio = emprestimoDto.DataInicio    
            };
        }
    }
}