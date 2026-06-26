using System;
using Estacionamento.Models;
using Estacionamento.Repositories;
using Estacionamento.Enums;

namespace Estacionamento
{
    class Program
    {
        static VeiculoRepository veiculoRepo = new VeiculoRepository();
        static TicketRepository ticketRepo = new TicketRepository();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== CONTROLE DE ESTACIONAMENTO PRIVADO ===");
                Console.WriteLine("1 - Registrar Entrada de Veículo");
                Console.WriteLine("2 - Registrar Saída e Pagamento");
                Console.WriteLine("3 - Sair");
                Console.Write("Selecione a opção desejada: ");

                string opcao = Console.ReadLine();

                try
                {
                    switch (opcao)
                    {
                        case "1":
                            ProcessarEntrada();
                            break;
                        case "2":
                            ProcessarSaida();
                            break;
                        case "3":
                            return;
                        default:
                            Console.WriteLine("Opção incorreta. Tente novamente.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n[EXCEÇÃO] {ex.Message}");
                    Console.ResetColor();
                }

                Console.WriteLine("\nPressione qualquer tecla para retornar ao menu principal...");
                Console.ReadKey();
            }
        }

        static void ProcessarEntrada()
        {
            Console.Write("\nDigite a placa do veículo: ");
            string placa = Console.ReadLine().ToUpper();

            Veiculo veiculo = veiculoRepo.BuscarPorPlaca(placa);

            if (veiculo == null)
            {
                Console.WriteLine("Veículo novo! Preencha os dados cadastrais:");
                Console.Write("Modelo: ");
                string modelo = Console.ReadLine();
                Console.Write("Cor: ");
                string cor = Console.ReadLine();
                Console.Write("Tipo (0 - Moto [R$5], 1 - Carro [R$10], 2 - Caminhão [R$18 + Taxa]): ");
                TipoVeiculo tipo = (TipoVeiculo)Convert.ToInt32(Console.ReadLine());

                veiculo = tipo switch
                {
                    TipoVeiculo.Moto => new Moto(placa, modelo, cor),
                    TipoVeiculo.Carro => new Carro(placa, modelo, cor),
                    TipoVeiculo.Caminhao => new Caminhao(placa, modelo, cor),
                    _ => throw new Exception("Tipo de veículo não identificado.")
                };

                veiculoRepo.Salvar(veiculo);
                Console.WriteLine("Veículo adicionado com sucesso no banco de dados!");
            }

            if (ticketRepo.BuscarAtivoPorPlaca(placa) != null)
            {
                throw new Exception("Erro de consistência: O veículo informado já possui uma vaga aberta.");
            }

            Random rand = new Random();
            Ticket novoTicket = new Ticket
            {
                PlacaVeiculo = veiculo.Placa,
                Vaga = rand.Next(1, 150),
                HorarioEntrada = DateTime.Now,
                StatusTicket = "Aberto"
            };

            ticketRepo.CriarTicket(novoTicket);
            Console.WriteLine($"\nEntrada Confirmada! Vaga ocupada: {novoTicket.Vaga} | Hora: {novoTicket.HorarioEntrada}");
        }

        static void ProcessarSaida()
        {
            Console.Write("\nInforme a placa do veículo em saída: ");
            string placa = Console.ReadLine().ToUpper();

            Ticket ticket = ticketRepo.BuscarAtivoPorPlaca(placa);
            if (ticket == null)
            {
                throw new Exception("Nenhum registro de entrada ativo para esta placa.");
            }

            Veiculo veiculo = veiculoRepo.BuscarPorPlaca(placa);

            ticket.FinalizarTicket(veiculo);

            Console.WriteLine($"\n=== DETALHES DE COBRANÇA ===");
            Console.WriteLine($"Entrada: {ticket.HorarioEntrada} | Saída: {ticket.HorarioSaida}");
            Console.WriteLine($"Total cobrado: R$ {ticket.ValorTotal:F2}");

            if (ticket.ValorTotal > 0)
            {
                Console.Write("\nEscolha a forma de pagamento (0 - Dinheiro, 1 - Cartão): ");
                TipoPagamento tipoPgto = (TipoPagamento)Convert.ToInt32(Console.ReadLine());

                Console.Write("Valor entregue pelo cliente: R$ ");
                decimal valorInserido = Convert.ToDecimal(Console.ReadLine());

                Pagamento pagamento = new Pagamento
                {
                    TicketId = ticket.Id,
                    Tipo = tipoPgto,
                    ValorPago = valorInserido,
                    DataHoraPagamento = DateTime.Now
                };

                if (!pagamento.ValidarValor(ticket.ValorTotal.Value))
                {
                    throw new Exception("Operação cancelada: O valor pago é menor do que a cobrança total.");
                }

                ticketRepo.RegistrarPagamentoESaida(ticket, pagamento);

                if (valorInserido > ticket.ValorTotal.Value)
                {
                    Console.WriteLine($"Troco calculado: R$ {(valorInserido - ticket.ValorTotal.Value):F2}");
                }
            }
            else
            {
                Pagamento cortesia = new Pagamento
                {
                    TicketId = ticket.Id,
                    Tipo = TipoPagamento.Dinheiro,
                    ValorPago = 0,
                    DataHoraPagamento = DateTime.Now
                };
                ticketRepo.RegistrarPagamentoESaida(ticket, cortesia);
                Console.WriteLine("Saída isenta! Permanência dentro dos limites de tolerância.");
            }

            Console.WriteLine("Transação realizada e vaga liberada com sucesso!");
        }
    }
}