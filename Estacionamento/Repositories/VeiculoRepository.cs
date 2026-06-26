using System;
using Microsoft.Data.SqlClient;
using Estacionamento.Data;
using Estacionamento.Models;
using Estacionamento.Enums;

namespace Estacionamento.Repositories
{
    public class VeiculoRepository
    {
        public void Salvar(Veiculo veiculo)
        {
            try
            {
                using (var conn = new SqlConnection(Conexao.StringConexao))
                {
                    conn.Open();
                    var cmd = new SqlCommand("INSERT INTO Veiculos (Placa, Modelo, Cor, TipoVeiculo) VALUES (@Placa, @Modelo, @Cor, @Tipo)", conn);
                    cmd.Parameters.AddWithValue("@Placa", veiculo.Placa);
                    cmd.Parameters.AddWithValue("@Modelo", veiculo.Modelo);
                    cmd.Parameters.AddWithValue("@Cor", veiculo.Cor);
                    cmd.Parameters.AddWithValue("@Tipo", (int)veiculo.Tipo);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro nas regras/banco ao cadastrar veículo: {ex.Message}");
            }
        }

        public Veiculo BuscarPorPlaca(string placa)
        {
            using (var conn = new SqlConnection(Conexao.StringConexao))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Veiculos WHERE Placa = @Placa", conn);
                cmd.Parameters.AddWithValue("@Placa", placa);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        var modelo = reader["Modelo"].ToString();
                        var cor = reader["Cor"].ToString();
                        var tipo = (TipoVeiculo)Convert.ToInt32(reader["TipoVeiculo"]);

                        return tipo switch
                        {
                            TipoVeiculo.Moto => new Moto(placa, modelo, cor),
                            TipoVeiculo.Carro => new Carro(placa, modelo, cor),
                            TipoVeiculo.Caminhao => new Caminhao(placa, modelo, cor),
                            _ => null
                        };
                    }
                }
            }
            return null;
        }
    }
}