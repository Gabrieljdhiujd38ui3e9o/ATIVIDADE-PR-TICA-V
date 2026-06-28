using System;

namespace Estacionamento.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public int VeiculoId { get; set; }
        public Veiculo Veiculo { get; set; }
        public string Vaga { get; set; } = "A1";
        public DateTime Entrada { get; set; }
        public DateTime? Saida { get; set; }
        public string Status { get; set; } = "Aberto";

        public decimal CalcularTotal()
        {
            if (Veiculo == null) return 0;
            DateTime fim = Saida ?? DateTime.Now;
            TimeSpan permanencia = fim - Entrada;
            return Veiculo.CalcularValorCobranca(permanencia);
        }
    }
}