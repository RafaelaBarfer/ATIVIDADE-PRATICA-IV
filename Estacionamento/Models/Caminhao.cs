using Estacionamento.Enums;

namespace Estacionamento.Models
{
    public class Caminhao : Veiculo
    {
        public override decimal ValorHora => 18.00m;
        public override decimal TaxaAdicional => 25.00m;

        public Caminhao(string placa, string modelo, string cor) : base(placa, modelo, cor)
        {
            Tipo = TipoVeiculo.Caminhao;
        }

        public override decimal CalcularCobranca(double horas)
        {
            return ((decimal)horas * ValorHora) + TaxaAdicional;
        }
    }
}