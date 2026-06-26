using Estacionamento.Enums;

namespace Estacionamento.Models
{
    public abstract class Veiculo
    {
        public string Placa { get; set; }
        public string Modelo { get; set; }
        public string Cor { get; set; }
        public TipoVeiculo Tipo { get; protected set; }

        public abstract decimal ValorHora { get; }
        public abstract decimal TaxaAdicional { get; }

        protected Veiculo(string placa, string modelo, string cor)
        {
            Placa = placa;
            Modelo = modelo;
            Cor = cor;
        }

        public abstract decimal CalcularCobranca(double horas);
    }
}