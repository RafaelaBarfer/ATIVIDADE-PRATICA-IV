using System;
using Microsoft.Data.SqlClient;
using Estacionamento.Data;
using Estacionamento.Models;

namespace Estacionamento.Repositories
{
    public class TicketRepository
    {
        public void CriarTicket(Ticket ticket)
        {
            try
            {
                using (var conn = new SqlConnection(Conexao.StringConexao))
                {
                    conn.Open();
                    var cmd = new SqlCommand(
                        "INSERT INTO Tickets (PlacaVeiculo, Vaga, HorarioEntrada, StatusTicket) VALUES (@Placa, @Vaga, @Entrada, @Status)", conn);
                    cmd.Parameters.AddWithValue("@Placa", ticket.PlacaVeiculo);
                    cmd.Parameters.AddWithValue("@Vaga", ticket.Vaga);
                    cmd.Parameters.AddWithValue("@Entrada", ticket.HorarioEntrada);
                    cmd.Parameters.AddWithValue("@Status", ticket.StatusTicket);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao gerar ticket de entrada: {ex.Message}");
            }
        }

        public Ticket BuscarAtivoPorPlaca(string placa)
        {
            using (var conn = new SqlConnection(Conexao.StringConexao))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Tickets WHERE PlacaVeiculo = @Placa AND StatusTicket = 'Aberto'", conn);
                cmd.Parameters.AddWithValue("@Placa", placa);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Ticket
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            PlacaVeiculo = reader["PlacaVeiculo"].ToString(),
                            Vaga = Convert.ToInt32(reader["Vaga"]),
                            HorarioEntrada = Convert.ToDateTime(reader["HorarioEntrada"]),
                            StatusTicket = reader["StatusTicket"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        public void RegistrarPagamentoESaida(Ticket ticket, Pagamento pagamento)
        {
            using (var conn = new SqlConnection(Conexao.StringConexao))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        var cmdTicket = new SqlCommand(
                            "UPDATE Tickets SET HorarioSaida = @Saida, ValorTotal = @Valor, StatusTicket = 'Pago' WHERE Id = @Id", conn, transaction);
                        cmdTicket.Parameters.AddWithValue("@Saida", ticket.HorarioSaida);
                        cmdTicket.Parameters.AddWithValue("@Valor", ticket.ValorTotal);
                        cmdTicket.Parameters.AddWithValue("@Id", ticket.Id);
                        cmdTicket.ExecuteNonQuery();

                        var cmdPgto = new SqlCommand(
                            "INSERT INTO Pagamentos (TicketId, TipoPagamento, ValorPago, DataHoraPagamento) VALUES (@TicketId, @Tipo, @Valor, @Data)", conn, transaction);
                        cmdPgto.Parameters.AddWithValue("@TicketId", ticket.Id);
                        cmdPgto.Parameters.AddWithValue("@Tipo", (int)pagamento.Tipo);
                        cmdPgto.Parameters.AddWithValue("@Valor", pagamento.ValorPago);
                        cmdPgto.Parameters.AddWithValue("@Data", pagamento.DataHoraPagamento);
                        cmdPgto.ExecuteNonQuery();

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception($"Falha crítica na transação de pagamento: {ex.Message}");
                    }
                }
            }
        }
    }
}