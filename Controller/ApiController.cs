using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api_banco.Dtos.Clientes;
using api_banco.Dtos.Contas;
using api_banco.Dtos.Emprestimo;
using api_banco.Dtos.Pagamento;
using api_banco.Dtos.Transacao;
using api_banco.Interfaces;
using api_banco.Models;
using api_sbanco.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace api_banco.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApiController : ControllerBase
    {
        private readonly IClienteRepository _clienteRepository;
        private readonly IContaRepository _contaRepository;
        private readonly IEmprestimoRepository _emprestimoRepository;
        private readonly ITransacaoRepository _transacaoRepository;
        private readonly IPagamentoRepository _pagamentoRepository;

        public ApiController(
            IContaRepository contaRepository, 
            IClienteRepository clienteRepository, 
            IEmprestimoRepository emprestimoRepository,
            ITransacaoRepository transacaoRepository,
            IPagamentoRepository pagamentoRepository)
        {
            _clienteRepository = clienteRepository;
            _contaRepository = contaRepository;
            _emprestimoRepository = emprestimoRepository;
            _transacaoRepository = transacaoRepository;
            _pagamentoRepository = pagamentoRepository;
        }

        [HttpPost("cadastro")]
        public async Task<IActionResult> Cadastrar(ClienteDto dto)
        {
            var existe = (await _clienteRepository.GetAllAsync())
                .Any(c => c.Email == dto.Email || c.Cpf == dto.Cpf);

            if (existe)
                return BadRequest("Já existe um cliente com esse e-mail ou CPF.");

            var cliente = new Cliente
            {
                Nome = dto.Nome,
                Email = dto.Email,
                Senha = dto.Senha,
                Cpf = dto.Cpf
            };

            await _clienteRepository.AddAsync(cliente);

            var conta = new Conta
            {
                NumeroConta = Guid.NewGuid().ToString().Substring(0, 8),
                Saldo = 0,
                Limite = 1000,
                ClienteId = cliente.Id
            };

            await _contaRepository.AddAsync(conta);

            return Ok(new
            {
                Mensagem = "Cadastro realizado com sucesso!",
                ClienteId = cliente.Id,
                ContaId = conta.Id,
                NumeroConta = conta.NumeroConta
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(ClienteDto clienteDto)
        {
            var cliente = await _clienteRepository.GetByEmailSenhaAsync(clienteDto.Email, clienteDto.Senha);

            if (cliente == null)
                return Unauthorized("Email ou senha inválidos.");

            return Ok("Login realizado com sucesso!");
        }

        [HttpGet("{id}/saldo")]
        public async Task<IActionResult> ConsultarSaldo(int id)
        {
            var conta = await _contaRepository.GetByIdAsync(id);

            if (conta == null)
                return NotFound("Conta não encontrada.");

            return Ok(new { conta.NumeroConta, conta.Saldo });
        }

        
        [HttpGet("{id}/extrato")]
        public async Task<IActionResult> ConsultarExtrato(int id)
        {
            var transacoes = await _transacaoRepository.GetByIdAsync(id);
            return Ok(transacoes);
        }

        [HttpPost("transferir")]
        public async Task<IActionResult> Transferir(TransacaoDto transacaoDto)
        {
            var origem = await _contaRepository.GetByIdAsync(transacaoDto.ContaOrigemId);
            var destino = await _contaRepository.GetByIdAsync(transacaoDto.ContaDestinoId);

            if (origem == null || destino == null)
                return NotFound("Conta origem ou destino não encontrada.");

            if (origem.Saldo < transacaoDto.Valor)
                return BadRequest("Saldo insuficiente.");

            origem.Saldo -= transacaoDto.Valor;
            destino.Saldo += transacaoDto.Valor;

            var transacao = new Transacao
            {
                Valor = transacaoDto.Valor,
                Data = DateTime.Now,
                ContaOrigemId = origem.Id,
                ContaDestinoId = destino.Id,
                Tipo = Enums.TipoTransacao.Transferência
            };

            await _transacaoRepository.AddAsync(transacao);

            return Ok("Transferência realizada com sucesso!");
        }

        [HttpPost("pagar")]
        public async Task<IActionResult> PagarConta(PagamentoDto dto)
        {
            var conta = await _contaRepository.GetByIdAsync(dto.ContaId);

            if (conta == null)
                return NotFound("Conta não encontrada.");

            if (conta.Saldo < dto.Valor)
                return BadRequest("Saldo insuficiente.");

            conta.Saldo -= dto.Valor;

            var pagamento = new Pagamento
            {
                CodigoBarras = dto.CodigoBarras,
                Valor = dto.Valor,
                DataVencimento = dto.DataVencimento,
                DataPagamento = DateTime.Now,
                ContaId = conta.Id
            };

            await _pagamentoRepository.AddAsync(pagamento);

            return Ok("Pagamento realizado com sucesso!");
        }

        [HttpPost("emprestimo")]
        public async Task<IActionResult> ContratarEmprestimo(EmprestimoDto dto)
        {
            var conta = await _contaRepository.GetByIdAsync(dto.ContaId);

            if (conta == null)
                return NotFound("Conta não encontrada.");

            conta.Saldo += dto.Valor;

            var emprestimo = new Emprestimo
            {
                Valor = dto.Valor,
                Taxa = dto.Taxa,
                DataInicio = DateTime.Now,
                DataFim = DateTime.Now.AddMonths(dto.Taxa),
                ContaId = conta.Id
            };

            await _emprestimoRepository.AddAsync(emprestimo);

            return Ok("Empréstimo contratado com sucesso!");
        }

        
        [HttpPut("{id}/atualizar")]
        public async Task<IActionResult> AtualizarConta(int id, UpdateContaRequestDto dto)
        {
            var conta = await _contaRepository.GetByIdAsync(id);

            if (conta == null)
                return NotFound("Conta não encontrada.");

            conta.Limite = dto.Limite;
            await _contaRepository.UpdateAsync(conta);

            return Ok("Dados atualizados com sucesso!");
        }
    }
}
