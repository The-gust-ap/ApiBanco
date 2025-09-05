using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Dtos.Pagamento;
using api_banco.Models;

namespace api_banco.Mappers
{
    public static class PagamentoMapper
    {
        public static PagamentoDto toPagamentoDto(this Pagamento pagamento)
        {
            return new PagamentoDto
            {
                Id = pagamento.Id,
                CodigoBarras = pagamento.CodigoBarras,
                Valor = pagamento.Valor,
                DataPagamento = pagamento.DataPagamento,
                DataVencimento = pagamento.DataVencimento,
                Conta = pagamento.Conta,
                ContaId = pagamento.ContaId

            };
        }
        public static Pagamento toCreatePagamento(this CreatePagamentoRequestDto pagamentoDto)
        {
            return new Pagamento
            {
                Id = pagamentoDto.Id,
                Valor = pagamentoDto.Valor,
                DataPagamento = pagamentoDto.DataPagamento,
                DataVencimento = pagamentoDto.DataVencimento,
                CodigoBarras = pagamentoDto.CodigoBarras,
                Conta = pagamentoDto.Conta,
                ContaId = pagamentoDto.ContaId
            };
        }
    }
}