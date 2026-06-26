using System;

namespace Estacionamento.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string PlacaVeiculo { get; set; }
        public int Vaga { get; set; }
        public DateTime HorarioEntrada { get; set; }
        public DateTime? HorarioSaida { get; set; }
        public decimal? ValorTotal { get; set; }
        public string StatusTicket { get; set; }

        public void FinalizarTicket(Veiculo veiculo)
        {
            HorarioSaida = DateTime.Now;
            TimeSpan permanencia = HorarioSaida.Value - HorarioEntrada;
            double minutosTotais = permanencia.TotalMinutes;

            if (minutosTotais <= 15)
            {
                ValorTotal = 0;
                return;
            }

            int horasInteiras = (int)permanencia.TotalHours;
            int minutosRestantes = permanencia.Minutes;

            if (minutosRestantes > 30)
            {
                horasInteiras++;
            }
            else if (horasInteiras == 0 && minutosRestantes > 15)
            {
                horasInteiras = 1;
            }

            ValorTotal = veiculo.CalcularCobranca(horasInteiras);
        }
    }
}