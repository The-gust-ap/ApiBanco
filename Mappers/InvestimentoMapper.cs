using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Dtos.Investimento;
using api_banco.Models;

namespace api_banco.Mappers
{
    public static class InvestimentoMapper
    {
        public static InvestimentoDto toInvestimentoDto(this Investimento investimento)
        {
            return new InvestimentoDto
            {
                Id = investimento.Id,
                Valor = investimento.Valor,
                Taxa = investimento.Taxa,
                DataAplicacao = investimento.DataAplicacao,
                Conta = investimento.Conta,
                ContaId = investimento.ContaId
            };
        }
        public static Investimento toInvestimentoCreate(this CreateInvestimentoRequestDto investimentoDto)
        {
            return new Investimento
            {
                Id = investimentoDto.Id,
                Valor = investimentoDto.Valor,
                Taxa = investimentoDto.Taxa,
                DataAplicacao = investimentoDto.DataAplicacao,
                Conta = investimentoDto.Conta,
                ContaId = investimentoDto.ContaId
            };
        }
        
    }
}