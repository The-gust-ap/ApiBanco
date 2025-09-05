using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Dtos.Clientes;
using api_banco.Dtos.Contas;
using api_banco.Models;

namespace api_banco.Mappers
{
    public static class ClienteMapper
    {
        public static ClienteDto toClienteDto(this Cliente clienteModel)
        {
            return new ClienteDto
            {
                Id = clienteModel.Id,
                Nome = clienteModel.Nome,
                Cpf = clienteModel.Cpf,
                Email = clienteModel.Email,
                Senha = clienteModel.Senha
            };
        }
        public static Cliente toClienteCreateDto(this CreateClienteRequestDto clienteDto)
        {
            return new Cliente
            {
                Id = clienteDto.Id,
                Cpf = clienteDto.Cpf,
                Email = clienteDto.Email,
                Nome = clienteDto.Nome,
                Senha = clienteDto.Senha
            };
            
        }
    }
}