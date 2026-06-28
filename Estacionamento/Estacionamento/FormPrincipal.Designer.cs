namespace Estacionamento
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            label1 = new Label();
            txtPlaca = new TextBox();
            label2 = new Label();
            txtModelo = new TextBox();
            label3 = new Label();
            txtCor = new TextBox();
            label4 = new Label();
            cmbTipoVeiculo = new ComboBox();
            btnRegistrarEntrada = new Button();
            label5 = new Label();
            txtIdTicket = new TextBox();
            btnBuscarTicket = new Button();
            lblValorTotal = new Label();
            label6 = new Label();
            cmbPagamento = new ComboBox();
            btnPagar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 23);
            label1.Name = "label1";
            label1.Size = new Size(121, 20);
            label1.TabIndex = 0;
            label1.Text = "Placa do Veículo:";
            // 
            // txtPlaca
            // 
            txtPlaca.Location = new Point(130, 20);
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(125, 27);
            txtPlaca.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 57);
            label2.Name = "label2";
            label2.Size = new Size(64, 20);
            label2.TabIndex = 2;
            label2.Text = "Modelo:";
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(82, 53);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(125, 27);
            txtModelo.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 94);
            label3.Name = "label3";
            label3.Size = new Size(35, 20);
            label3.TabIndex = 4;
            label3.Text = "Cor:";
            // 
            // txtCor
            // 
            txtCor.Location = new Point(50, 94);
            txtCor.Name = "txtCor";
            txtCor.Size = new Size(125, 27);
            txtCor.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 137);
            label4.Name = "label4";
            label4.Size = new Size(115, 20);
            label4.TabIndex = 6;
            label4.Text = "Tipo de Veículo:";
            // 
            // cmbTipoVeiculo
            // 
            cmbTipoVeiculo.FormattingEnabled = true;
            cmbTipoVeiculo.Location = new Point(130, 134);
            cmbTipoVeiculo.Name = "cmbTipoVeiculo";
            cmbTipoVeiculo.Size = new Size(151, 28);
            cmbTipoVeiculo.TabIndex = 7;
            // 
            // btnRegistrarEntrada
            // 
            btnRegistrarEntrada.BackColor = SystemColors.GradientActiveCaption;
            btnRegistrarEntrada.ForeColor = SystemColors.ControlText;
            btnRegistrarEntrada.Location = new Point(31, 183);
            btnRegistrarEntrada.Name = "btnRegistrarEntrada";
            btnRegistrarEntrada.Size = new Size(144, 29);
            btnRegistrarEntrada.TabIndex = 8;
            btnRegistrarEntrada.Text = "Registrar Entrada";
            btnRegistrarEntrada.UseVisualStyleBackColor = false;
            btnRegistrarEntrada.Click += btnRegistrarEntrada_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(454, 27);
            label5.Name = "label5";
            label5.Size = new Size(131, 20);
            label5.TabIndex = 9;
            label5.Text = "Número do Ticket:";
            // 
            // txtIdTicket
            // 
            txtIdTicket.Location = new Point(588, 24);
            txtIdTicket.Name = "txtIdTicket";
            txtIdTicket.Size = new Size(125, 27);
            txtIdTicket.TabIndex = 10;
            // 
            // btnBuscarTicket
            // 
            btnBuscarTicket.BackColor = SystemColors.ActiveCaption;
            btnBuscarTicket.Location = new Point(454, 68);
            btnBuscarTicket.Name = "btnBuscarTicket";
            btnBuscarTicket.Size = new Size(128, 29);
            btnBuscarTicket.TabIndex = 11;
            btnBuscarTicket.Text = "Calcular Saída";
            btnBuscarTicket.UseVisualStyleBackColor = false;
            btnBuscarTicket.Click += btnBuscarTicket_Click;
            // 
            // lblValorTotal
            // 
            lblValorTotal.AutoSize = true;
            lblValorTotal.Location = new Point(454, 115);
            lblValorTotal.Name = "lblValorTotal";
            lblValorTotal.Size = new Size(152, 20);
            lblValorTotal.TabIndex = 12;
            lblValorTotal.Text = "Total a pagar: R$ 0,00";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(454, 154);
            label6.Name = "label6";
            label6.Size = new Size(154, 20);
            label6.TabIndex = 13;
            label6.Text = "Forma de Pagamento:";
            // 
            // cmbPagamento
            // 
            cmbPagamento.FormattingEnabled = true;
            cmbPagamento.Location = new Point(614, 151);
            cmbPagamento.Name = "cmbPagamento";
            cmbPagamento.Size = new Size(151, 28);
            cmbPagamento.TabIndex = 14;
            // 
            // btnPagar
            // 
            btnPagar.BackColor = SystemColors.ActiveCaption;
            btnPagar.Location = new Point(454, 194);
            btnPagar.Name = "btnPagar";
            btnPagar.Size = new Size(179, 29);
            btnPagar.TabIndex = 15;
            btnPagar.Text = "Confirmar Pagamento";
            btnPagar.UseVisualStyleBackColor = false;
            btnPagar.Click += btnPagar_Click;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnPagar);
            Controls.Add(cmbPagamento);
            Controls.Add(label6);
            Controls.Add(lblValorTotal);
            Controls.Add(btnBuscarTicket);
            Controls.Add(txtIdTicket);
            Controls.Add(label5);
            Controls.Add(btnRegistrarEntrada);
            Controls.Add(cmbTipoVeiculo);
            Controls.Add(label4);
            Controls.Add(txtCor);
            Controls.Add(label3);
            Controls.Add(txtModelo);
            Controls.Add(label2);
            Controls.Add(txtPlaca);
            Controls.Add(label1);
            Name = "FormPrincipal";
            Text = "FormPrincipal";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label label1;
        private TextBox txtPlaca;
        private Label label2;
        private TextBox txtModelo;
        private Label label3;
        private TextBox txtCor;
        private Label label4;
        private ComboBox cmbTipoVeiculo;
        private Button btnRegistrarEntrada;
        private Label label5;
        private TextBox txtIdTicket;
        private Button btnBuscarTicket;
        private Label lblValorTotal;
        private Label label6;
        private ComboBox cmbPagamento;
        private Button btnPagar;
    }
}