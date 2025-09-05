using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Dtos.Transacao;
using api_banco.Models;

namespace api_banco.Mappers
{
    public static class TransacaoMapper
    {
        public static TransacaoDto toTransacaoDto(this Transacao transacao)
        {
            return new TransacaoDto
            {
                Id = transacao.Id,
                Data = transacao.Data,
                Tipo = transacao.Tipo,
                Valor = transacao.Valor,
                ContaOrigemId = transacao.ContaOrigemId,
                ContaDestinoId = transacao.ContaDestinoId,
                ContaOrigem = transacao.ContaDestino,
                ContaDestino = transacao.ContaDestino
                                
            };
            
        }
    }
}