using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Dtos.Contas;
using api_banco.Models;


namespace api_banco.Mappers
{
    public static class ContaMapper
    {
        public static ContaDto ToContaDto(this Conta contaModel)
        {
            return new ContaDto
            {
                Id = contaModel.Id,
                NumeroConta = contaModel.NumeroConta,
                Saldo = contaModel.Saldo,
                Limite = contaModel.Limite,
                Cliente = contaModel.Cliente
            };
        }
        public static Conta ToContaCreateDTo(this CreateContaRequestDto contaDto) {
            return new Conta
            {
                NumeroConta = contaDto.NumeroConta,
                Saldo = contaDto.Saldo,
                Limite = contaDto.Limite,
                Cliente = contaDto.Cliente
            };
        }
    }
}