using System;
using System.Windows.Forms;
using Estacionamento.Models;
using Estacionamento.Repositories;
using Estacionamento.Enums;

namespace Estacionamento
{
    public partial class FormPrincipal : Form
    {
        private readonly VeiculoRepository _veiculoRepository = new VeiculoRepository();
        private readonly TicketRepository _ticketRepository = new TicketRepository();
        private Ticket _ticketAtual;

        public FormPrincipal()
        {
            InitializeComponent();
            CarregarTiposVeiculo();
            CarregarFormasPagamento();
        }

        private void CarregarTiposVeiculo()
        {
            cmbTipoVeiculo.Items.Clear();
            cmbTipoVeiculo.Items.Add("Carro");      
            cmbTipoVeiculo.Items.Add("Moto");       
            cmbTipoVeiculo.Items.Add("Caminhão");   
            cmbTipoVeiculo.SelectedIndex = 0;
        }

        private void CarregarFormasPagamento()
        {
            cmbPagamento.Items.Clear();
            cmbPagamento.Items.Add("Dinheiro"); 
            cmbPagamento.Items.Add("Pix");      
            cmbPagamento.SelectedIndex = 0;
        }

        private void btnRegistrarEntrada_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPlaca.Text))
                {
                    MessageBox.Show("Por favor, digite a placa do veículo.");
                    return;
                }

                Veiculo veiculo;
                TipoVeiculo tipo = (TipoVeiculo)cmbTipoVeiculo.SelectedIndex;

                if (tipo == TipoVeiculo.Carro) veiculo = new Carro();
                else if (tipo == TipoVeiculo.Moto) veiculo = new Moto();
                else veiculo = new Caminhao();

                veiculo.Placa = txtPlaca.Text.Trim().ToUpper();
                veiculo.Modelo = txtModelo.Text.Trim();
                veiculo.Cor = txtCor.Text.Trim();

                veiculo = _veiculoRepository.CadastrarOuBuscar(veiculo);

                Ticket novoTicket = new Ticket
                {
                    Veiculo = veiculo,
                    Vaga = "A1",
                    Entrada = DateTime.Now,
                    Status = "Aberto"
                };

                _ticketRepository.CriarTicket(novoTicket);

                
                MessageBox.Show($"Entrada registrada com sucesso!\nTicket número: {novoTicket.Id}\nHorário de Entrada: {novoTicket.Entrada:dd/MM/yyyy HH:mm}", "Sucesso!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtPlaca.Clear(); txtModelo.Clear(); txtCor.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao registrar entrada: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscarTicket_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPlaca.Text))
                {
                    MessageBox.Show("Por favor, digite a PLACA no campo de texto para pesquisar a saída.", "Aviso");
                    return;
                }

                _ticketAtual = _ticketRepository.BuscarTicketAberto(txtPlaca.Text.Trim().ToUpper());

                if (_ticketAtual != null)
                {
                    _ticketAtual.Saida = DateTime.Now;
                    decimal valorTotal = _ticketAtual.CalcularTotal();

                    txtIdTicket.Text = _ticketAtual.Id.ToString();
                    txtModelo.Text = _ticketAtual.Veiculo.Modelo;
                    txtCor.Text = _ticketAtual.Veiculo.Cor;
                    lblValorTotal.Text = $"Total a pagar: R$ {valorTotal:F2}";

                    
                    TimeSpan tempoGasto = _ticketAtual.Saida.Value - _ticketAtual.Entrada;
                    string tempoFormatado = $"{(int)tempoGasto.TotalHours:D2}h {tempoGasto.Minutes:D2}m";

                    MessageBox.Show($"Veículo encontrado!\nEntrada: {_ticketAtual.Entrada:HH:mm}\nSaída: {_ticketAtual.Saida.Value:HH:mm}\nTempo total: {tempoFormatado}", "Detalhes da Cobrança", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Nenhum ticket aberto encontrado para esta placa.", "Informação");
                    lblValorTotal.Text = "Total a pagar: R$ 0,00";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar ticket: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPagar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_ticketAtual == null)
                {
                    MessageBox.Show("Busque um veículo pela placa antes de confirmar a saída e o pagamento.");
                    return;
                }

                decimal valorCobrado = _ticketAtual.CalcularTotal();

                Pagamento novoPagamento = new Pagamento
                {
                    TicketId = _ticketAtual.Id,
                    Tipo = (TipoPagamento)cmbPagamento.SelectedIndex,
                    ValorPago = valorCobrado,
                    DataHora = DateTime.Now
                };

                novoPagamento.Validar(valorCobrado);
                _ticketRepository.AtualizarSaida(_ticketAtual, novoPagamento);

                MessageBox.Show("Pagamento efetuado e veículo retirado com sucesso!", "Sucesso!");

                txtIdTicket.Clear(); txtPlaca.Clear(); txtModelo.Clear(); txtCor.Clear();
                lblValorTotal.Text = "Total a pagar: R$ 0,00";
                _ticketAtual = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao efetuar pagamento: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}